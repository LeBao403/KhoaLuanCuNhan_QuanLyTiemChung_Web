using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    public class LichHenSapToiViewModel
    {
        public int MaPhieu { get; set; }
        public string TenVaccine { get; set; }
        public DateTime NgayHen { get; set; }
        public string CoSoTiem { get; set; }
        public int MuiThuMay { get; set; }

        public bool DaThanhToan { get; set; }
    }
}