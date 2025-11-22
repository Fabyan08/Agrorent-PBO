using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using praktikum_CRUD.Controller;
using praktikum_CRUD.Models;

namespace praktikum_CRUD.Views.Admin.DataAlat
{
    public partial class V_TambahEditAlat : Form
    {
        private readonly C_Alat _alatController;
        private bool _isEdit = false;
        private int _idAlat;

        public V_TambahEditAlat()
        {
            InitializeComponent();
            _alatController = new C_Alat();

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Tersedia");
            cmbStatus.Items.Add("Sedang Disewa");
            cmbStatus.Items.Add("Tidak Aktif/Rusak");

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;
        }

        public V_TambahEditAlat(
            int idAlat,
            string nama,
            string deskripsi,
            decimal harga,
            int stok,
            string status,
            string gambarPath
        ) : this()
        {
            _isEdit = true;
            _idAlat = idAlat;

            tbNamaAlat.Text = nama;
            tbDeskripsi.Text = deskripsi;
            tbHargaSewa.Text = harga.ToString();
            tbStok.Text = stok.ToString();

            int idx = cmbStatus.Items.IndexOf(status);
            cmbStatus.SelectedIndex = idx >= 0 ? idx : 0;

            tbGambarPath.Text = gambarPath ?? "";

            this.Text = "Ubah Alat Pertanian";
            btnSimpan.Text = "Ubah";
        }

        private void btnPilihGambar_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "File Gambar|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Pilih Gambar Alat";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    tbGambarPath.Text = ofd.FileName;
                }
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nama = tbNamaAlat.Text.Trim();
            string deskripsi = tbDeskripsi.Text.Trim();
            string hargaText = tbHargaSewa.Text.Trim();
            string stokText = tbStok.Text.Trim();
            string status = cmbStatus.SelectedItem?.ToString() ?? "Tersedia";
            string gambarPath = tbGambarPath.Text.Trim();

            if (string.IsNullOrWhiteSpace(nama) ||
                string.IsNullOrWhiteSpace(hargaText) ||
                string.IsNullOrWhiteSpace(stokText))
            {
                MessageBox.Show("Nama, Harga Sewa, dan Stok wajib diisi.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(hargaText, out decimal harga))
            {
                MessageBox.Show("Format Harga Sewa tidak valid.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(stokText, out int stok))
            {
                MessageBox.Show("Format Stok tidak valid.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var alat = new M_Alat
                {
                    IdAlat = _idAlat,
                    NamaAlat = nama,
                    DeskripsiAlat = deskripsi,
                    HargaSewaPerHari = harga,
                    Stok = stok,
                    Status = status,
                    GambarPath = string.IsNullOrWhiteSpace(gambarPath) ? null : gambarPath
                };

                _alatController.SimpanAlat(alat, _isEdit);

                MessageBox.Show(
                    _isEdit ? "Data alat berhasil diubah." : "Data alat berhasil disimpan.",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data alat: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
    }
}
