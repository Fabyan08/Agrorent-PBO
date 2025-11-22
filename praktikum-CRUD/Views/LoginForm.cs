using System;
using System.Windows.Forms;
using praktikum_CRUD.Controller;
using praktikum_CRUD.Models;
using praktikum_CRUD.Views;
using praktikum_CRUD.Views.Penyewa; 

namespace praktikum_CRUD
{
    public partial class LoginForm : Form
    {
        private readonly AuthController _authController;

        public LoginForm()
        {
            InitializeComponent();
            _authController = new AuthController();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = true;
        }

        private void registerLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _authController.showRegisterForm(this);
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
            string username = tbUsername.Text.Trim();
            string password = tbPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Username dan Password harus di isi",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            User user = new User
            {
                Username = username,
                Password = password
            };

            string role;
            bool isAuthenticated = _authController.Login(user, out role);

            if (isAuthenticated)
            {
                MessageBox.Show(
                    $"Login berhasil. Selamat datang {user.Username}",
                    "Sukses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                if (role.Equals("admin", StringComparison.OrdinalIgnoreCase))
                {
                    var home = new V_Homepage();
                    home.StartPosition = FormStartPosition.CenterScreen;
                    home.Show();
                    this.Hide();
                }
                else if (role.Equals("penyewa", StringComparison.OrdinalIgnoreCase) ||
                         role.Equals("user", StringComparison.OrdinalIgnoreCase))
                {
                    var dashboardPenyewa = new V_Dashboard();
                    dashboardPenyewa.StartPosition = FormStartPosition.CenterScreen;
                    dashboardPenyewa.Show();
                    this.Hide();
                }
                else
                {
                    var home = new V_Homepage();
                    home.StartPosition = FormStartPosition.CenterScreen;
                    home.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show(
                    "Username atau Password salah. Silahkan periksa kredensial akun anda!!!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
