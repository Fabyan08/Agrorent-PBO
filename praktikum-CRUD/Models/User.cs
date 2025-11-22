using System;

namespace praktikum_CRUD.Models
{
    public class User
    {
        private string _username;
        private string _password;
        private string _noHp;
        private string _alamat;
        private string _nama;   

        public int Id { get; set; }

        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username tidak boleh kosong.");
                if (value.Length < 4)
                    throw new ArgumentException("Username minimal 4 karakter.");
                _username = value;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Password tidak boleh kosong.");
                if (value.Length < 6)
                    throw new ArgumentException("Password minimal 6 karakter.");
                _password = value;
            }
        }

        public string NoHp
        {
            get => _noHp;
            set => _noHp = value ?? "";
        }

        public string Alamat
        {
            get => _alamat;
            set => _alamat = value ?? "";
        }

        public string Nama
        {
            get => _nama;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama tidak boleh kosong.");
                _nama = value;
            }
        }
    }
}
