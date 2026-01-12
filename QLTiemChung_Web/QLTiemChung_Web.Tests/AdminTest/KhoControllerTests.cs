using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Admin.Controllers;
using QLTiemChung_Web.Models;
using QLTiemChung_Web.Models.Kho;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class KhoControllerTests
    {
        // =========================
        // INDEX
        // =========================

        [TestMethod]
        public void Index_TraVeView_KemViewModelVaThongTinPhanTrang()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.Index(null, null, null, null, 1) as ViewResult;

            // Assert
            Assert.IsNotNull(result); // chắc chắn có ViewResult

            Assert.IsInstanceOfType(result.Model, typeof(LoSearchViewModel)); // model đúng kiểu VM

            var vm = (LoSearchViewModel)result.Model;
            Assert.IsNotNull(vm); // ViewModel không null

            Assert.AreEqual(1, result.ViewBag.Page); // Page = 1
            Assert.AreEqual(15, result.ViewBag.PageSize); // PageSize = 15
            Assert.IsTrue(result.ViewBag.TotalCount >= 0); // TotalCount >= 0
        }

        // =========================
        // LIVE SEARCH
        // =========================

        [TestMethod]
        public void LiveSearch_TuKhoaRong_TraVePartialViewDungTen()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.LiveSearch("") as PartialViewResult;

            // Assert
            Assert.IsNotNull(result); // phải có PartialViewResult
            Assert.AreEqual("_LoVaccineTable", result.ViewName); // đúng tên partial view
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable<LoVaccine>)); // model là danh sách LoVaccine
        }

        // =========================
        // DETAILS LÔ
        // =========================

        [TestMethod]
        public void DetailsLo_IdRong_TraVeContentThongBaoLoi()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.DetailsLo("") as ContentResult;

            // Assert
            Assert.IsNotNull(result); // phải trả về ContentResult
            Assert.IsTrue(result.Content.ToLower().Contains("không tìm thấy")); // nội dung báo lỗi
        }

        [TestMethod]
        public void DetailsLo_IdKhongTonTai_TraVeContentThongBaoKhongTimThayLo()
        {
            // Arrange
            var controller = new KhoController();
            string fakeId = "LO_KHONG_TON_TAI_XXX";

            // Act
            var result = controller.DetailsLo(fakeId) as ContentResult;

            // Assert
            Assert.IsNotNull(result); // nếu không tìm thấy lô → ContentResult
            Assert.IsTrue(result.Content.Contains("Không tìm thấy lô")); // thông báo đúng
        }

        // =========================
        // CREATE LÔ (GET)
        // =========================

        [TestMethod]
        public void CreateLo_Get_KhongTruyenMaNSX_TraVeView_KemModelMacDinh()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.CreateLo(null) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(LoVaccine));

            var model = (LoVaccine)result.Model;
            Assert.IsFalse(string.IsNullOrWhiteSpace(model.MaLo)); // MaLo được sinh tự động
            Assert.AreEqual("Thành công", model.TinhTrang); // TinhTrang mặc định
            Assert.IsTrue(model.HanSuDung > DateTime.Today); // HSD > hôm nay
        }

        // =========================
        // CREATE LÔ (POST) - ModelState INVALID
        // =========================

        [TestMethod]
        public void CreateLo_Post_ModelStateKhongHopLe_TraVeView_GiuNguyenModel()
        {
            // Arrange
            var controller = new KhoController();
            var model = new LoVaccine
            {
                MaLo = "LO_TEST",
                MaVaccine = null,
                SoLuongNhap = 0
            };

            controller.ModelState.AddModelError("MaVaccine", "Mã vaccine là bắt buộc");

            // Act
            var result = controller.CreateLo(model, null) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model); // dùng lại model
            Assert.IsFalse(controller.ModelState.IsValid); // ModelState lỗi
        }

        // =========================
        // EDIT LÔ (GET)
        // =========================

        [TestMethod]
        public void EditLo_Get_IdRong_TraVeHttpNotFound()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.EditLo("") as HttpNotFoundResult;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void EditLo_Get_IdKhongTonTai_TraVeHttpNotFound()
        {
            // Arrange
            var controller = new KhoController();
            string fakeId = "LO_KHONG_TON_TAI_YYY";

            // Act
            var result = controller.EditLo(fakeId) as HttpNotFoundResult;

            // Assert
            Assert.IsNotNull(result);
        }

        // =========================
        // EDIT LÔ (POST) - MaLo NULL
        // =========================

        [TestMethod]
        public void EditLo_Post_MaLoNull_TraVeView_VaBaoLoi()
        {
            // Arrange
            var controller = new KhoController();
            var model = new LoVaccine
            {
                MaLo = null,
                MaVaccine = "VAC001",
                SoLuongNhap = 100
            };

            // Act
            var result = controller.EditLo(model) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.IsFalse(controller.ModelState.IsValid); // đã add lỗi vào ModelState
        }

        // =========================
        // DELETE LÔ
        // =========================

        [TestMethod]
        public void DeleteLo_IdRong_TraVeRedirectIndex_KemThongBaoLoi()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.DeleteLo("") as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]); // redirect Index
            Assert.IsNotNull(controller.TempData["msg"]); // có message lỗi
        }

        // =========================
        // DANH SÁCH PHIẾU NHẬP
        // =========================

        [TestMethod]
        public void DanhSachPhieuNhap_Trang1_TraVeView_KemThongTinPhanTrang()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.DanhSachPhieuNhap(1) as ViewResult;

            // Assert
            Assert.IsNotNull(result); // có ViewResult

            // Model là một danh sách gì đó (ở code thật là List<PhieuNhapListItem>)
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable));

            Assert.AreEqual(1, result.ViewBag.CurrentPage);
            Assert.IsTrue(result.ViewBag.TotalPages >= 0);
        }

        // =========================
        // TÌM PHIẾU NHẬP
        // =========================

        [TestMethod]
        public void TimPhieuNhap_TuKhoaRong_TraVePartialViewDungTen()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.TimPhieuNhap("") as PartialViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("_PhieuNhapTableBody", result.ViewName);

            // Không ép kiểu cụ thể, chỉ cần là IEnumerable (List<PhieuNhapListItem> cũng thỏa)
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable));
        }

        // =========================
        // CHI TIẾT PHIẾU NHẬP (ID không tồn tại)
        // =========================

        [TestMethod]
        public void DetailsPhieuNhap_IdKhongTonTai_TraVeHttpNotFound()
        {
            // Arrange
            var controller = new KhoController();
            int fakeId = -1;

            // Act
            var result = controller.DetailsPhieuNhap(fakeId);

            // Assert
            Assert.IsInstanceOfType(result, typeof(HttpNotFoundResult));
        }

        // =========================
        // DANH SÁCH PHIẾU XUẤT
        // =========================

        [TestMethod]
        public void DanhSachPhieuXuat_Trang1_TraVeView_KemThongTinPhanTrang()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.DanhSachPhieuXuat(1) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable)); // List<PhieuXuatListItem> vẫn pass

            Assert.AreEqual(1, result.ViewBag.CurrentPage);
            Assert.IsTrue(result.ViewBag.TotalPages >= 0);
        }

        // =========================
        // TÌM PHIẾU XUẤT
        // =========================

        [TestMethod]
        public void TimPhieuXuat_TuKhoaRong_TraVePartialViewDungTen()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.TimPhieuXuat("") as PartialViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("_PhieuXuatTableBody", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable)); // không ép kiểu generic cụ thể
        }

        // =========================
        // CHI TIẾT PHIẾU XUẤT (ID không tồn tại)
        // =========================

        [TestMethod]
        public void DetailsPhieuXuat_IdKhongTonTai_TraVeHttpNotFound()
        {
            // Arrange
            var controller = new KhoController();
            int fakeId = -1;

            // Act
            var result = controller.DetailsPhieuXuat(fakeId);

            // Assert
            Assert.IsInstanceOfType(result, typeof(HttpNotFoundResult));
        }

        // =========================
        // UPDATE TRẠNG THÁI PHIẾU XUẤT
        // =========================

        [TestMethod]
        public void UpdateTrangThaiPhieuXuat_ThanhCong_RedirectVeDanhSachPhieuXuat()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.UpdateTrangThaiPhieuXuat(1, 1) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("DanhSachPhieuXuat", result.RouteValues["action"]);
        }

        [TestMethod]
        public void DuyetPhieuXuat_ThanhCong_RedirectVeDetailsPhieuXuat()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.DuyetPhieuXuat(1) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("DetailsPhieuXuat", result.RouteValues["action"]);
        }

        [TestMethod]
        public void TuChoiPhieuXuat_ThanhCong_RedirectVeDetailsPhieuXuat()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.TuChoiPhieuXuat(1, "Loi test") as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("DetailsPhieuXuat", result.RouteValues["action"]);
        }
        // =========================
        // TEST FAIL DEMO 1 
        // =========================
        [TestMethod]
        public void Index_TongSoTrangPhaiBang999_DeMoFail()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.Index(null, null, null, null, 1) as ViewResult;

            Assert.IsNotNull(result);

            // ❌ Cố tình sai: yêu cầu TotalCount/TotalPages phải bằng 999
            int totalPages = (int)Math.Ceiling((double)result.ViewBag.TotalCount / (double)result.ViewBag.PageSize);

            Assert.AreEqual(999, totalPages,
                "Demo FAIL: Tổng số trang chắc chắn không phải 999, test này tạo FAIL cố ý.");
        }
        // =========================
        // TEST FAIL DEMO 2 
        // =========================
        [TestMethod]
        public void DetailsLo_PhaiTraVeViewResult_DeMoFail()
        {
            // Arrange
            var controller = new KhoController();

            // Act
            var result = controller.DetailsLo(""); // id rỗng

            //  Cố tình sai: yêu cầu phải trả về ViewResult
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "Demo FAIL: DetailsLo(id rỗng) thực tế trả về ContentResult, không phải ViewResult.");
        }
    }
}
