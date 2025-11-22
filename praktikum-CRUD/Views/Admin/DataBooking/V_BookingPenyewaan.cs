using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using praktikum_CRUD.Controller;

namespace praktikum_CRUD.Views.Admin.DataBooking
{
    public partial class V_BookingPenyewaan : Form
    {
        private readonly C_BookingPenyewaan _bookingController;

        public V_BookingPenyewaan()
        {
            InitializeComponent();
            _bookingController = new C_BookingPenyewaan();
        }

        private void V_BookingPenyewaan_Load(object sender, EventArgs e)
        {
            LoadDataBooking();
        }

        private void LoadDataBooking(string keyword = "")
        {
            try
            {
                DataTable dt = _bookingController.GetDataBooking(keyword);
                dgvBooking.DataSource = dt;

                if (dgvBooking.Columns["id_penyewa"] != null)
                    dgvBooking.Columns["id_penyewa"].Visible = false;
                if (dgvBooking.Columns["id_alat"] != null)
                    dgvBooking.Columns["id_alat"].Visible = false;

                if (dgvBooking.Columns.Count > 0)
                {
                    dgvBooking.Columns["id_booking"].HeaderText = "ID Booking";
                    dgvBooking.Columns["nama_penyewa"].HeaderText = "Penyewa";
                    dgvBooking.Columns["nama_alat"].HeaderText = "Alat";
                    dgvBooking.Columns["tanggal_mulai_rencana"].HeaderText = "Mulai Rencana";
                    dgvBooking.Columns["tanggal_pengembalian_rencana"].HeaderText = "Kembali Rencana";
                    dgvBooking.Columns["jumlah_unit"].HeaderText = "Unit";
                    dgvBooking.Columns["total_biaya_estimasi"].HeaderText = "Total Estimasi";
                    dgvBooking.Columns["status_booking"].HeaderText = "Status";
                }

                if (dgvBooking.Columns["colUbahStatus"] == null)
                {
                    var colUbahStatus = new DataGridViewButtonColumn();
                    colUbahStatus.Name = "colUbahStatus";
                    colUbahStatus.HeaderText = "Ubah Status";
                    colUbahStatus.Text = "Ubah Status";
                    colUbahStatus.UseColumnTextForButtonValue = true;
                    dgvBooking.Columns.Add(colUbahStatus);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat data booking: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void txtSearchBooking_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchBooking.Text.Trim();
            LoadDataBooking(keyword);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            var f = new V_Homepage();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Close();
        }

        private void btnDataAlat_Click(object sender, EventArgs e)
        {
            var f = new Views.Admin.DataAlat.V_DataAlat();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Close();
        }

        private void btnDataPenyewa_Click(object sender, EventArgs e)
        {
            var f = new Views.Admin.DataPenyewa.V_DataPenyewa();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Close();
        }

        private void dgvBooking_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvBooking.Columns[e.ColumnIndex].Name != "colUbahStatus")
                return;

            int idBooking = Convert.ToInt32(dgvBooking.Rows[e.RowIndex].Cells["id_booking"].Value);
            string currentStatus = dgvBooking.Rows[e.RowIndex].Cells["status_booking"].Value?.ToString() ?? "";

            using (var dialog = new Form())
            {
                dialog.Text = "Ubah Status Booking";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.Size = new Size(320, 160);
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var lbl = new Label
                {
                    Text = "Status baru:",
                    Location = new Point(15, 20),
                    AutoSize = true
                };

                var cmb = new ComboBox
                {
                    Location = new Point(15, 45),
                    Width = 260,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                cmb.Items.Add("Menunggu");
                cmb.Items.Add("Disetujui");
                cmb.Items.Add("Ditolak");
                cmb.Items.Add("Dibatalkan");

                int idx = cmb.Items.IndexOf(currentStatus);
                cmb.SelectedIndex = idx >= 0 ? idx : 0;

                var btnOk = new Button
                {
                    Text = "Simpan",
                    DialogResult = DialogResult.OK,
                    Location = new Point(120, 80),
                    Width = 75
                };

                var btnCancel = new Button
                {
                    Text = "Batal",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(200, 80),
                    Width = 75
                };

                dialog.Controls.Add(lbl);
                dialog.Controls.Add(cmb);
                dialog.Controls.Add(btnOk);
                dialog.Controls.Add(btnCancel);

                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                string newStatus = cmb.SelectedItem?.ToString() ?? currentStatus;

                if (newStatus == currentStatus) return;

                try
                {
                    _bookingController.UbahStatusBooking(idBooking, newStatus);
                    LoadDataBooking();

                    MessageBox.Show("Status booking berhasil diubah.",
                        "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mengubah status booking: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // OVERLOADING: Perhitungan total biaya estimasi booking

        // Overload 1: hitung total dari harga per hari dan lama hari
        private decimal HitungTotal(decimal hargaPerHari, int lamaHari)
        {
            return hargaPerHari * lamaHari;
        }

        // Overload 2: hitung total dari tanggal mulai & tanggal kembali
        private decimal HitungTotal(decimal hargaPerHari, DateTime tanggalMulai, DateTime tanggalKembali)
        {
            int lamaHari = (tanggalKembali - tanggalMulai).Days;
            if (lamaHari <= 0) lamaHari = 1;

            // panggil overload pertama
            return HitungTotal(hargaPerHari, lamaHari);
        }

        // Overload 3: hitung total dari harga per hari, lama hari, dan jumlah unit
        private decimal HitungTotal(decimal hargaPerHari, int lamaHari, int jumlahUnit)
        {
            // gunakan overload pertama sebagai dasar
            return HitungTotal(hargaPerHari, lamaHari) * jumlahUnit;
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
