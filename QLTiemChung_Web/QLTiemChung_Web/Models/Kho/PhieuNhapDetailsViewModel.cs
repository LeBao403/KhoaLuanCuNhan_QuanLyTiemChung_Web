using System;
using System.Collections.Generic;

namespace QLTiemChung_Web.Models.Kho
{
    public class PhieuNhapDetailsViewModel
    {
        public int MaPN { get; set; }
        public DateTime NgayNhap { get; set; }

        public string TenCoSoNhan { get; set; }
        public string MaNV { get; set; }

        public decimal? TongTien { get; set; }
        public int TrangThai { get; set; }   // 0 = chờ duyệt, 1 = duyệt, 2 = từ chối

        public List<PhieuNhapChiTietItem> ChiTiet { get; set; } = new List<PhieuNhapChiTietItem>();
    }

    public class PhieuNhapChiTietItem
    {
        public string MaLo { get; set; }
        public string TenVacXin { get; set; }
        public DateTime HanSuDung { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }   // giá 1 liều hoặc tổng, tuỳ bạn dùng
    }
}
