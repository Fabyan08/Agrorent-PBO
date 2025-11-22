using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktikum_CRUD.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string nama_produk { get; set; }
        public int harga { get; set; }
        public int stok { get; set; }
    }
}
