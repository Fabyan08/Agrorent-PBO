using Npgsql;
using praktikum_CRUD.Controller;
using praktikum_CRUD.Views.Admin;
using praktikum_CRUD.Views.Admin.DataAlat;
using praktikum_CRUD.Views.Admin.DataBooking;
using praktikum_CRUD.Views.Admin.DataPenyewa;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace praktikum_CRUD.Views.Admin.DataAlat
{
    public partial class V_DataAlat : Form
    {
        private readonly C_Alat _alatController;

        public V_DataAlat()
        {
            InitializeComponent();
            _alatController = new C_Alat();

            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void V_DataAlat_Load(object sender, EventArgs e)
        {
            LoadDataAlat();
        }

        private void LoadDataAlat(string keyword = "")
        {
            try
            {
                DataTable dt = _alatController.GetDataAlat(keyword);
                dgvAlat.DataSource = dt;

                if (dgvAlat.Columns["gambar_path"] != null)
                    dgvAlat.Columns["gambar_path"].Visible = false;

                if (dgvAlat.Columns["Gambar"] == null)
                {
                    var colImg = new DataGridViewImageColumn();
                    colImg.Name = "Gambar";
                    colImg.HeaderText = "Gambar";
                    colImg.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    dgvAlat.Columns.Insert(1, colImg);
                }

                foreach (DataGridViewRow row in dgvAlat.Rows)
                {
                    if (row.IsNewRow) continue;

                    string path = row.Cells["gambar_path"].Value?.ToString() ?? "";

                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        row.Cells["Gambar"].Value = Image.FromFile(path);
                    }
                }

                if (dgvAlat.Columns["colUbah"] == null)
                {
                    var colUbah = new DataGridViewButtonColumn();
                    colUbah.Name = "colUbah";
                    colUbah.HeaderText = "Ubah";
                    colUbah.Text = "Ubah";
                    colUbah.UseColumnTextForButtonValue = true;
                    dgvAlat.Columns.Add(colUbah);
                }

                if (dgvAlat.Columns["colHapus"] == null)
                {
                    var colHapus = new DataGridViewButtonColumn();
                    colHapus.Name = "colHapus";
                    colHapus.HeaderText = "Hapus";
                    colHapus.Text = "Hapus";
                    colHapus.UseColumnTextForButtonValue = true;
                    dgvAlat.Columns.Add(colHapus);
                }

                if (dgvAlat.Columns.Count > 0)
                {
                    dgvAlat.Columns["id_alat"].HeaderText = "ID";
                    dgvAlat.Columns["nama_alat"].HeaderText = "Nama Alat";
                    dgvAlat.Columns["deskripsi_alat"].HeaderText = "Deskripsi";
                    dgvAlat.Columns["harga_sewa_per_hari"].HeaderText = "Harga Sewa / Hari";
                    dgvAlat.Columns["stok"].HeaderText = "Stok";
                    dgvAlat.Columns["status"].HeaderText = "Status";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data alat: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAlat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvAlat.Rows[e.RowIndex];

            int idAlat = Convert.ToInt32(row.Cells["id_alat"].Value);
            string namaAlat = row.Cells["nama_alat"].Value?.ToString() ?? "";
            string deskripsi = row.Cells["deskripsi_alat"].Value?.ToString() ?? "";
            decimal harga = Convert.ToDecimal(row.Cells["harga_sewa_per_hari"].Value);
            int stok = Convert.ToInt32(row.Cells["stok"].Value);
            string status = row.Cells["status"].Value?.ToString() ?? "";
            string gambarPath = row.Cells["gambar_path"].Value?.ToString() ?? "";

            if (dgvAlat.Columns[e.ColumnIndex].Name == "colUbah")
            {
                var formEdit = new V_TambahEditAlat(
                    idAlat,
                    namaAlat,
                    deskripsi,
                    harga,
                    stok,
                    status,
                    gambarPath
                );

                var result = formEdit.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadDataAlat(txtSearch.Text.Trim());
                }
            }
            else if (dgvAlat.Columns[e.ColumnIndex].Name == "colHapus")
            {
                var konfirm = MessageBox.Show(
                    $"Yakin ingin menghapus alat '{namaAlat}' (ID {idAlat})?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (konfirm == DialogResult.Yes)
                {
                    _alatController.HapusAlat(idAlat);
                    LoadDataAlat(txtSearch.Text.Trim());
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            LoadDataAlat(keyword);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LoadDataAlat(txtSearch.Text.Trim());
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            var home = new V_Homepage();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Close();
        }

        private void btnTambahAlat_Click(object sender, EventArgs e)
        {
            using (var form = new V_TambahEditAlat())
            {
                var result = form.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    LoadDataAlat(txtSearch.Text.Trim());
                }
            }
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void dgvAlat_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtSearch_TextChanged_1(object sender, EventArgs e) { }
        private void txtSearch_TextChanged_2(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void btnSidebarDataPenyewa_Click(object sender, EventArgs e)
        {
            var form = new V_DataPenyewa();
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Show();
            this.Close();
        }

        private void btnSidebarDataBooking_Click(object sender, EventArgs e)
        {
            var form = new V_BookingPenyewaan();
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Show();
            this.Close();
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
                LoginForm login = new LoginForm();
                login.StartPosition = FormStartPosition.CenterScreen;
                login.Show();

                this.Hide();
            }
        }
    }
}
