using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    public class LoVaccineViewModel
    {
        public string MaLo { get; set; }
        public string MaVaccine { get; set; }
        public string TenVaccine { get; set; }
        public string TinhTrang { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuongNhap { get; set; }
        public int DaSuDung { get; set; }
        public decimal DonGia { get; set; }

        public int ConLai => SoLuongNhap - DaSuDung;
    }
}