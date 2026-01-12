using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    public class PhieuNhap
    {
        public int MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal? TongTien { get; set; }
        public string MaNV { get; set; }
    }

    public class ChiTietPhieuNhap
    {
        public int MaChiTietPN { get; set; }
        public int MaPN { get; set; }
        public string MaLo { get; set; }
        public decimal? DonGia { get; set; }
    }

    //public class LoVaccine
    //{
    //    public string MaLo { get; set; }
    //    public string MaVaccine { get; set; }
    //    public string TinhTrang { get; set; }
    //    public DateTime HanSuDung { get; set; }
    //    public int SoLuongNhap { get; set; }
    //    public int DaSuDung { get; set; }
    //    public decimal DonGia { get; set; }
    //}

    public class PhieuXuat
    {
        public int MaPX { get; set; }
        public string MaNV { get; set; }
        public DateTime NgayXuat { get; set; }
        public int CoSoNhan { get; set; }
    }

    public class ChiTietPhieuXuat
    {
        public int MaChiTietPX { get; set; }
        public int MaPX { get; set; }
        public string MaLo { get; set; }
        public int SoLuongXuat { get; set; }
    }
}