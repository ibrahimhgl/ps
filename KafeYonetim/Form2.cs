using System;
using System.Drawing;
using System.Windows.Forms;

namespace KafeYonetim
{
    public class Form2 : Form
    {
        public int SecilenKolSayisi { get; private set; } = 0;

        public Form2()
        {
            this.Text = "Masa Seçimi";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(350, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.FromArgb(245, 245, 245);

            Label lbl = new Label();
            lbl.Text = "Kaç kol açmak istiyorsunuz?";
            lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lbl.AutoSize = false;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Dock = DockStyle.Top;
            lbl.Height = 50;
            this.Controls.Add(lbl);

            int btnWidth = 120;
            int btnHeight = 50;
            int spacing = 20;
            int startX = (this.ClientSize.Width - (btnWidth * 2 + spacing)) / 2;
            int startY = 70;

            for (int i = 1; i <= 4; i++)
            {
                Button btn = new Button();
                btn.Text = i + " Kol";
                btn.Tag = i;
                btn.Size = new Size(btnWidth, btnHeight);
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.BackColor = Color.FromArgb(52, 152, 219);
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                int row = (i - 1) / 2;
                int col = (i - 1) % 2;
                btn.Location = new Point(startX + col * (btnWidth + spacing), startY + row * (btnHeight + spacing));

                btn.Click += Btn_Click;
                this.Controls.Add(btn);
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            SecilenKolSayisi = (int)btn.Tag;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
