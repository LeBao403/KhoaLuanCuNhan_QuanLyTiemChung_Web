// Models/DashboardViewModel.cs
using System;
using System.Collections.Generic;

namespace QLTiemChung_Web.Models
{
    public class DashboardViewModel
    {
        // Total
        public decimal TongDoanhThu { get; set; }

        // Retail (Lẻ)
        public decimal DoanhThuLe { get; set; }
        public int SoLuongLe { get; set; } // New: Count of retail transactions/injections

        // Package (Gói)
        public decimal DoanhThuGoi { get; set; }
        public int SoLuongGoi { get; set; } // New: Count of packages sold

        // Other stats
        public int TongMuiTiem { get; set; }
        public int SoPhieuNhap { get; set; }
        public int SoPhieuXuat { get; set; }

        // Chart
        public List<string> ChartLabels { get; set; } = new List<string>();
        public List<decimal> ChartValues { get; set; } = new List<decimal>();
    }
}