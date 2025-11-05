using System;
using System.Drawing;
using System.Windows.Forms;

namespace KafeYonetim
{
    public class Form3 : Form
    {
        public double KesilenUcret { get; private set; } = 0;
        private double toplamSaatUcreti = 0;
        private decimal toplamAdisyonTutari = 0;

        // GÜNCELLENMİŞ YAPICI METOT: Adisyon tutarını (decimal olarak) alıyor
        public Form3(int kol, double ucret, int dakika, decimal adisyon)
        {
            this.Text = "Hesap Kesim";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(300, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.FromArgb(245, 245, 245);

            toplamSaatUcreti = ucret;
            toplamAdisyonTutari = adisyon;

            // Başlangıçta indirimsiz toplam ücreti (Saat + Adisyon)
            KesilenUcret = (double)toplamAdisyonTutari + toplamSaatUcreti;

            Label lblSure = new Label();
            lblSure.Text = $"Açık Kalma Süresi: {dakika} dk";
            lblSure.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSure.Location = new Point(20, 20);
            lblSure.Size = new Size(250, 25);
            this.Controls.Add(lblSure);

            Label lblSaatUcreti = new Label();
            lblSaatUcreti.Text = $"Saat Kullanım Ücreti: {toplamSaatUcreti:0.00} TL";
            lblSaatUcreti.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSaatUcreti.Location = new Point(20, 50);
            lblSaatUcreti.Size = new Size(250, 25);
            this.Controls.Add(lblSaatUcreti);

            // YENİ: Adisyon tutarını gösteren Label
            Label lblAdisyon = new Label();
            lblAdisyon.Text = $"Adisyon Tutarı: {toplamAdisyonTutari:0.00} TL";
            lblAdisyon.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAdisyon.Location = new Point(20, 80);
            lblAdisyon.Size = new Size(250, 25);
            this.Controls.Add(lblAdisyon);

            // Toplam Tutar Label'ı (Saat + Adisyon)
            Label lblGenelToplam = new Label();
            lblGenelToplam.Text = $"GENEL TOPLAM: {KesilenUcret:0.00} TL";
            lblGenelToplam.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblGenelToplam.ForeColor = Color.DarkRed;
            lblGenelToplam.Location = new Point(20, 110);
            lblGenelToplam.Size = new Size(250, 30);
            this.Controls.Add(lblGenelToplam);

            // İndirim alanları
            Label lblIndirim = new Label();
            lblIndirim.Text = "İndirim Miktarı (TL):";
            lblIndirim.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblIndirim.Location = new Point(20, 160);
            lblIndirim.Size = new Size(150, 25);
            this.Controls.Add(lblIndirim);

            TextBox txtIndirim = new TextBox();
            txtIndirim.Text = "0";
            txtIndirim.Location = new Point(170, 160);
            txtIndirim.Size = new Size(100, 25);
            this.Controls.Add(txtIndirim);

            Label lblSonuc = new Label();
            lblSonuc.Text = $"Son Ücret: {KesilenUcret:0.00} TL";
            lblSonuc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSonuc.Location = new Point(20, 200);
            lblSonuc.Size = new Size(250, 25);
            this.Controls.Add(lblSonuc);


            Button btnIndirim = new Button();
            btnIndirim.Text = "İndirimi Hesapla";
            btnIndirim.Size = new Size(150, 30);
            btnIndirim.Location = new Point(20, 240);
            btnIndirim.Click += (s, e) =>
            {
                if (double.TryParse(txtIndirim.Text, out double indirim))
                {
                    double yeniUcret = (double)toplamAdisyonTutari + toplamSaatUcreti - indirim;
                    KesilenUcret = Math.Max(0, yeniUcret); // Ücret 0'dan az olamaz
                    lblSonuc.Text = $"Son Ücret: {KesilenUcret:0.00} TL";
                }
                else
                {
                    MessageBox.Show("Lütfen geçerli bir indirim miktarı girin.", "Hata");
                }
            };
            this.Controls.Add(btnIndirim);

            Button btnHesapKes = new Button();
            btnHesapKes.Text = "Hesabı Kapat";
            btnHesapKes.Size = new Size(150, 30);
            btnHesapKes.Location = new Point(20, 280);
            btnHesapKes.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            };
            this.Controls.Add(btnHesapKes);
        }
    }
}