using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktikum_CRUD.Models
{
    public class M_Alat
    {
        public int IdAlat { get; set; }
        public string NamaAlat { get; set; }
        public string DeskripsiAlat { get; set; }
        public decimal HargaSewaPerHari { get; set; }
        public int Stok { get; set; }
        public string Status { get; set; }
        public string GambarPath { get; set; }
    }
}