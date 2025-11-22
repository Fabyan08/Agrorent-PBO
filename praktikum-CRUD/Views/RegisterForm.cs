using praktikum_CRUD.Controller;
using praktikum_CRUD.Models;
using System;
using System.Windows.Forms;
using System.Drawing; // untuk ImageLayout

namespace praktikum_CRUD
{
    public partial class RegisterForm : Form
    {
        private readonly AuthController _authController;

        public RegisterForm()
        {
            InitializeComponent();
            _authController = new AuthController();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = true;
        }

        private void loginLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _authController.showLoginForm(this);
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !tbPassword.UseSystemPasswordChar;
            btnShowPassword.BackgroundImage = tbPassword.UseSystemPasswordChar
                ? Properties.Resources.eyeOff
                : Properties.Resources.eyeOn;
            btnShowPassword.BackgroundImageLayout = ImageLayout.Zoom;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // ambil input dari form
            string username = tbUsername.Text.Trim();
            string nama = tbNama.Text.Trim();
            string noHp = tbNoHP.Text.Trim();
            string alamat = tbAlamat.Text.Trim();
            string password = tbPassword.Text.Trim();

            // validasi UI dasar (boleh, sebelum masuk ke model)
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(nama) ||
                string.IsNullOrWhiteSpace(noHp) ||
                string.IsNullOrWhiteSpace(alamat) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Username, Nama, No HP, Alamat, dan Password wajib diisi.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {

                User user = new User
                {
                    Username = username,
                    Password = password,
                    Nama = nama,
                    NoHp = noHp,
                    Alamat = alamat
                };

                bool success = _authController.Register(user);

                if (success)
                {
                    MessageBox.Show(
                        "Registrasi berhasil. Silahkan Login.",
                        "Info",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    _authController.showLoginForm(this);
                }
                else
                {
                    MessageBox.Show(
                        "Registrasi gagal. Silahkan coba lagi.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Validasi Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan saat registrasi:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbNoHP_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbAlamat_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
