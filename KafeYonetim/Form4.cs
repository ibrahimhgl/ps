using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace KafeYonetim
{
    public partial class Form4 : Form
    {
        // YENİ: txtMasaNo yerine ComboBox kullanılıyor
        private ComboBox cmbMasaNo;
        private ComboBox cmbUrun;
        private Label lblFiyat;
        private NumericUpDown numAdet;
        private Button btnArtir, btnAzalt, btnEkle, btnKaydet;
        private DataGridView dgvAdisyon;
        private Label lblToplam;

        // YENİ: Adisyon toplam tutarını Form1'e gönderecek metot (Delegate)
        private Action<string, decimal> adisyonKaydetmeAction;
        private List<string> acikMasalar;

        private Dictionary<string, decimal> urunler = new Dictionary<string, decimal>
        {
            { "Kola", 25 },
            { "Ayran", 20 },
            { "Hamburger", 150 },
            { "Tost", 100 },
            { "Çay", 15 }
        };

        // GÜNCELLENMİŞ YAPICI METOT: Açık masaların listesini ve kaydetme metodunu alıyor
        public Form4(List<string> masalar, Action<string, decimal> kaydetmeMetodu)
        {
            this.Text = "Adisyon Girişi";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;

            this.acikMasalar = masalar;
            this.adisyonKaydetmeAction = kaydetmeMetodu;

            InitializeComponents();
        }

        // Form4.Designer.cs'deki InitializeComponent ile çakışmaması için burada tanımlı form load metodu
        private void Form4_Load(object sender, EventArgs e)
        {
            cmbMasaNo.Items.AddRange(acikMasalar.ToArray());
            if (cmbMasaNo.Items.Count > 0)
            {
                cmbMasaNo.SelectedIndex = 0;
            }
        }

        private void InitializeComponents()
        {
            Label lblMasa = new Label()
            {
                Text = "Masa No:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblMasa);

            // YENİ: ComboBox olarak tanımlandı
            cmbMasaNo = new ComboBox()
            {
                Location = new Point(100, 18),
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList // Seçim zorunlu
            };
            this.Controls.Add(cmbMasaNo);

            // ... (Geri kalan bileşenler aynı kaldı) ...

            Label lblUrun = new Label()
            {
                Text = "Ürün:",
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblUrun);

            cmbUrun = new ComboBox()
            {
                Location = new Point(100, 58),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUrun.Items.AddRange(new object[] { "Kola", "Ayran", "Hamburger", "Tost", "Çay" });
            cmbUrun.SelectedIndexChanged += CmbUrun_SelectedIndexChanged;
            this.Controls.Add(cmbUrun);

            lblFiyat = new Label()
            {
                Text = "Fiyat: -",
                Location = new Point(270, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblFiyat);

            numAdet = new NumericUpDown()
            {
                Location = new Point(100, 100),
                Minimum = 1,
                Maximum = 50,
                Value = 1,
                Width = 80
            };
            this.Controls.Add(numAdet);

            btnAzalt = new Button()
            {
                Text = "-",
                Location = new Point(60, 100),
                Size = new Size(30, 25)
            };
            btnAzalt.Click += (s, e) =>
            {
                if (numAdet.Value > 1)
                    numAdet.Value--;
            };
            this.Controls.Add(btnAzalt);

            btnArtir = new Button()
            {
                Text = "+",
                Location = new Point(190, 100),
                Size = new Size(30, 25)
            };
            btnArtir.Click += (s, e) => numAdet.Value++;
            this.Controls.Add(btnArtir);

            btnEkle = new Button()
            {
                Text = "EKLE",
                Location = new Point(240, 98),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnEkle.Click += BtnEkle_Click;
            this.Controls.Add(btnEkle);

            dgvAdisyon = new DataGridView()
            {
                Location = new Point(20, 150),
                Size = new Size(540, 250),
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White
            };
            dgvAdisyon.Columns.Add("Urun", "Ürün");
            dgvAdisyon.Columns.Add("Adet", "Adet");
            dgvAdisyon.Columns.Add("Fiyat", "Fiyat");
            dgvAdisyon.Columns.Add("Toplam", "Toplam");
            this.Controls.Add(dgvAdisyon);

            lblToplam = new Label()
            {
                Text = "Toplam: 0 TL",
                Location = new Point(20, 420),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            this.Controls.Add(lblToplam);

            btnKaydet = new Button()
            {
                Text = "Kaydet / Onayla",
                Location = new Point(420, 410),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            // Form Load olayını elle ata (Eğer designer dosyasında yoksa)
            this.Load += Form4_Load;
        }

        private void CmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedItem != null)
            {
                string urun = cmbUrun.SelectedItem.ToString();
                lblFiyat.Text = $"Fiyat: {urunler[urun]} TL";
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMasaNo.SelectedItem == null)
            {
                MessageBox.Show("Lütfen adisyonu gireceğiniz masayı seçin!");
                return;
            }
            if (cmbUrun.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir ürün seçin!");
                return;
            }

            string urun = cmbUrun.SelectedItem.ToString();
            int adet = (int)numAdet.Value;
            decimal fiyat = urunler[urun];
            decimal toplam = fiyat * adet;

            bool mevcut = false;
            foreach (DataGridViewRow row in dgvAdisyon.Rows)
            {
                if (row.Cells["Urun"].Value != null && row.Cells["Urun"].Value.ToString() == urun)
                {
                    int eskiAdet = Convert.ToInt32(row.Cells["Adet"].Value);
                    row.Cells["Adet"].Value = eskiAdet + adet;
                    row.Cells["Toplam"].Value = (eskiAdet + adet) * fiyat;
                    mevcut = true;
                    break;
                }
            }

            if (!mevcut)
            {
                dgvAdisyon.Rows.Add(urun, adet, fiyat, toplam);
            }

            ToplamHesapla();
        }

        private void ToplamHesapla()
        {
            decimal toplam = 0;
            foreach (DataGridViewRow row in dgvAdisyon.Rows)
            {
                if (row.Cells["Toplam"].Value != null)
                {
                    toplam += Convert.ToDecimal(row.Cells["Toplam"].Value);
                }
            }
            lblToplam.Text = $"Toplam: {toplam:0.00} TL";
        }

        // YENİ: Adisyonu kaydederken Form1'e toplam tutarı gönder
        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMasaNo.SelectedItem == null)
            {
                MessageBox.Show("Lütfen adisyonu gireceğiniz bir masa seçin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvAdisyon.Rows.Count == 0)
            {
                MessageBox.Show("Adisyonda eklenecek ürün bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenMasa = cmbMasaNo.SelectedItem.ToString();
            decimal adisyonTutari = 0;
            foreach (DataGridViewRow row in dgvAdisyon.Rows)
            {
                if (row.Cells["Toplam"].Value != null)
                {
                    adisyonTutari += Convert.ToDecimal(row.Cells["Toplam"].Value);
                }
            }

            // Form1'deki metodu çağırarak tutarı ilgili masanın hesabına ekle
            adisyonKaydetmeAction?.Invoke(secilenMasa, adisyonTutari);

            MessageBox.Show($"Masa {secilenMasa}'ya {adisyonTutari:0.00} TL adisyon eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close(); // İşlem bitince formu kapat
        }
    }
}