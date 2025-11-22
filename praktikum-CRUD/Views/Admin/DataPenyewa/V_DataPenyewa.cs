using System;
using System.Data;
using System.Windows.Forms;
using praktikum_CRUD.Controller;
using praktikum_CRUD.Views.Admin.DataAlat;
using praktikum_CRUD.Views.Admin.DataBooking;
using praktikum_CRUD.Models;

namespace praktikum_CRUD.Views.Admin.DataPenyewa
{
    public partial class V_DataPenyewa : Form
    {
        private readonly C_Penyewa _penyewaController;

        public V_DataPenyewa()
        {
            InitializeComponent();
            _penyewaController = new C_Penyewa();
        }

        private void V_DataPenyewa_Load(object sender, EventArgs e)
        {
            LoadDataPenyewa();
        }

        private void LoadDataPenyewa(string keyword = "")
        {
            try
            {
                DataTable dt = _penyewaController.GetDataPenyewa(keyword);
                dgvPenyewa.DataSource = dt;

                if (dgvPenyewa.Columns.Count > 0)
                {
                    dgvPenyewa.Columns["id_pengguna"].HeaderText = "ID";
                    dgvPenyewa.Columns["nama"].HeaderText = "Nama";
                    dgvPenyewa.Columns["username"].HeaderText = "Username";
                    dgvPenyewa.Columns["no_hp"].HeaderText = "No HP";
                    dgvPenyewa.Columns["alamat"].HeaderText = "Alamat";
                    dgvPenyewa.Columns["role"].HeaderText = "Role";
                }

                if (dgvPenyewa.Columns["colHapus"] == null)
                {
                    var colHapus = new DataGridViewButtonColumn();
                    colHapus.Name = "colHapus";
                    colHapus.HeaderText = "Hapus";
                    colHapus.Text = "Hapus";
                    colHapus.UseColumnTextForButtonValue = true;
                    dgvPenyewa.Columns.Add(colHapus);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data penyewa: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchPenyewa_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchPenyewa.Text.Trim();
            LoadDataPenyewa(keyword);
        }

        private void dgvPenyewa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPenyewa.Columns[e.ColumnIndex].Name == "colHapus")
            {
                var row = dgvPenyewa.Rows[e.RowIndex];

                var penyewa = new M_DataPenyewa
                {
                    IdPengguna = Convert.ToInt32(row.Cells["id_pengguna"].Value),
                    Nama = row.Cells["nama"].Value?.ToString() ?? "(tanpa nama)",
                    Username = row.Cells["username"].Value?.ToString() ?? "",
                    NoHp = row.Cells["no_hp"].Value?.ToString() ?? "",
                    Alamat = row.Cells["alamat"].Value?.ToString() ?? "",
                    Role = row.Cells["role"].Value?.ToString() ?? "penyewa"
                };

                var konfirm = MessageBox.Show(
                    $"Yakin ingin menghapus penyewa '{penyewa.Nama}' (ID {penyewa.IdPengguna})?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (konfirm == DialogResult.Yes)
                {
                    try
                    {
                        _penyewaController.HapusPenyewa(penyewa.IdPengguna);
                        LoadDataPenyewa(txtSearchPenyewa.Text.Trim());
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menghapus penyewa: " + ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            var home = new V_Homepage();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Close();
        }

        private void btnDataAlat_Click(object sender, EventArgs e)
        {
            V_DataAlat dataAlat = new V_DataAlat();
            dataAlat.Show();
            this.Hide();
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
