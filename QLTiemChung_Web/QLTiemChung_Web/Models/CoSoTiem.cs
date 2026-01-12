using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTiemChung_Web.Models
{
    public class CoSoTiem
    {
        public int MaCoSo { get; set; }

        [Required(ErrorMessage = "Tên cơ sở không được bỏ trống")]
        public string TenCoSo { get; set; }

        [Required(ErrorMessage = "Địa chỉ không được bỏ trống")]
        public string DiaChi { get; set; }

        [Required(ErrorMessage = "SĐT không được bỏ trống")]
        [RegularExpression(@"^\d{9,15}$", ErrorMessage = "SĐT chỉ chứa 9-15 chữ số")]
        public string SDT { get; set; }

        [Required(ErrorMessage = "Email không được bỏ trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        public bool TrangThai { get; set; }

        public decimal? ViDo { get; set; }
        public decimal? KinhDo { get; set; }
        public string TinhThanhPho { get; set; }
    }

    public class TonKhoCoSo
    {
        public int MaCoSo { get; set; }
        public string MaLo { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm")]
        public int SoLuongHienTai { get; set; }

        public DateTime NgayCapNhat { get; set; }
    }

    public class CoSoTiemDetailsViewModel
    {
        public CoSoTiem CoSo { get; set; }
        public List<TonKhoCoSo> TonKhoList { get; set; }
        public List<NhanVienViewModel> NhanVienList { get; set; }
    }

    public class CoSoTiemManageViewModel
    {
        public CoSoTiem CoSo { get; set; }

        public List<string> SelectedNhanVienIds { get; set; }
        public List<NhanVienViewModel> AssignedNhanVienList { get; set; }
        public List<NhanVienViewModel> AvailableNhanVienList { get; set; }

        public CoSoTiemManageViewModel()
        {
            CoSo = new CoSoTiem { TrangThai = true };
            SelectedNhanVienIds = new List<string>();
            AvailableNhanVienList = new List<NhanVienViewModel>();
        }
    }

}