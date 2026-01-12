using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Admin.Controllers;
using QLTiemChung_Web.Models;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;
using System.Linq;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class KhachHangControllerTests
    {       
        // =========================
        // DETAILS
        // =========================

        [TestMethod]
        public void Details_IdRong_TraVeHttpBadRequest()
        {
            // Arrange
            var controller = new KhachHangController();

            // Act: id rỗng
            var result = controller.Details("") as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(result);
            // phải trả về HttpStatusCodeResult

            Assert.AreEqual((int)HttpStatusCode.BadRequest, result.StatusCode);
            // mã lỗi phải là 400 BadRequest
        }

        [TestMethod]
        public void Details_IdKhongTonTai_TraVeHttpNotFound()
        {
            // Arrange
            var controller = new KhachHangController();
            string fakeId = "KH_KHONG_TON_TAI_XXX"; // id chắc chắn không tồn tại

            // Act
            var result = controller.Details(fakeId);

            // Assert
            Assert.IsInstanceOfType(result, typeof(HttpNotFoundResult));
            // nếu không có khách hàng -> HttpNotFound
        }

        // =========================
        // CREATE (GET)
        // =========================

        [TestMethod]
        public void Create_Get_TraVeView_KemModelTaoMoi()
        {
            // Arrange
            var controller = new KhachHangController();

            // Act
            var result = controller.Create() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            // phải trả về ViewResult

            Assert.IsInstanceOfType(result.Model, typeof(KhachHangCreateViewModel));
            // model là KhachHangCreateViewModel

            var vm = (KhachHangCreateViewModel)result.Model;

            Assert.IsNotNull(vm.KhachHang);
            // đối tượng KhachHang trong ViewModel phải được khởi tạo

            Assert.IsNotNull(vm.NguoiGiamHo);
            // đối tượng NguoiGiamHo trong ViewModel phải được khởi tạo
        }

        // =========================
        // CREATE (POST) - Trường hợp muốn tạo tài khoản nhưng thiếu SĐT
        // =========================

        [TestMethod]
        public void Create_Post_MuonTaoTaiKhoan_NhungThieuSDT_ModelStateKhongHopLe()
        {
            // Arrange
            var controller = new KhachHangController();
            var vm = new KhachHangCreateViewModel
            {
                KhachHang = new KhachHang
                {
                    SDT = "" // cố tình để trống SĐT
                },
                NguoiGiamHo = new NguoiGiamHo(),
                TaiKhoan = new TaiKhoan
                {
                    PasswordHash = "matkhau123" // người dùng nhập mật khẩu => muốn tạo tài khoản
                }
            };

            // Act
            var result = controller.Create(vm) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            // phải trả về ViewResult (vì ModelState không hợp lệ)

            Assert.IsFalse(controller.ModelState.IsValid);
            // ModelState phải invalid

            Assert.IsTrue(controller.ModelState.ContainsKey("KhachHang.SDT"));
            // phải có lỗi gắn vào trường KhachHang.SDT

            Assert.AreSame(vm, result.Model);
            // Model trả về vẫn là ViewModel ban đầu
        }

        // =========================
        // DELETE
        // =========================

        [TestMethod]
        public void Delete_IdRong_TraVeViewError_KemThongBaoLoi()
        {
            // Arrange
            var controller = new KhachHangController();

            // Act
            var result = controller.Delete("") as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            // phải trả về ViewResult

            Assert.AreEqual("Error", result.ViewName);
            // view phải là "Error"

            Assert.IsNotNull(result.ViewBag.ErrorMessage);
            // trong ViewBag phải có thông báo lỗi
        }

        // =========================
        // EDIT_KH (GET)
        // =========================

        [TestMethod]
        public void EditKH_Get_IdRong_TraVeHttpBadRequest()
        {
            // Arrange
            var controller = new KhachHangController();

            // Act
            var result = controller.Edit_KH("") as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(result);
            // phải trả về HttpStatusCodeResult

            Assert.AreEqual((int)HttpStatusCode.BadRequest, result.StatusCode);
            // mã lỗi = 400
        }

        [TestMethod]
        public void EditKH_Get_IdKhongTonTai_TraVeHttpNotFound()
        {
            // Arrange
            var controller = new KhachHangController();
            string fakeId = "KH_KHONG_TON_TONTAI_YYY";

            // Act
            var result = controller.Edit_KH(fakeId);

            // Assert
            Assert.IsInstanceOfType(result, typeof(HttpNotFoundResult));
            // nếu không có khách hàng -> HttpNotFound
        }

        // =========================
        // EDIT_KH (POST) - TH có tài khoản nhưng thiếu SĐT
        // =========================

        [TestMethod]
        public void EditKH_Post_CoTaiKhoanNhungThieuSDT_ModelStateKhongHopLe()
        {
            // Arrange
            var controller = new KhachHangController();

            var vm = new KhachHangCreateViewModel
            {
                KhachHang = new KhachHang
                {
                    MaKH = "KH_TEST",
                    SDT = "" // cố tình bỏ trống SĐT
                },
                NguoiGiamHo = new NguoiGiamHo(),
                TaiKhoan = new TaiKhoan
                {
                    MaTK = 1,       // > 0 => coi như đang có tài khoản
                    PasswordHash = "" // không đổi mật khẩu
                }
            };

            // Act
            var result = controller.Edit_KH(vm) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            // khi ModelState lỗi -> trả về View

            Assert.IsFalse(controller.ModelState.IsValid);
            // ModelState phải invalid

            Assert.IsTrue(controller.ModelState.ContainsKey("KhachHang.SDT"));
            // có lỗi gắn vào KhachHang.SDT

            Assert.AreSame(vm, result.Model);
            // ViewModel trả về chính là vm truyền vào
        }
        // =========================
        // TEST FAIL DEMO 1
        // =========================
        [TestMethod]
        public void Index_PhaiTraVePartialView_DeMoFail()
        {
            // Arrange
            var controller = new KhachHangController();

            // Act
            var result = controller.Index(1);

            // ❌ Cố tình sai: Mong Index trả về PartialViewResult
            Assert.IsInstanceOfType(result, typeof(PartialViewResult),
                "Demo FAIL: Action Index thực tế trả về ViewResult, không phải PartialViewResult.");
        }
        // =========================
        // TEST FAIL DEMO 2
        // =========================
        [TestMethod]
        public void Search_TraVeNull_DeMoTestFail()
        {
            // Arrange
            var controller = new KhachHangController();

            // Act
            var result = controller.Search("") as PartialViewResult;

            // Assert
            Assert.IsNotNull(result);

            // ❌ Cố tình sai: Mong model = null, trong khi Search luôn trả List<KhachHang> → FAIL
            Assert.IsNull(result.Model,
                "Demo FAIL: Search luôn trả về danh sách, không bao giờ null.");
        }

    }
}
