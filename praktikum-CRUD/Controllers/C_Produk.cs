using Microsoft.VisualBasic.ApplicationServices;
using Npgsql;
using praktikum_CRUD.Database;
using praktikum_CRUD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktikum_CRUD.Controllers
{
    public class C_Produk
    {
        private DbContext Context;

        public C_Produk()
        {
            Context = new DbContext();
        }

        public List<Product> MelihatProduk()
        {
            List<Product> produks = new List<Product>();
            using (var conn = new NpgsqlConnection(Context.connStr))
            {
                conn.Open();
                string query = "SELECT id,nama_produk,harga,stok from products";

                using (var conn2 = new NpgsqlCommand(query, conn))
                {
                    using (var reader = conn2.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            produks.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                nama_produk = reader.GetString(1),
                                harga = reader.GetInt32(2),
                                stok = reader.GetInt32(3),
                                //created_at = reader.GetDateTime(4),
                            });
                        }
                        return produks;
                    }
                }
            }

        }

        public void SimpanProduk(Product produk)
        {
            using (var conn = new NpgsqlConnection(Context.connStr))
            {
               conn.Open();
               string query = "INSERT INTO products (nama_produk,harga,stok) VALUES (@nama,@harga,@stok)";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", produk.nama_produk);
                    cmd.Parameters.AddWithValue("@harga", produk.harga);
                    cmd.Parameters.AddWithValue("@stok", produk.stok);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}