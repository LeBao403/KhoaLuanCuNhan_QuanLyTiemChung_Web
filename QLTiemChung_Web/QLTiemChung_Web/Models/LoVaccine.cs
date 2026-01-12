using System;
using System.Collections.Generic;

namespace QLTiemChung_Web.Models
{
    public class LoVaccine
    {
        public string MaLo { get; set; }
        public string MaVaccine { get; set; }
        public string TinhTrang { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuongNhap { get; set; }
        public int DaSuDung { get; set; }
        public decimal DonGia { get; set; }

        // Thông tin join thêm
        public string TenVacXin { get; set; }
        public string TenLoaiVaccine { get; set; }
        public string MoTa { get; set; }
    }
}
