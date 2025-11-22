using System;
using System.Data;
using Npgsql;
using praktikum_CRUD.Database;
using praktikum_CRUD.Models;

namespace praktikum_CRUD.Controller
{
    public class C_Alat
    {
        private readonly DbContext _dbContext;

        public C_Alat()
        {
            _dbContext = new DbContext();
        }

        public DataTable GetDataAlat(string keyword = "")
        {
            var dt = new DataTable();

            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();

                string query =
                    "SELECT id_alat, nama_alat, deskripsi_alat, " +
                    "       harga_sewa_per_hari, stok, status, gambar_path " +
                    "FROM alat_pertanian";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query += " WHERE LOWER(nama_alat) LIKE @keyword " +
                             "    OR LOWER(deskripsi_alat) LIKE @keyword";
                }

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        cmd.Parameters.AddWithValue("@keyword", $"%{keyword.ToLower()}%");
                    }

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public void HapusAlat(int idAlat)
        {
            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();
                string query = "DELETE FROM alat_pertanian WHERE id_alat = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idAlat);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SimpanAlat(M_Alat alat, bool isEdit)
        {
            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();

                string sql;

                if (isEdit)
                {
                    sql = @"
UPDATE alat_pertanian
SET
    nama_alat = @nama,
    deskripsi_alat = @deskripsi,
    harga_sewa_per_hari = @harga,
    stok = @stok,
    status = CAST(@status AS status_alat_enum),
    gambar_path = @gambar
WHERE id_alat = @id;
";
                }
                else
                {
                    sql = @"
INSERT INTO alat_pertanian
    (nama_alat, deskripsi_alat, harga_sewa_per_hari, stok, status, gambar_path)
VALUES
    (@nama, @deskripsi, @harga, @stok,
     CAST(@status AS status_alat_enum),
     @gambar);
";
                }

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", alat.NamaAlat);
                    cmd.Parameters.AddWithValue("@deskripsi", (object?)alat.DeskripsiAlat ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@harga", alat.HargaSewaPerHari);
                    cmd.Parameters.AddWithValue("@stok", alat.Stok);
                    cmd.Parameters.AddWithValue("@status", alat.Status);

                    if (string.IsNullOrWhiteSpace(alat.GambarPath))
                        cmd.Parameters.AddWithValue("@gambar", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@gambar", alat.GambarPath);

                    if (isEdit)
                    {
                        cmd.Parameters.AddWithValue("@id", alat.IdAlat);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Card Penyewa
        public List<M_Alat> GetAlatList(string keyword = "", bool hanyaTersedia = true)
        {
            var list = new List<M_Alat>();

            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();

                string query = @"
                    SELECT id_alat, nama_alat, deskripsi_alat,
                           harga_sewa_per_hari, stok, status, gambar_path
                    FROM alat_pertanian
                    WHERE 1=1
                ";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query += @"
                        AND (
                               LOWER(nama_alat) LIKE @kw
                            OR LOWER(deskripsi_alat) LIKE @kw
                        )";
                }

                if (hanyaTersedia)
                {
                    query += " AND status = 'Tersedia'";
                }

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        cmd.Parameters.AddWithValue("@kw", $"%{keyword.ToLower()}%");
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var alat = new M_Alat
                            {
                                IdAlat = reader.GetInt32(reader.GetOrdinal("id_alat")),
                                NamaAlat = reader["nama_alat"]?.ToString() ?? "",
                                DeskripsiAlat = reader["deskripsi_alat"]?.ToString() ?? "",
                                HargaSewaPerHari = reader.GetDecimal(reader.GetOrdinal("harga_sewa_per_hari")),
                                Stok = reader.GetInt32(reader.GetOrdinal("stok")),
                                Status = reader["status"]?.ToString() ?? "",
                                GambarPath = reader["gambar_path"]?.ToString()
                            };

                            list.Add(alat);
                        }
                    }
                }
            }

            return list;
        }
    }
}
