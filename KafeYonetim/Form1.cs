using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq; // LINQ kullanımı için eklendi

namespace KafeYonetim
{
    public partial class Form1 : Form
    {
        // Mevcut Masa Takip Sözlükleri
        private Dictionary<Button, DateTime> masaBaslangicZamani = new Dictionary<Button, DateTime>();
        private Dictionary<Button, double> masaDakikaUcreti = new Dictionary<Button, double>();
        private Dictionary<Button, double> masaUcret = new Dictionary<Button, double>();
        private Dictionary<Button, int> masaKolSayisi = new Dictionary<Button, int>();

        // YENİ: Masa adisyonlarını tutacak sözlük (Masa Adı, Toplam Adisyon Tutarı)
        private Dictionary<string, decimal> masaAdisyonlari = new Dictionary<string, decimal>();

        private System.Windows.Forms.Timer ucretTimer;
        private DateTime sonTiklama = DateTime.MinValue;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

            ucretTimer = new System.Windows.Forms.Timer();
            ucretTimer.Interval = 60000; // 1 dakika
            ucretTimer.Tick += UcretTimer_Tick;
            ucretTimer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int masaSayisi = 10;
            int x = 50;
            int y = 80;
            int sayac = 0;

            for (int i = 1; i <= masaSayisi; i++)
            {
                Button masaBtn = new Button();
                masaBtn.Name = "PS" + i;
                masaBtn.Text = "";
                masaBtn.BackColor = Color.Red;
                masaBtn.ForeColor = Color.White;
                masaBtn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                masaBtn.Size = new Size(120, 80);
                masaBtn.Location = new Point(x, y);
                masaBtn.Tag = "bos";

                masaBtn.Click += MasaBtn_Click;
                masaBtn.Paint += MasaBtn_Paint;

                this.Controls.Add(masaBtn);

                // HATA DÜZELTME: Sözlüğe güvenli ekleme yap
                if (!masaAdisyonlari.ContainsKey(masaBtn.Name))
                {
                    masaAdisyonlari.Add(masaBtn.Name, 0);
                }

                // Masa adı label
                Label lbl = new Label();
                lbl.Text = masaBtn.Name;
                lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Size = new Size(masaBtn.Width, 20);
                lbl.Location = new Point(masaBtn.Left, masaBtn.Bottom + 2);
                this.Controls.Add(lbl);

                x += 150;
                sayac++;
                if (sayac % 5 == 0)
                {
                    x = 50;
                    y += 120;
                }
            }

            // --- Adisyonlar Butonu (Geri getirildi) ---
            Button btnAdisyonlar = new Button();
            btnAdisyonlar.Name = "btnAdisyonlar";
            btnAdisyonlar.Text = "Adisyon Gir";
            btnAdisyonlar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAdisyonlar.BackColor = Color.DarkSlateBlue;
            btnAdisyonlar.ForeColor = Color.White;
            btnAdisyonlar.Size = new Size(120, 40);
            btnAdisyonlar.Location = new Point(20, 20);
            btnAdisyonlar.Click += BtnAdisyonlar_Click;
            this.Controls.Add(btnAdisyonlar);
            btnAdisyonlar.BringToFront();
        }

