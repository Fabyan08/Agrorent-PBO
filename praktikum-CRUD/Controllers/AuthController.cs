using System;
using System.Windows.Forms;
using Npgsql;
using praktikum_CRUD;
using praktikum_CRUD.Database;
using praktikum_CRUD.Models;

namespace praktikum_CRUD.Controller
{
    public class AuthController
    {
        private readonly DbContext _dbContext;

        public AuthController()
        {
            _dbContext = new DbContext();
        }

        public bool Login(User user, out string role)
        {
            role = string.Empty;

            try
            {
                using (var conn = new NpgsqlConnection(_dbContext.connStr))
                {
                    conn.Open();

                    string query = @"
                SELECT role 
                FROM pengguna 
                WHERE username = @username AND password = @password
                LIMIT 1";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                role = reader["role"]?.ToString() ?? "";
                                return true;
                            }
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan saat login:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        public bool Register(User user)
        {
            try
            {
                using (var conn = new NpgsqlConnection(_dbContext.connStr))
                {
                    conn.Open();

                    const string query = @"
                        INSERT INTO pengguna (role, nama, password, no_hp, alamat, username) 
                        VALUES ('penyewa', @nama, @password, @no_hp, @alamat, @username)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@no_hp", user.NoHp ?? "");
                        cmd.Parameters.AddWithValue("@alamat", user.Alamat ?? "");
                        cmd.Parameters.AddWithValue("@username", user.Username);

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan saat registrasi:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        public void showRegisterForm(Form currentForm)
        {
            currentForm.Hide();
            var regForm = new RegisterForm();
            regForm.Show();
        }

        public void showLoginForm(Form currentForm)
        {
            currentForm.Hide();
            var loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}
