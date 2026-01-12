using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    // =======================================================================
    // === 1. ENTITY MODELS (CÁC LỚP CƠ SỞ MAP VỚI DATABASE)
    // =======================================================================

    #region === ENTITY MODELS ===

    //public class Phong
    //{
    //    public int MaPhong { get; set; }
    //    public string TenPhong { get; set; }
    //    public int MaCoSo { get; set; }
    //    public string LoaiPhong { get; set; }
    //    public bool TrangThai { get; set; }
    //}
    public class PhieuDangKy
    {
        public int MaPhieuDK { get; set; }
        public string MaKHDK { get; set; }
        public DateTime NgayDangKy { get; set; }
        public string HinhThucDangKy { get; set; }
        public string TrangThai { get; set; }
    }

    public class NguoiTiemDK
    {
        public int MaNguoiDK { get; set; }
        public int MaPhieuDK { get; set; }
        public string MaKH { get; set; }
        public string QuanHe { get; set; }
    }

    public class PhieuTiem
    {
        public int MaPhieu { get; set; }
        public int MaNguoiDK { get; set; }
        public int? MaPhieuDKGoi { get; set; }
        public string Loai { get; set; }
        public DateTime NgayLap { get; set; }
        public int TongSoMui { get; set; }
        public int MaCoSo { get; set; }
        public string TrangThai { get; set; }

        public int? STT { get; set; }
        public int? MaPhongTiem { get; set; } // (Thêm mới)
    }

    public class PhieuKhamSangLoc
    {
        public int MaPhieu { get; set; }
        public DateTime NgayKham { get; set; }
        public decimal? ChieuCao { get; set; }
        public decimal? CanNang { get; set; }
        public int? Mach { get; set; }
        public string HuyetAp { get; set; }
        public int? NhipTho { get; set; }
        public string KetLuan { get; set; }
        public string GhiChu { get; set; }
        public string MaBacSiKham { get; set; }
        public int? MaPhong { get; set; }
    }

    public class ChiTietPhieuTiem
    {
        public int MaChiTietPhieuTiem { get; set; }
        public int MaPhieu { get; set; }
        public string MaLo { get; set; }
        public string HinhThucTiem { get; set; }
        public int? MuiThuMay { get; set; }
        public string BacSiTiem { get; set; }
        public string TinhTrangSauTiem { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayHen { get; set; }
        public DateTime? NgayTiem { get; set; }
    }

    #endregion

    // =======================================================================
    // === 2. VIEWMODELS / DTOs (THEO LUỒNG NGHIỆP VỤ)
    // =======================================================================

    #region === NGHIỆP VỤ 1: ĐĂNG KÝ (Tạo & Xem Phiếu Đăng Ký) ===

    // --- Models cho TẠO MỚI Phiếu Đăng Ký ---

    // (Dùng để đóng gói toàn bộ Form gửi về Controller)
    public class PhieuDangKyCreateModel
    {
        [Required(ErrorMessage = "Vui lòng chọn người đăng ký chính.")]
        public string MaKHDK { get; set; } // Mã KH của người đang đứng ra đăng ký

        public List<NguoiTiemViewModel> DanhSachNguoiTiem { get; set; }

        public PhieuDangKyCreateModel()
        {
            DanhSachNguoiTiem = new List<NguoiTiemViewModel>();
        }
    }

    // (Dùng để đại diện cho 1 card người tiêm trong "giỏ hàng" JS)
    public class NguoiTiemViewModel
    {
        [Required]
        public string MaKH { get; set; }
        public string HoTen { get; set; } // Dùng để hiển thị

        [Required(ErrorMessage = "Vui lòng nhập quan hệ.")]
        public string QuanHe { get; set; } // Quan hệ với MaKHDK

        [Required]
        public int MaCoSo { get; set; }

        [Required]
        public DateTime NgayHen { get; set; }

        // === (MỚI) TÙY CHỌN LỊCH TIÊM GÓI ===
        // 0: Tiêm tất cả trong 1 ngày (Mặc định)
        // 1: Chia lịch theo khoảng cách
        public int CachTiemGoi { get; set; } = 0;


        // Khoảng cách giữa các đợt (Tính bằng Tháng cho dễ, hoặc Ngày)
        // Mặc định 1 tháng nếu chọn cách 1
        public int KhoangCachThang { get; set; } = 1;


        // Danh sách các Mã Lô (Lẻ) hoặc Mã Gói (Gói)
        public List<string> SelectedVaccineOrGoiIds { get; set; }
    }

    // (DÙNG CHO FORM THÊM KHÁCH HÀNG MỚI (TAB 2 VÀ MODAL))
    public class KhachHangCreateModel
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc.")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Ngày sinh là bắt buộc.")]
        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }

        [Required(ErrorMessage = "Giới tính là bắt buộc.")]
        public string GioiTinh { get; set; }

        [Required(ErrorMessage = "SĐT là bắt buộc.")]
        public string SDT { get; set; }

        public string CCCD { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }

        // Thông tin người giám hộ (Nếu có)
        public bool CoNguoiGiamHo { get; set; }
        public string NGH_HoTen { get; set; }
        public string NGH_SDT { get; set; }
        public string NGH_MoiQuanHe { get; set; }
    }

    // (Dùng cho kết quả tìm kiếm Vắc xin/Gói (AJAX Select2))
    public class VaccineGoiSearchResult
    {
        public string Id { get; set; } // Sẽ là MaLo (Lẻ) hoặc MaGoi (Gói)
        public string TenHienThi { get; set; }
        public string Loai { get; set; } // "Lẻ" hoặc "Gói"
        public decimal Gia { get; set; }
    }


    // --- Models cho XEM & LỌC Phiếu Đăng Ký (Sau khi tạo) ---

    public class PhieuDangKyFilterModel
    {
        [Phone(ErrorMessage = "SĐT không hợp lệ.")]
        public string SDT { get; set; }

        public string HinhThucDangKy { get; set; }

        [Display(Name = "Từ ngày")]
        public DateTime? FromDate { get; set; }

        [Display(Name = "Đến ngày")]
        public DateTime? ToDate { get; set; }
    }

    public class PhieuDangKyViewModel
    {
        public int MaPhieuDK { get; set; }
        public string TenNguoiDangKy { get; set; }
        public string SDTNguoiDangKy { get; set; }
        public DateTime NgayDangKy { get; set; }
        public string HinhThucDangKy { get; set; }
        public int SoNguoiTiem { get; set; }
        public string TrangThai { get; set; }
    }

    public class PhieuDangKyDetailsViewModel
    {
        public PhieuDangKy PhieuDangKy { get; set; }
        public KhachHang NguoiDangKy { get; set; }
        public List<NguoiTiemDetailsViewModel> DanhSachNguoiTiem { get; set; } = new List<NguoiTiemDetailsViewModel>();
    }

    // Model cho mỗi người tiêm trong danh sách (Tối đa 5 người)
    public class NguoiTiemDetailsViewModel
    {
        public NguoiTiemDK NguoiTiemDK { get; set; } // Chứa MaNguoiDK, MaKH, QuanHe
        public KhachHang KhachHang { get; set; }     // Thông tin cá nhân của người tiêm

        // Danh sách các phiếu tiêm (các lần hẹn) của người này
        public List<PhieuTiemFullDetails> PhieuTiemList { get; set; } = new List<PhieuTiemFullDetails>();
    }

    // Model cho mỗi phiếu tiêm (lần hẹn)
    public class PhieuTiemFullDetails
    {
        public PhieuTiem PhieuTiem { get; set; }
        public string TenCoSo { get; set; }

        public string TenPhongKSL { get; set; }

        public DateTime NgayHenDisplay { get; set; }
        public int? STT { get; set; }

        // Danh sách các mũi tiêm trong lần hẹn đó
        public List<ChiTietTiemViewModel> ChiTietTiemList { get; set; } = new List<ChiTietTiemViewModel>();

        public bool DaThanhToan { get; set; }
        public string MaHienThiHoaDon { get; set; }
    }

    // Model cho mỗi mũi tiêm chi tiết
    public class ChiTietTiemViewModel
    {
        public ChiTietPhieuTiem ChiTietPhieuTiem { get; set; }
        public string TenVaccine { get; set; }
        public string TenBacSi { get; set; }
    }

    // Model phân biệt khi khách hàng ĐẶT LỊCH TIÊM NGAY với vaccine hay gói
    public class Select2ResultItem
    {
        public string Id { get; set; }
        public string TenHienThi { get; set; }
        public decimal Gia { get; set; }
        public string Loai { get; set; } // "Lẻ" hoặc "Gói"
    }

    // Class hỗ trợ lưu thông tin phác đồ sau khi tính toán
    public class ChiTietPhacDoItem
    {
        public string MaVaccine { get; set; }
        public string TenVaccine { get; set; }
        public string MaLoTemp { get; set; } // Lô tìm được
        public int MuiThuMay { get; set; }   // Mũi số mấy
        public DateTime NgayHenDuKien { get; set; } // Ngày tính toán được
    }

    #endregion

    #region === NGHIỆP VỤ 2: KHÁM SÀNG LỌC ===

    public class HenKhamViewModel
    {
        public int MaPhieu { get; set; } // Mã Phiếu Tiêm
        public DateTime NgayHen { get; set; }

        // Thêm STT (Số thứ tự)
        public int? STT { get; set; }

        // Thông tin Khách hàng
        public string MaKH { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SDT { get; set; }

        // Thông tin Khám
        public string TrangThaiPhieuTiem { get; set; } // 'Đang thực hiện'
        public string KetLuanKham { get; set; } // NULL nếu chưa khám
    }

    // (Model chứa TOÀN BỘ dữ liệu Form Khám Sàng Lọc (Gửi về Server))
    public class KhamSangLocSubmitModel
    {
        [Required]
        public int MaPhieu { get; set; } // Mã Phiếu Tiêm (Khóa chính của PHIEUKHAMSANGLOC)

        [Required]
        public string MaKH { get; set; } // Mã KH (Để cập nhật tiền sử)

        [Required]
        public DateTime NgayKham { get; set; }

        public decimal? ChieuCao { get; set; }
        public decimal? CanNang { get; set; }
        public int? Mach { get; set; }
        public string HuyetAp { get; set; }
        public int? NhipTho { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn kết luận.")]
        public string KetLuan { get; set; }
        public string GhiChu { get; set; }

        [Required]
        public string MaBacSiKham { get; set; }

        // Danh sách các Mã Tiền Sử Y Tế (MaTSYT) đã được check
        public List<string> TienSuDaChon { get; set; } = new List<string>();
    }

    #endregion

    #region === NGHIỆP VỤ 3: TIÊM CHỦNG (Thực hiện tiêm) ===

    // --- Class con dùng chung cho 2 luồng tiêm ---
    // (Chứa thông tin từ phiếu KSL để hiển thị ở màn hình tiêm)
    public class KhamSangLocInfo
    {
        public string KetLuan { get; set; } // "Đủ điều kiện"
        public string GhiChu { get; set; }
        public string TenBacSiKham { get; set; }
        public decimal? ChieuCao { get; set; }
        public decimal? CanNang { get; set; }
        public int? Mach { get; set; }
        public string HuyetAp { get; set; }
        public int? NhipTho { get; set; }
        public string TenPhongKham { get; set; } // Tên phòng KSL đã khám
    }


    // --- Luồng 1: Quản lý theo TỪNG MŨI TIÊM (Có vẻ là luồng cũ?) ---

    // (Model cho DANH SÁCH CHỜ TIÊM (Trang Index))
    // (Đại diện cho 1 dòng trong danh sách chờ)
    public class DanhSachChoTiemViewModel
    {
        public int MaChiTietPhieuTiem { get; set; }
        public int MaPhieuTiem { get; set; }
        public int? STT { get; set; } // STT từ PHIEUTIEM

        // Thông tin Bệnh nhân
        public string HoTenBenhNhan { get; set; }
        public string MaKH { get; set; }

        // Thông tin Mũi tiêm
        public string TenVaccine { get; set; }
        public string LoaiTiem { get; set; } // Lẻ / Gói
        public string MaLo { get; set; }
        public DateTime HanSuDung { get; set; }

        // Trạng thái (luôn là 'Đang thực hiện' vì ta lọc vậy)
        public string TrangThaiPhieuTiem { get; set; }
    }

    // (Model cho TRANG CHI TIẾT THỰC HIỆN TIÊM)
    // (Dùng cho cả [GET] hiển thị và [POST] cập nhật)
    public class ThucHienTiemViewModel
    {
        // 1. Thông tin mũi tiêm (để submit)
        [Required]
        public int MaChiTietPhieuTiem { get; set; }
        public int MaPhieuTiem { get; set; }
        public string MaBacSiTiem { get; set; } // Bác sĩ đang đăng nhập (lấy từ Session)

        [Required(ErrorMessage = "Vui lòng ghi nhận tình trạng sau tiêm.")]
        [StringLength(500)]
        public string TinhTrangSauTiem { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; }

        // 2. Thông tin hiển thị (ReadOnly)
        public ThongTinMuiTiemInfo MuiTiemInfo { get; set; }
        public KhachHang BenhNhanInfo { get; set; }
        public KhamSangLocInfo KhamSangLocInfo { get; set; }
        public List<string> TienSuBenhNhan { get; set; } // Danh sách TenTSYT
    }

    // (Class con hỗ trợ cho ViewModel chi tiết luồng 1)
    public class ThongTinMuiTiemInfo
    {
        public string TenVaccine { get; set; }
        public string LoaiTiem { get; set; } // Lẻ / Gói
        public string MaLo { get; set; }
        public DateTime HanSuDung { get; set; }
        public string TenNhaSanXuat { get; set; }
        public string TenBacSiTiem { get; set; } // Tên BS đã gán (nếu có)
        public string TenPhongTiem { get; set; } // Tên phòng tiêm được gán
    }


    // --- Luồng 2: Quản lý theo PHIẾU TIÊM (Luồng mới) ---

    // (Model cho danh sách chờ tiêm - nhóm theo PHIẾU)
    public class DanhSachChoTiem_PhieuViewModel
    {
        public int MaPhieuTiem { get; set; }
        public int? STT { get; set; }

        // Thông tin Bệnh nhân
        public string HoTenBenhNhan { get; set; }
        public string MaKH { get; set; }


        public int TongSoMui { get; set; }

        // 1. Số mũi chưa tiêm (NgayTiem là NULL)
        public int SoMuiChuaTiem { get; set; }

        // 2. Số mũi đã tiêm nhưng chưa cập nhật kết quả (NgayTiem có, TinhTrang NULL/Rỗng)
        // Đây là trạng thái "Ngồi chờ 30p"
        public int SoMuiChoTheoDoi { get; set; }

        // 3. Số mũi đã hoàn tất (NgayTiem có, TinhTrang có)
        public int SoMuiHoanThanh { get; set; }

        public string TrangThaiPhieuTiem { get; set; }
    }

    // (Model cho TRANG CHI TIẾT PHIẾU (Trang trung gian))
    public class ChiTietPhieuViewModel
    {
        // 1. Thông tin chung
        public int MaPhieuTiem { get; set; }
        public int? STT { get; set; }
        public string TenBacSiTiem_Login { get; set; } // Tên BS đang đăng nhập
        public string TrangThaiPhieuTiem { get; set; }

        // 2. Thông tin hiển thị (ReadOnly)
        public KhachHang BenhNhanInfo { get; set; }
        public KhamSangLocInfo KhamSangLocInfo { get; set; }
        public List<string> TienSuBenhNhan { get; set; }

        // 3. Danh sách các mũi tiêm (sẽ được lặp ra thành các form)
        public List<MuiTiemTrongPhieu> DanhSachMuiTiem { get; set; }

        // 4. (MỚI) Model để bind cho form POST
        // Chúng ta khởi tạo sẵn để form không bị lỗi
        public HoanThanhMuiTiemViewModel FormModel { get; set; } = new HoanThanhMuiTiemViewModel();
    }

    // (Class con đại diện cho 1 mũi tiêm trong ChiTietPhieuViewModel)
    public class MuiTiemTrongPhieu
    {
        public int MaChiTietPhieuTiem { get; set; }
        public string TenVaccine { get; set; }
        public string LoaiTiem { get; set; } // Lẻ / Gói
        public string MaLo { get; set; }
        public DateTime HanSuDung { get; set; }

        // Trạng thái mũi tiêm
        public bool DaTiem { get; set; } // true nếu TinhTrangSauTiem KHÔNG NULL
        public string TinhTrangSauTiem { get; set; }
        public string TenBacSiTiem { get; set; } // Tên BS đã tiêm (nếu có)
        public string GhiChu { get; set; }
    }

    // (Model POST khi bấm "Hoàn thành" 1 mũi tiêm trong luồng 2)
    public class HoanThanhMuiTiemViewModel
    {
        [Required]
        public int MaChiTietPhieuTiem { get; set; }

        [StringLength(500)]
        public string TinhTrangSauTiem { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; }

        // Dùng để redirect quay lại đúng phiếu
        [Required]
        public int MaPhieuTiem { get; set; }
    }
    public class PhieuTiemShortInfo
    {
        public int MaPhieu { get; set; }
        public int MaCoSo { get; set; }
        public DateTime NgayHen { get; set; }
    }
    #endregion



    // 
    // === 3. VIEWMODELS / DTOs (IN GIẤY CHỨNG NHẬN)
    // =======================================================================

    #region === NGHIỆP VỤ : IN GIẤY CHỨNG NHẬN (SAU TIÊM) ===
    public class ChungNhanPrintViewModel
    {
        // Thông tin Khách hàng
        public string HoTen { get; set; }
        public string NgaySinh { get; set; }
        public string CCCD { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }

        // Danh sách các mũi đã tiêm trong phiếu này
        public List<MuiTiemChungNhan> MuiTiemList { get; set; } = new List<MuiTiemChungNhan>();
    }

    public class MuiTiemChungNhan
    {
        public string TenVaccine { get; set; }
        public DateTime NgayTiem { get; set; }
        public string TenCoSoTiem { get; set; }
        public string TenBacSiTiem { get; set; }
    }

    public class DaHoanThanhViewModel
    {
        public int MaPhieuTiem { get; set; } // Mã Phiếu Tiêm
        public int MaPhieuDK { get; set; } // Mã Phiếu Đăng Ký (để quay về Chi Tiết)
        public int? STT { get; set; }
        public string HoTenBenhNhan { get; set; }
        public string SDT { get; set; }
        public string TenPhongKham { get; set; }
        public string TenPhongTiem { get; set; }
    }

    #endregion
}