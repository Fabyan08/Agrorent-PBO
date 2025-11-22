using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using praktikum_CRUD.Controller;
using praktikum_CRUD.Models;

namespace praktikum_CRUD.Views.Penyewa
{
    public partial class V_Dashboard : Form
    {
        private readonly C_Alat _alatController;

        public V_Dashboard()
        {
            InitializeComponent();
            _alatController = new C_Alat();

            flowLayoutAlat.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutAlat.WrapContents = true;
            flowLayoutAlat.AutoScroll = true;
            flowLayoutAlat.Padding = new Padding(10);
            flowLayoutAlat.BackColor = Color.White;

            tbCariAlat.TextChanged += tbCariAlat_TextChanged;
            this.Load += V_Dashboard_Load;
        }

        private void V_Dashboard_Load(object sender, EventArgs e)
        {
            LoadCardAlat();
        }

        private void LoadCardAlat(string keyword = "")
        {
            flowLayoutAlat.SuspendLayout();
            flowLayoutAlat.Controls.Clear();

            var listAlat = _alatController.GetAlatList(keyword, hanyaTersedia: true);

            foreach (var alat in listAlat)
            {
                var card = BuatCardAlat(alat);
                flowLayoutAlat.Controls.Add(card);
            }

            flowLayoutAlat.ResumeLayout();
        }

        private Control BuatCardAlat(M_Alat alat)
        {
            var card = new Panel
            {
                Width = 260,
                Height = 320,
                BackColor = Color.White,
                Margin = new Padding(10),
                Padding = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };

            var pic = new PictureBox
            {
                Width = card.Width - 20,
                Height = 140,
                Top = 10,
                Left = 10,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            if (!string.IsNullOrWhiteSpace(alat.GambarPath) && File.Exists(alat.GambarPath))
            {
                pic.Image = Image.FromFile(alat.GambarPath);
            }

            var lblNama = new Label
            {
                AutoSize = false,
                Left = 10,
                Top = pic.Bottom + 8,
                Width = card.Width - 20,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = alat.NamaAlat
            };

            var lblHarga = new Label
            {
                AutoSize = false,
                Left = 10,
                Top = lblNama.Bottom + 3,
                Width = card.Width - 20,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(0, 128, 0),
                Text = $"Rp {alat.HargaSewaPerHari:N0} / hari"
            };

            var lblStok = new Label
            {
                AutoSize = false,
                Left = 10,
                Top = lblHarga.Bottom + 2,
                Width = card.Width - 20,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.DimGray,
                Text = $"Stok: {alat.Stok}"
            };

            var lblStatus = new Label
            {
                AutoSize = false,
                Left = 10,
                Top = lblStok.Bottom + 2,
                Width = card.Width - 20,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.RoyalBlue,
                Text = $"Status: {alat.Status}"
            };

            var btnDetail = new Button
            {
                Text = "Lihat Detail",
                Width = card.Width - 20,
                Height = 32,
                Left = 10,
                Top = lblStatus.Bottom + 10,
                BackColor = Color.LimeGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDetail.FlatAppearance.BorderSize = 0;

            btnDetail.Click += (s, e) =>
            {
                MessageBox.Show(
                    $"Alat : {alat.NamaAlat}\n" +
                    $"Harga: Rp {alat.HargaSewaPerHari:N0} / hari\n" +
                    $"Stok : {alat.Stok}\n" +
                    $"Status: {alat.Status}",
                    "Detail Alat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            card.Controls.Add(pic);
            card.Controls.Add(lblNama);
            card.Controls.Add(lblHarga);
            card.Controls.Add(lblStok);
            card.Controls.Add(lblStatus);
            card.Controls.Add(btnDetail);

            return card;
        }

        private void tbCariAlat_TextChanged(object sender, EventArgs e)
        {
            string keyword = tbCariAlat.Text.Trim();
            LoadCardAlat(keyword);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                var login = new LoginForm();
                login.StartPosition = FormStartPosition.CenterScreen;
                login.Show();
                this.Hide();
            }
        }

        private void btnLogoutClick(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.StartPosition = FormStartPosition.CenterScreen;
                login.Show();

                this.Hide();
            }
        }
    }
}
