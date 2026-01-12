using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models.Kho
{
    public class PhieuNhapListItem
    {
        public int MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public string TenCoSoNhan { get; set; }
        public string MaNV { get; set; }
        public decimal? TongTien { get; set; }
        public int TrangThai { get; set; } // 0 = chờ duyệt, 1 = duyệt, 2 = từ chối
    }
}
