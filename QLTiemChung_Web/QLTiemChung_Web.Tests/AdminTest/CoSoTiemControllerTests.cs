using System.Web.Routing;
using System.Web;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Admin.Controllers;
using QLTiemChung_Web.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class CoSoTiemControllerTests
    {
        // =========================
        // DANH SÁCH CƠ SỞ TIÊM
        // =========================
        [TestMethod]
        public void DanhSachCoSoTiem_Trang1_TraVeView_KemDanhSachVaViewBag()
        {
            // Arrange: Tạo instance controller
            var controller = new CoSoTiemController();

            // Act: Gọi action DanhSachCoSoTiem với page = 1
            var result = controller.DanhSachCoSoTiem(1) as ViewResult;

            // Assert
            Assert.IsNotNull(result); // kiểm tra chắc chắn trả về ViewResult, không phải null

            Assert.IsInstanceOfType(result.Model, typeof(List<CoSoTiem>)); // kiểm tra model là List<CoSoTiem>
            var model = (List<CoSoTiem>)result.Model;

            Assert.IsNotNull(model); // đảm bảo model không null (có thể rỗng nhưng không null)

            Assert.AreEqual(1, result.ViewBag.Page); // kiểm tra ViewBag.Page đúng bằng tham số truyền vào
            Assert.AreEqual(10, result.ViewBag.PageSize); // kiểm tra kích thước trang đúng 10

            // TotalCount phải >= số lượng item đang hiển thị
            Assert.IsTrue(result.ViewBag.TotalCount >= model.Count); // kiểm tra TotalCount hợp lý
        }

        // =========================
        // SEARCH
        // =========================

        [TestMethod]
        public void Search_TuKhoaRong_TraVePartialView_TrangDauTien()
        {
            // Arrange
            var controller = new CoSoTiemController();

            // Act
            var result = controller.Search("") as PartialViewResult;

            // Assert
            Assert.IsNotNull(result); // kiểm tra có PartialViewResult
            Assert.AreEqual("_CoSoTiemTable", result.ViewName); // kiểm tra tên partial view đúng

            Assert.IsInstanceOfType(result.Model, typeof(List<CoSoTiem>)); // kiểm tra model là List<CoSoTiem>
            var model = (List<CoSoTiem>)result.Model;

            Assert.IsNotNull(model); // danh sách không null
            Assert.IsTrue(model.Count <= 10); // vì q rỗng → lấy trang 1 với tối đa 10 bản ghi
        }

        [TestMethod]
        public void Search_CoTuKhoa_TraVePartialView_KemDanhSachKetQua()
        {
            // Arrange
            var controller = new CoSoTiemController();
            string keyword = "abc";

            // Act
            var result = controller.Search(keyword) as PartialViewResult;

            // Assert
            Assert.IsNotNull(result); // kiểm tra không null
            Assert.AreEqual("_CoSoTiemTable", result.ViewName); // kiểm tra tên partial view

            Assert.IsInstanceOfType(result.Model, typeof(List<CoSoTiem>)); // model phải là List<CoSoTiem>
            var model = (List<CoSoTiem>)result.Model;

            Assert.IsNotNull(model); // đảm bảo model không null
        }

        // =========================
        // CREATE (GET)
        // =========================
        [TestMethod]
        public void Create_Get_TraVeView_KemViewModelDayDu()
        {
            // Arrange
            var controller = new CoSoTiemController();

            // Act
            var result = controller.Create() as ViewResult;

            // Assert
            Assert.IsNotNull(result); // kiểm tra trả về ViewResult

            Assert.IsInstanceOfType(result.Model, typeof(CoSoTiemManageViewModel));
            var vm = (CoSoTiemManageViewModel)result.Model;

            Assert.IsNotNull(vm.AvailableNhanVienList); // kiểm tra đã load danh sách nhân viên có sẵn
        }

        // =========================
        // CREATE (POST) - ModelState INVALID
        // =========================
        [TestMethod]
        public void Create_Post_ModelStateKhongHopLe_TraVeView_VaTaiLaiDanhSachNhanVien()
        {
            // Arrange
            var controller = new CoSoTiemController();

            var vm = new CoSoTiemManageViewModel
            {
                CoSo = new CoSoTiem()
            };

            controller.ModelState.AddModelError("CoSo.TenCoSo", "Tên cơ sở bắt buộc");

            // Act
            var result = controller.Create(vm) as ViewResult;

            // Assert
            Assert.IsNotNull(result); // trả về ViewResult
            Assert.AreSame(vm, result.Model); // dùng lại viewModel cũ

            Assert.IsFalse(controller.ModelState.IsValid); // xác nhận invalid

            var modelFromView = (CoSoTiemManageViewModel)result.Model;
            Assert.IsNotNull(modelFromView.AvailableNhanVienList); // kiểm tra load lại nhân viên
        }

        // =========================
        // EDIT (GET) - ID không tồn tại
        // =========================
        [TestMethod]
        public void Edit_Get_IdKhongTonTai_TraVeNotFound()
        {
            // Arrange
            var controller = new CoSoTiemController();

            // Act
            var result = controller.Edit(-1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(HttpNotFoundResult));
        }

        // =========================
        // EDIT (POST) - ModelState INVALID
        // =========================
        [TestMethod]
        public void Edit_Post_ModelStateKhongHopLe_TraVeView_VaTaiLaiDanhSachNhanVien()
        {
            // Arrange
            var controller = new CoSoTiemController();

            var vm = new CoSoTiemManageViewModel
            {
                CoSo = new CoSoTiem { MaCoSo = 0 }
            };

            controller.ModelState.AddModelError("CoSo.TenCoSo", "Tên cơ sở bắt buộc");

            // Act
            var result = controller.Edit(vm) as ViewResult;

            // Assert
            Assert.IsNotNull(result); // phải trả ViewResult
            Assert.AreSame(vm, result.Model); // view dùng lại model cũ
            Assert.IsFalse(controller.ModelState.IsValid); // ModelState invalid

            var model = (CoSoTiemManageViewModel)result.Model;
            Assert.IsNotNull(model.AssignedNhanVienList); // tải lại danh sách nhân viên đã gán
            Assert.IsNotNull(model.AvailableNhanVienList); // tải lại danh sách nhân viên có sẵn
        }

        // =========================
        // DETAILS
        // =========================
        [TestMethod]
        public void Details_IdKhongTonTai_TraVeNotFound()
        {
            // Arrange
            var controller = new CoSoTiemController();

            // Act
            var result = controller.Details(-1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(HttpNotFoundResult));
        }

        // =========================
        // CHI TIẾT LÔ VACCINE
        // =========================
        [TestMethod]
        public void ChiTietLoVaccine_MaLoRong_TraVeNotFound()
        {
            // Arrange
            var controller = new CoSoTiemController();

            // Act
            var result = controller.ChiTietLoVaccine("") as HttpNotFoundResult;

            // Assert
            Assert.IsNotNull(result);
        }

        // =========================
        // UPDATE TỒN KHO (ModelState INVALID)
        // =========================
        [TestMethod]
        public void UpdateTonKho_ModelStateKhongHopLe_ChuyenDenDetails_VaThongBaoLoi()
        {
            // Arrange
            var controller = new CoSoTiemController();

            var tk = new TonKhoCoSo
            {
                MaCoSo = 999
            };

            controller.ModelState.AddModelError("SoLuong", "Số lượng không hợp lệ");

            // Act
            var result = controller.UpdateTonKho(tk) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Details", result.RouteValues["action"]);
            Assert.AreEqual(999, result.RouteValues["id"]);
            Assert.AreEqual("Số lượng tồn kho không hợp lệ!", controller.TempData["Error"]);
        }

        // =========================
        // DELETE
        // =========================
        [TestMethod]
        public void Delete_LuonChuyenVeTrangDanhSachCoSoTiem()
        {
            // Arrange
            var controller = new CoSoTiemController();

            // Act
            var result = controller.Delete(9999) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("DanhSachCoSoTiem", result.RouteValues["action"]);
        }
        // =========================
        // TEST FAIL DEMO 1: Có 10 trang nhưng cố tình trả về 5
        // =========================
        [TestMethod]
        public void DanhSachCoSoTiem_Trang1_PageSizeBang5_DeMoFail()
        {
            // Arrange: tạo controller
            var controller = new CoSoTiemController();

            // Act: gọi action
            var result = controller.DanhSachCoSoTiem(1) as ViewResult;

            // Assert
            Assert.IsNotNull(result); // chắc chắn trả về ViewResult

            // ❌ Cố tình mong đợi PageSize = 5 trong khi code đang set = 10
            Assert.AreEqual(5, result.ViewBag.PageSize);
            // Test này sẽ FAIL, vì ViewBag.PageSize thực tế = 10
        }
        // =========================
        // TEST FAIL DEMO 2 : Tìm kiếm rỗng nhưng muốn kết quả > 10
        // =========================
        [TestMethod]
        public void Search_TuKhoaRong_KetQuaLonHon10_DeMoFail()
        {
            // Arrange
            var controller = new CoSoTiemController();

            // Act: gọi Search với chuỗi rỗng
            var result = controller.Search("") as PartialViewResult;

            // Assert
            Assert.IsNotNull(result); // đảm bảo có PartialViewResult

            var model = result.Model as List<CoSoTiem>;
            Assert.IsNotNull(model); // danh sách không null

            // ❌ Cố tình mong đợi số lượng > 10
            // Trong khi action Search với q rỗng đang Take(10) → tối đa 10
            Assert.IsTrue(model.Count > 10,
                "Test fail demo: Search rỗng đang giới hạn 10 phần tử nên điều kiện này sẽ sai.");
        }
    }
}
