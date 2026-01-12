using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    public class HoaDon
    {
        public int MaHD { get; set; }
        public string MaKH { get; set; }
        public int? MaPhieuTiem { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public decimal? TongTien { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public string HinhThucThanhToan { get; set; }
    }

    public class ChiTietHoaDon
    {
        public int MaCTHD { get; set; }
        public int MaHD { get; set; }
        public int MaChiTietPhieuTiem { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class PhieuDKGoi
    {
        public int MaPhieuDKGoi { get; set; }
        public int MaGoi { get; set; }
        public string MaKH { get; set; }
        public int SoMuiDaTiem { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public string TinhTrang { get; set; }

        // --- ĐÃ SỬA: BỔ SUNG CÁC FIELD CẦN CHO THANH TOÁN (Tránh lỗi CS0117) ---
        public string TrangThaiThanhToan { get; set; }
        public string HinhThucThanhToan { get; set; }
    }

    // === 1. MODEL LỌC (DÙNG CHO CONTROLLER) ===
    public class HoaDonFilterModel
    {
        public DateTime? NgayDangKy { get; set; } = DateTime.Today;

        public DateTime? NgayKetThuc { get; set; }
        public string SDT { get; set; }
        public string TrangThaiThanhToan { get; set; } = "Chưa thanh toán";
        public int? MaPhieuDK { get; set; }
    }

    // === 2. MODEL HIỂN THỊ (DÙNG CHO VIEW INDEX) ===
    public class HoaDonIndexViewModel
    {
        public int MaPhieuDK { get; set; }
        public string TenNguoiDangKy { get; set; }
        public string SDTNguoiDangKy { get; set; }
        public DateTime NgayDangKy { get; set; }
        public string HinhThucDangKy { get; set; }
        public string TrangThaiPhieuDK { get; set; }

        public string TrangThaiThanhToan { get; set; }
        public decimal TongTienPhaiThu { get; set; }

    }

    // -------------------------------------------------------------------
    // === 3. VIEW MODEL CHO CHI TIẾT THANH TOÁN (THU NGAN/CHITIETTHANHTOAN) ===
    // -------------------------------------------------------------------

    public class ChiTietThanhToanViewModel
    {
        // Thông tin tổng quan của Phiếu ĐK
        public int MaPhieuDK { get; set; }
        public string TenNguoiDK { get; set; }
        public string SDTNguoiDK { get; set; }
        public decimal TongTienPhaiThu { get; set; }
        public string TrangThaiThanhToanChung { get; set; }

        // Danh sách các khoản mục cần thanh toán/đã thanh toán
        public List<KhoanThanhToanItem> Items { get; set; } = new List<KhoanThanhToanItem>();
    }

    public class KhoanThanhToanItem
    {
        // Thông tin người tiêm
        public string TenNguoiTiem { get; set; }
        public string QuanHe { get; set; }

        // Thông tin khoản thu
        public string LoaiDichVu { get; set; } // "Vaccine Lẻ" hoặc "Gói Vaccine"
        public int MaChungTu { get; set; } // MaHD hoặc MaPhieuDKGoi
        public decimal TongTien { get; set; }
        public string TrangThaiTT { get; set; }
        public string HinhThucTT { get; set; }
        public DateTime? NgayTT { get; set; }
    }


    public class HoaDonPrintViewModel
    {
        public int MaPhieuDK { get; set; }

        // --- Thông tin Khách hàng (Người trả tiền) ---
        public string TenKhachHang { get; set; }
        public string SDTKhachHang { get; set; }

        // --- Thông tin Hóa đơn ---
        public DateTime NgayThanhToan { get; set; }
        public string HinhThucThanhToan { get; set; }
        public decimal TongTien { get; set; }

        // --- [MỚI] Thông tin Đơn vị & Người lập ---
        // Lấy từ Session["HoTen"] và Session["MaNV"]
        public string TenNhanVien { get; set; }
        public string MaNhanVien { get; set; }

        // Lấy từ DB (dựa trên phiếu tiêm) hoặc Session["MaCoSo"]
        public string TenCoSo { get; set; }
        public string DiaChiCoSo { get; set; }

        // --- Danh sách chi tiết ---
        public List<ChiTietLePrintItem> ChiTietLe { get; set; } = new List<ChiTietLePrintItem>();
        public List<ChiTietGoiPrintItem> ChiTietGoi { get; set; } = new List<ChiTietGoiPrintItem>();
    }

    public class ChiTietLePrintItem
    {
        public string TenVaccine { get; set; }
        public string MaLo { get; set; }
        public decimal DonGia { get; set; }
        public string TenNguoiTiem { get; set; } // Tên người được tiêm
    }

    public class ChiTietGoiPrintItem
    {
        public string TenGoiVaccine { get; set; }
        public decimal DonGia { get; set; }
        public string TenNguoiTiem { get; set; }
    }
    //====================================================
    //=== HÓA ĐƠN CHO QUẢN TRỊ VIÊN (AREA: ADMIN) ========
    //====================================================
    public class HoaDonAdminFilterModel
    {
        public DateTime? FromDate { get; set; }   // lọc theo ngày thanh toán
        public DateTime? ToDate { get; set; }
        public int? MaCoSo { get; set; }          // cơ sở tiêm
        public string TrangThaiThanhToan { get; set; } // "Đã thanh toán", "Chưa thanh toán" hoặc null = tất cả
        public string Keyword { get; set; }       // tìm theo SDT / tên KH / Mã KH
    }
    public class PagingInfo
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }

        public int TotalPages
        {
            get
            {
                if (PageSize <= 0) return 1;
                return (int)Math.Ceiling(TotalItems / (double)PageSize);
            }
        }
    }
    public class HoaDonAdminIndexViewModel
    {
        // list hoá đơn sau khi đã phân trang
        public IList<HoaDonAdminListItem> Items { get; set; }

        public HoaDonAdminFilterModel Filter { get; set; }
        public PagingInfo Paging { get; set; }

        public IList<System.Web.Mvc.SelectListItem> CoSoList { get; set; }
        public IList<System.Web.Mvc.SelectListItem> TrangThaiList { get; set; }
    }
    // === Dùng cho trang Admin/HoaDon/Index ===
    public class HoaDonAdminListItem
    {
        public int MaHD { get; set; }
        public string MaKH { get; set; }
        public string TenKhachHang { get; set; }
        public string SDT { get; set; }

        public int? MaPhieuTiem { get; set; }
        public DateTime? NgayTiem { get; set; }

        public DateTime? NgayThanhToan { get; set; }
        public decimal TongTien { get; set; }

        public int? MaCoSo { get; set; }
        public string TenCoSo { get; set; }

        public string TrangThaiThanhToan { get; set; }
        public string HinhThucThanhToan { get; set; }
    }

    // === Dùng cho trang Admin/HoaDon/Details ===
    public class HoaDonAdminDetailItem
    {
        public int MaCTHD { get; set; }
        public int MaChiTietPhieuTiem { get; set; }

        public string TenNguoiTiem { get; set; }
        public string TenVaccine { get; set; }
        public string MaLo { get; set; }
        public int? MuiThuMay { get; set; }
        public DateTime? NgayHen { get; set; }
        public DateTime? NgayTiem { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class HoaDonAdminDetailViewModel
    {
        // Thông tin hóa đơn
        public int MaHD { get; set; }
        public string MaKH { get; set; }
        public string TenKhachHang { get; set; }
        public string SDTKhachHang { get; set; }

        public int? MaPhieuTiem { get; set; }
        public DateTime? NgayTiem { get; set; }

        public int? MaCoSo { get; set; }
        public string TenCoSo { get; set; }

        public DateTime? NgayThanhToan { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public string HinhThucThanhToan { get; set; }

        public decimal TongTien { get; set; }

        // Chi tiết các mũi trong hóa đơn
        public List<HoaDonAdminDetailItem> ChiTiet { get; set; } = new List<HoaDonAdminDetailItem>();
    }
}