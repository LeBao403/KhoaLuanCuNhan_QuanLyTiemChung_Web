using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    public class PHIEUKHAMSANGLOC
    {
        public int MaPhieu { get; set; }
        public DateTime? NgayKham { get; set; }
        public int? STT { get; set; }
        public decimal? ChieuCao { get; set; }
        public decimal? CanNang { get; set; }
        public int? Mach { get; set; }
        public string HuyetAp { get; set; }
        public int? NhipTho { get; set; }
        public string KetLuan { get; set; }
        public string GhiChu { get; set; }
        public string MaBacSiKham { get; set; }
    }
}