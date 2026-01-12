using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models.Kho
{
    public class PhieuXuatListItem
    {
        public int MaPX { get; set; }
        public DateTime NgayXuat { get; set; }
        public int? MaCoSoXuat { get; set; }
        public string TenCoSoXuat { get; set; }
        public int CoSoNhan { get; set; }
        public string TenCoSoNhan { get; set; }
        public string MaNV { get; set; }
        public decimal? TongTien { get; set; }
        public int? TrangThai { get; set; }
    }
}
