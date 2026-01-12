using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Admin.Controllers;
using QLTiemChung_Web.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class NhanVienControllerTests
    {
        // =====================================================
        // 1) DANH SÁCH NHÂN VIÊN — KIỂM TRA LỌC + VIEWBAG
        // =====================================================
        [TestMethod]
        public void DanhSachNhanVien_LocDung_ThiViewBagLuuDungFilter()
        {
            var controller = new NhanVienController();

            int page = 2;
            string keyword = "test";
            int? maChucVu = 1;
            int? maCoSo = 3;

            var result = controller.DanhSachNhanVien(page, keyword, maChucVu, maCoSo) as ViewResult;

            Assert.IsNotNull(result);

            // Model thực tế là List<NhanVienManageViewModel>
            Assert.IsInstanceOfType(result.Model, typeof(List<NhanVienManageViewModel>));

            Assert.AreEqual(page, result.ViewBag.Page);
            Assert.AreEqual(keyword, result.ViewBag.CurrentKeyword);
            Assert.AreEqual(maChucVu, result.ViewBag.CurrentMaChucVu);
            Assert.AreEqual(maCoSo, result.ViewBag.CurrentMaCoSo);
        }


        // =====================================================
        // 2) LIVE SEARCH — MODEL TRẢ VỀ LÀ VM (KHÔNG PHẢI NhanVien)
        // =====================================================
        [TestMethod]
        public void LiveSearch_CoKeyword_TraVePartialViewDungTen()
        {
            var controller = new NhanVienController();

            var res = controller.LiveSearch("abc", null, null) as PartialViewResult;

            Assert.IsNotNull(res);
            Assert.AreEqual("_NhanVienTable", res.ViewName);

            // Model là List<NhanVienManageViewModel>
            Assert.IsInstanceOfType(res.Model, typeof(List<NhanVienManageViewModel>));
        }


        // =====================================================
        // 3) CREATE GET — KHỞI TẠO MÃ NV + TRẠNG THÁI MẶC ĐỊNH
        // =====================================================
        [TestMethod]
        public void Create_Get_TaoNVVoiTrangThaiMacDinhTrue()
        {
            var controller = new NhanVienController();

            var result = controller.Create() as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(NhanVien));

            var nv = (NhanVien)result.Model;

            Assert.IsFalse(string.IsNullOrWhiteSpace(nv.MaNV)); // được generate
            Assert.IsTrue(nv.TrangThai); // mặc định TRUE
        }


        // =====================================================
        // 4) CREATE POST — ModelState không hợp lệ thì trả View với đúng model
        // =====================================================
        [TestMethod]
        public void Create_Post_CoMaCoSo_ModelStateInvalid_TraVeViewVaDungModel()
        {
            var controller = new NhanVienController();

            var nv = new NhanVien
            {
                HoTen = "Test",
                SDT = "0900000000",
                MaCoSo = 1,
                TrangThai = true
            };

            var tk = new TaiKhoan { PasswordHash = "" };

            // Cố tình cho ModelState lỗi để không redirect, mà trả về View
            controller.ModelState.AddModelError("error", "force invalid");

            var result = controller.Create(nv, tk) as ViewResult;

            Assert.IsNotNull(result);                     // chắc chắn trả về ViewResult
            Assert.AreSame(nv, result.Model);            // View dùng lại đúng model đã post lên
                                                         // Không còn bắt buộc ViewBag.PhongList != null để tránh phụ thuộc DB
        }

        // =====================================================
        // 5) DETAILS — ID RỖNG TRẢ VỀ VIEW ERROR
        // =====================================================
        [TestMethod]
        public void Details_IdRong_TraVeViewError()
        {
            var controller = new NhanVienController();

            var result = controller.Details("") as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Error", result.ViewName);
            Assert.IsNotNull(result.ViewBag.ErrorMessage);
        }


        // =====================================================
        // 6) GETPHONGBYCOSO — TRẢ JSON RESULT
        // =====================================================
        [TestMethod]
        public void GetPhongByCoSo_TraJsonKhongNull()
        {
            var controller = new NhanVienController();

            var result = controller.GetPhongByCoSo(1) as JsonResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(JsonRequestBehavior.AllowGet, result.JsonRequestBehavior);
            Assert.IsNotNull(result.Data);
        }


        // =====================================================
        //  TEST FAIL 1 
        // =====================================================
        [TestMethod]
        public void DanhSachNhanVien_TongNhanVienPhaiBang1000_DeMoFail()
        {
            var controller = new NhanVienController();

            var result = controller.DanhSachNhanVien(1) as ViewResult;

            int total = result.ViewBag.TotalCount;

            Assert.AreEqual(1000, total,
                "DEMO FAIL — tổng nhân viên thật không phải 1000!");
        }


        // =====================================================
        //  TEST FAIL 2 
        // =====================================================
        [TestMethod]
        public void Create_Get_TrangThaiPhaiLaFalse_DeMoFail()
        {
            var controller = new NhanVienController();

            var result = controller.Create() as ViewResult;
            var nv = (NhanVien)result.Model;

            Assert.IsFalse(nv.TrangThai,
                "DEMO FAIL — Controller set mặc định TRUE, test cố tình đòi FALSE để fail.");
        }
    }
}
