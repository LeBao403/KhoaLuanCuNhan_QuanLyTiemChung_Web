using System;
using System.Collections.Generic;

namespace QLTiemChung_Web.Models.Kho
{
    // Một dòng lô vaccine đang tồn trong kho tổng để xuất đi
    public class LoTonKhoXuatItem
    {
        public string MaLo { get; set; }
        public string TenVacXin { get; set; }
        public DateTime HanSuDung { get; set; }
        public decimal DonGia { get; set; }

        public int TonKho { get; set; }          // tồn hiện tại ở kho tổng
        public bool Chon { get; set; }           // checkbox chọn
        public int SoLuongXuat { get; set; }     // số lượng muốn xuất
    }

    // Model cho màn Tạo phiếu xuất
    public class PhieuXuatCreateViewModel
    {
        public int MaCoSoXuat { get; set; }   // CƠ SỞ XUẤT
        public int MaCoSoNhan { get; set; }   // CƠ SỞ NHẬN
        public DateTime? NgayXuat { get; set; }
        public string MaNV { get; set; }

        public List<LoTonKhoXuatItem> DanhSachLo { get; set; }
            = new List<LoTonKhoXuatItem>();
    }
    public class PhieuXuatDetailsViewModel
    {
        public int MaPX { get; set; }
        public string MaNV { get; set; }
        public DateTime NgayXuat { get; set; }
        public int MaCoSoXuat { get; set; }
        public string TenCoSoXuat { get; set; }
        public int MaCoSoNhan { get; set; }
        public string TenCoSoNhan { get; set; }
        public decimal TongTien { get; set; }
        public int TrangThai { get; set; }
        public string GhiChu { get; set; }
        public List<ChiTietPhieuXuatItem> DanhSachChiTiet { get; set; }
    }

    public class ChiTietPhieuXuatItem
    {
        public string MaLo { get; set; }
        public string TenVacXin { get; set; }
        public DateTime HanSuDung { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuongXuat { get; set; }
    }
}