        // YENİ: Adisyon butonuna tıklandığında Form4'ü aç
        private void BtnAdisyonlar_Click(object sender, EventArgs e)
        {
            // Açık masaların listesini al
            List<string> acikMasalar = Controls.OfType<Button>()
                                             .Where(btn => btn.Tag?.ToString() == "acik" && btn.Name.StartsWith("PS"))
                                             .Select(btn => btn.Name)
                                             .ToList();

            if (acikMasalar.Count == 0)
            {
                MessageBox.Show("Adisyon girmek için önce bir masa açmalısınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Form4'ü (Adisyon Formu) açık masaların listesi ve bu formu güncelleyecek bir metot ile aç
            Form4 frmAdisyonlar = new Form4(acikMasalar, AdisyonuKaydet);
            frmAdisyonlar.StartPosition = FormStartPosition.CenterParent;
            frmAdisyonlar.ShowDialog();
        }

        // YENİ: Form4'ten gelen adisyon tutarını ilgili masanın hesabına ekleyen metot
        public void AdisyonuKaydet(string masaAdi, decimal tutar)
        {
            if (masaAdisyonlari.ContainsKey(masaAdi))
            {
                masaAdisyonlari[masaAdi] += tutar;
            }
            // Masa ücretlerinin güncellenmesi için Form1'i yeniden çiz (Paint olayını tetikler)
            this.Invalidate(true);
        }

        // MASA BUTON KLİK OLAYI: Sadece Çift Tıklama Mantığı Korunmuştur
        private void MasaBtn_Click(object sender, EventArgs e)
        {
            Button tiklananMasa = sender as Button;
            DateTime simdi = DateTime.Now;

            // Çift tıklama kontrolü
            if ((simdi - sonTiklama).TotalMilliseconds <= 500)
            {
                if (tiklananMasa.Tag.ToString() == "acik")
                {
                    // Açık masaya çift tık → Form3 (Hesap Kesim)
                    int kol = masaKolSayisi[tiklananMasa];
                    int dakika = (int)(DateTime.Now - masaBaslangicZamani[tiklananMasa]).TotalMinutes;
                    double ucret = masaUcret[tiklananMasa];
                    decimal adisyonTutari = masaAdisyonlari[tiklananMasa.Name]; // Adisyon tutarını çek

                    // Form3'e adisyon tutarını da gönder
                    Form3 frm3 = new Form3(kol, ucret, dakika, adisyonTutari);
                    if (frm3.ShowDialog() == DialogResult.OK)
                    {
                        // Masa kapanacak
                        tiklananMasa.Tag = "bos";
                        tiklananMasa.BackColor = Color.Red;

                        // Masa verilerini sıfırla/kaldır
                        masaBaslangicZamani.Remove(tiklananMasa);
                        masaDakikaUcreti.Remove(tiklananMasa);
                        masaUcret.Remove(tiklananMasa);
                        masaKolSayisi.Remove(tiklananMasa);
                        masaAdisyonlari[tiklananMasa.Name] = 0; // Adisyon tutarını sıfırla

                        tiklananMasa.Invalidate();
                    }
                }
                else
                {
                    // Kapalı masaya çift tık → Form2 (Kol Seçimi)
                    Form2 frm2 = new Form2();
                    if (frm2.ShowDialog() == DialogResult.OK)
                    {
                        int kol = frm2.SecilenKolSayisi;
                        tiklananMasa.Tag = "acik";
                        tiklananMasa.BackColor = Color.Green;

                        double dakikaUcreti = kol switch
                        {
                            1 or 2 => 3,
                            3 => 4.5,
                            4 => 6,
                            _ => 3
                        };

                        masaBaslangicZamani[tiklananMasa] = DateTime.Now;
                        masaDakikaUcreti[tiklananMasa] = dakikaUcreti;
                        masaUcret[tiklananMasa] = 0;
                        masaKolSayisi[tiklananMasa] = kol;

                        tiklananMasa.Invalidate();
                    }
                }
            }

            sonTiklama = simdi;
        }

        private void UcretTimer_Tick(object sender, EventArgs e)
        {
            foreach (var masa in masaBaslangicZamani)
            {
                Button btn = masa.Key;
                DateTime baslangic = masa.Value;

                int dakikaFarki = (int)(DateTime.Now - baslangic).TotalMinutes;
                if (dakikaFarki < 0) dakikaFarki = 0;

                double dakikaUcreti = masaDakikaUcreti[btn];
                double toplamUcret = dakikaFarki * dakikaUcreti;

                masaUcret[btn] = toplamUcret;

                btn.Invalidate();
            }
        }

        private void MasaBtn_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;

            // Sağ üst köşede kol sayısı yalnızca açık masalarda
            if (btn.Tag.ToString() == "acik" && masaKolSayisi.ContainsKey(btn))
            {
                int kol = masaKolSayisi[btn];
                string kolYazi = kol + " Kol";
                Font fontUst = new Font("Segoe UI", 9, FontStyle.Bold);
                SizeF sizeUst = e.Graphics.MeasureString(kolYazi, fontUst);
                e.Graphics.DrawString(kolYazi, fontUst, Brushes.White,
                    btn.Width - sizeUst.Width - 5, 5);
            }

            // Ortada sadece açılmış masaların ücreti ve ADİSYON TUTARI
            if (btn.Tag.ToString() == "acik" && masaUcret.ContainsKey(btn))
            {
                double masaUcreti = masaUcret[btn];
                decimal adisyonTutari = masaAdisyonlari[btn.Name];

                string ucretText = $"Saat: {masaUcreti:0.00} TL\nAd: {adisyonTutari:0.00} TL";
                Font fontText = new Font("Segoe UI", 9, FontStyle.Bold);
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString(ucretText, fontText, Brushes.White, btn.ClientRectangle, sf);
            }
        }
    }
}