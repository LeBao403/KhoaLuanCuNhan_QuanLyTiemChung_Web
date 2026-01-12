using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    public class Phong
    {
        public int MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int MaCoSo { get; set; }
        public string LoaiPhong { get; set; } // "Khám sàng lọc" / "Tiêm chủng"
        public bool TrangThai { get; set; }
    }
}