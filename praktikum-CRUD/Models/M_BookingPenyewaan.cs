using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktikum_CRUD.Models
{
    public class M_BookingPenyewaan
    {
        public int IdBooking { get; set; }

        public int IdPenyewa { get; set; }
        public int IdAlat { get; set; }

        public string NamaPenyewa { get; set; }
        public string NamaAlat { get; set; }

        public DateTime TanggalMulaiRencana { get; set; }
        public DateTime TanggalPengembalianRencana { get; set; }

        public int JumlahUnit { get; set; }
        public decimal TotalBiayaEstimasi { get; set; }

        public string StatusBooking { get; set; }
    }
}