using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Data;
using Npgsql;
using praktikum_CRUD.Database;

namespace praktikum_CRUD.Controller
{
    public class C_Penyewa
    {
        private readonly DbContext _dbContext;

        public C_Penyewa()
        {
            _dbContext = new DbContext();
        }

        public DataTable GetDataPenyewa(string keyword = "")
        {
            var dt = new DataTable();

            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();

                string sql = @"
                        SELECT id_pengguna, nama, username, no_hp, alamat, role
                        FROM pengguna
                        WHERE role = 'penyewa'";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += @"
                          AND (
                                LOWER(nama) LIKE @kw
                             OR LOWER(username) LIKE @kw
                             OR LOWER(no_hp) LIKE @kw
                             OR LOWER(alamat) LIKE @kw
                          )";
                }

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        cmd.Parameters.AddWithValue("@kw", $"%{keyword.ToLower()}%");
                    }

                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public void HapusPenyewa(int idPengguna)
        {
            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();

                string sql = "DELETE FROM pengguna WHERE id_pengguna = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idPengguna);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
