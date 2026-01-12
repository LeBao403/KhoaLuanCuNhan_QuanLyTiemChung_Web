using System;
using System.Collections.Generic;

namespace QLTiemChung_Web.Models
{
    // Model chứa tất cả data để gửi email
    public class EmailTiemChungViewModel
    {
        public string TenKhachHang { get; set; }
        public string EmailKhachHang { get; set; } // Email người nhận
        public string TenVaccine { get; set; }
        public string MaLo { get; set; }
        public DateTime HanSuDung { get; set; }
        public DateTime NgayTiem { get; set; }
        public string TenBacSiTiem { get; set; }
        public string TinhTrangSauTiem { get; set; }
        public string GhiChu { get; set; }
        public string TenCoSoTiem { get; set; }
    }

    // === (MỚI) EMAIL 1: Nhắc lịch hẹn tiêm ===
    // (Gửi cho từng người tiêm, cho từng phiếu tiêm)
    public class EmailLichHenViewModel
    {
        public string TenKhachHang { get; set; } // Tên người đi tiêm
        public string EmailKhachHang { get; set; }
        public DateTime NgayHen { get; set; }
        public string TenCoSo { get; set; }
        public string DiaChiCoSo { get; set; }

        // Danh sách các vắc xin trong 1 lần hẹn
        public List<string> VaccineList { get; set; } = new List<string>();
    }

    // === (MỚI) EMAIL 2: Xác nhận Đăng ký (Cho phiếu tổng) ===
    // (Gửi cho người đăng ký chính - MaKHDK)
    public class EmailXacNhanDangKyViewModel
    {
        public int MaPhieuDK { get; set; }
        public string TenNguoiDangKy { get; set; }
        public string EmailNguoiDangKy { get; set; }
        public DateTime NgayDangKy { get; set; }
        public string HinhThucDangKy { get; set; }
        public decimal TongTienDaThanhToan { get; set; } // Tổng tiền đã thanh toán (nếu có)

        // Danh sách tất cả các lịch hẹn/người tiêm trong phiếu này
        // (Sẽ tái sử dụng Model ở trên)
        public List<EmailLichHenViewModel> LichHenList { get; set; } = new List<EmailLichHenViewModel>();
    }
}