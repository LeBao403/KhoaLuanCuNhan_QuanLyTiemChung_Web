using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.Models
{
    public class Vaccine
    {
        public string MaVaccine { get; set; }
        public string TenVacXin { get; set; }
        public NhaSanXuat NhaSanXuat { get; set; }
        public int? SoMuiKhuyenNghi { get; set; }
        public string MoTa { get; set; }
        public decimal Gia { get; set; }
        public LoaiVaccine LoaiVaccine { get; set; }

        public List<PhacDoTiem> PhacDo { get; set; }

        public Vaccine()
        {
            PhacDo = new List<PhacDoTiem>();
        }
    }

    public class NhaSanXuat
    {
        public int MaNSX { get; set; }
        public string TenNSX { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string QuocGia { get; set; }
    }

    public class LoaiVaccine
    {
        public int MaLoaiVaccine { get; set; }
        public string TenLoaiVaccine { get; set; }
    }

    public class GoiVaccine
    {
        public int MaGoi { get; set; }
        public string TenGoi { get; set; }
        public string MoTa { get; set; }
        public decimal Gia { get; set; }

        // === THAY ĐỔI Ở ĐÂY ===
        // Kiểu dữ liệu đã được đổi thành ChiTietGoiVaccineItem
        public List<ChiTietGoiVaccineItem> VaccineList { get; set; }
        public List<PhacDoGoiItem> PhacDoGoi { get; set; } = new List<PhacDoGoiItem>();
        // === THÊM HÀM KHỞI TẠO ===
        public GoiVaccine()
        {
            VaccineList = new List<ChiTietGoiVaccineItem>();
        }
    }

    public class ChiTietGoiVaccineItem
    {
        public Vaccine VaccineInfo { get; set; }
        public int SoLuong { get; set; }


        public string MaLoTemp { get; set; }
    }

    public class PhacDoTiem
    {
        public int MaPhacDo { get; set; }
        public string MaVaccine { get; set; }
        public int MuiThu { get; set; }
        public int KhoangCachNgay { get; set; }
        public string GhiChu { get; set; }
    }

    public class TopSellingVaccineViewModel
    {
        public string MaVaccine { get; set; }
        public string TenVacXin { get; set; }
        public string MoTa { get; set; }
        public int? SoMuiKhuyenNghi { get; set; }
        public decimal Price { get; set; } 
    }

    public class GoiVaccineTrangChuViewModel
    {
        public int MaGoi { get; set; }
        public string TenGoi { get; set; }
        public decimal Gia { get; set; }

        public List<string> TenLoaiVaccineList { get; set; }

        public GoiVaccineTrangChuViewModel()
        {
            // Khởi tạo danh sách ngay khi đối tượng được tạo
            TenLoaiVaccineList = new List<string>();
        }
    }

    public class GoiVaccineManageModel
    {
        // Thông tin cơ bản của gói
        public int MaGoi { get; set; }
        public string TenGoi { get; set; }
        public string MoTa { get; set; }
        public decimal Gia { get; set; }

        public List<string> SelectedVaccineIds { get; set; }
        public List<PhacDoGoiItem> PhacDoGoi { get; set; } = new List<PhacDoGoiItem>();
        public GoiVaccineManageModel()
        {
            SelectedVaccineIds = new List<string>();
        }
    }

    // Dùng cho kết quả tìm kiếm vaccine (cho nhẹ)
    public class VaccineSearchViewModel
    {
        public string MaVaccine { get; set; }
        public string TenVacXin { get; set; }
        public string TenNSX { get; set; }
    }

    public class VaccineManageModel
    {
        public string MaVaccine { get; set; }
        public string TenVacXin { get; set; }
        public int? MaNSX { get; set; } // Nullable int for dropdown
        public string MoTa { get; set; }
        public int? MaLoaiVaccine { get; set; } // Nullable int for dropdown
        public decimal Gia { get; set; }
        // List to hold dynamic schedule doses from the form
        public List<PhacDoTiem> PhacDo { get; set; }

        // SoMuiKhuyenNghi will be calculated in the DB layer based on PhacDo.Count

        public VaccineManageModel()
        {
            PhacDo = new List<PhacDoTiem>();
        }
    }

    // === Model cho trang Danh sách Vắc xin Khách hàng ===
    // Dùng cho form lọc theo Giá
    public class VaccineFilterModel
    {
        public string Keyword { get; set; }
        public int? MaLoai { get; set; }
        public int? MaNSX { get; set; }
        public decimal? GiaTu { get; set; } // Lọc giá từ
        public decimal? GiaDen { get; set; } // Lọc giá đến
    }

    public class GoiVaccineFilterModel
    {
        public string Keyword { get; set; }
        public decimal? GiaTu { get; set; }
        public decimal? GiaDen { get; set; }
    }

    public class VaccineAvailableModel
    {
        public string MaVaccine { get; set; }
        public string TenVacXin { get; set; }
        public string MaLoGoiY { get; set; } // Mã lô cụ thể để Insert
        public decimal Gia { get; set; }
        public DateTime HanSuDung { get; set; }
        public int TonKho { get; set; }
    }
    public class PhacDoGoiItem
    {
        public int MaPhacDoGoi { get; set; }
        public int MaGoi { get; set; }
        public string MaVaccine { get; set; }
        public int ThuTuMui { get; set; }
        public int KhoangCachNgay { get; set; }
        public string GhiChu { get; set; }

        // (Tuỳ chọn) thông tin hiển thị
        public string TenVaccine { get; set; }
    }
}