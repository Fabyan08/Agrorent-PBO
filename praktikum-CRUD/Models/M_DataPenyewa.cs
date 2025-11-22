using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktikum_CRUD.Models
{
    public class M_DataPenyewa : User
    {
        public int IdPengguna
        {
            get => Id;
            set => Id = value;
        }

        public string Nama { get; set; }

        public string Role { get; set; } = "penyewa";
    }
}