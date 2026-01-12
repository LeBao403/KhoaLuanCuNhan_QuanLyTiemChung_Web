using System;

namespace QLTiemChung_Web.Models.Kho
{
    public class LoTonKhoViewModel
    {
        public string MaLo { get; set; }
        public string TenVacXin { get; set; }
        public DateTime HanSuDung { get; set; }
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        // cho form nhập:
        public bool Chon { get; set; }
        public int SoLuongNhap { get; set; }
        public int DaSuDung { get; set; }
    }
}
