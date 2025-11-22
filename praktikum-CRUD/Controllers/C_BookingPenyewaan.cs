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
    public class C_BookingPenyewaan
    {
        private readonly DbContext _dbContext;

        public C_BookingPenyewaan()
        {
            _dbContext = new DbContext();
        }

        public DataTable GetDataBooking(string keyword = "")
        {
            var dt = new DataTable();

            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();

                string sql = @"
                        SELECT
                            b.id_booking,
                            p.id_pengguna    AS id_penyewa,
                            a.id_alat        AS id_alat,
                            p.nama           AS nama_penyewa,
                            a.nama_alat      AS nama_alat,
                            b.tanggal_mulai_rencana,
                            b.tanggal_pengembalian_rencana,
                            b.jumlah_unit,
                            b.total_biaya_estimasi,
                            b.status_booking
                        FROM booking_penyewaan b
                        JOIN pengguna p
                            ON p.id_pengguna = b.id_penyewa
                        JOIN alat_pertanian a
                            ON a.id_alat = b.id_alat
                    ";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += @"
                            WHERE
                                LOWER(p.nama) LIKE @kw
                                OR LOWER(a.nama_alat) LIKE @kw
                                OR CAST(b.id_booking AS TEXT) LIKE @kw
                                OR LOWER(b.status_booking::text) LIKE @kw
                        ";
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

        public void UbahStatusBooking(int idBooking, string newStatus)
        {
            using (var conn = new NpgsqlConnection(_dbContext.connStr))
            {
                conn.Open();

                string sql = @"
                    UPDATE booking_penyewaan
                    SET status_booking = @status::status_booking_enum
                    WHERE id_booking = @id
                ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", idBooking);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
