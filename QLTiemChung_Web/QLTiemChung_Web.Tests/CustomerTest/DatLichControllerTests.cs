using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Controllers;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class DatLichControllerTests
    {
        // =======================================
        // HELPER: Fake HttpContext + Session
        // =======================================

        private DatLichController CreateController(Dictionary<string, object> sessionValues = null)
        {
            var controller = new DatLichController();

            var httpContext = new FakeHttpContext();
            if (sessionValues != null)
            {
                foreach (var kv in sessionValues)
                {
                    httpContext.Session[kv.Key] = kv.Value;
                }
            }

            controller.ControllerContext = new ControllerContext(
                httpContext,
                new RouteData(),
                controller
            );

            return controller;
        }

        private class FakeHttpContext : HttpContextBase
        {
            private readonly HttpSessionStateBase _session = new FakeSession();
            public override HttpSessionStateBase Session => _session;
        }

        private class FakeSession : HttpSessionStateBase
        {
            private readonly Dictionary<string, object> _data = new Dictionary<string, object>();

            public override object this[string name]
            {
                get => _data.ContainsKey(name) ? _data[name] : null;
                set => _data[name] = value;
            }
        }

        // =====================================================
        // 1) CREATE (GET) – Trả về View + Model đúng + Title
        // =====================================================
        [TestMethod]
        public void Create_Get_TraViewDungModelVaTitle()
        {
            var controller = CreateController();

            var result = controller.Create(null, null) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(PhieuDangKyCreateModel));
            Assert.AreEqual("Đặt Lịch Tiêm Chủng", result.ViewBag.Title);
        }

        // =====================================================
        // 2) CREATE (POST) – Không có DanhSachNguoiTiem => ModelError + trả View
        // =====================================================
        [TestMethod]
        public void Create_Post_KhongNguoiTiem_ThemModelErrorVaTraView()
        {
            var controller = CreateController(new Dictionary<string, object>
            {
                { "MaKH", "KH001" }  // giả lập khách hàng đăng nhập
            });

            var model = new PhieuDangKyCreateModel
            {
                // DanhSachNguoiTiem = null => sẽ bị báo lỗi
            };

            var result = controller.Create(model) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.IsFalse(controller.ModelState.IsValid);

            // Kiểm tra có ít nhất 1 lỗi chung (key = "")
            bool hasGeneralError = controller.ModelState.ContainsKey("") &&
                                   controller.ModelState[""].Errors.Count > 0;
            Assert.IsTrue(hasGeneralError);
        }

        // =====================================================
        // 3) ThanhToanTaiQuay – Lưu TempData + Redirect ThankYou
        // =====================================================
        [TestMethod]
        public void ThanhToanTaiQuay_LuuTempDataVaRedirectThankYou()
        {
            var controller = CreateController();

            int maPhieu = 123;
            var result = controller.ThanhToanTaiQuay(maPhieu) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("ThankYou", result.RouteValues["action"]);
            Assert.AreEqual("DatLich", result.RouteValues["controller"]);
            Assert.AreEqual(maPhieu, result.RouteValues["id"]);

            Assert.IsNotNull(controller.TempData["SuccessMessage"]);
        }

        // =====================================================
        // 4) LoadPaymentQR – Trả PartialView + gán đúng ViewBag
        // =====================================================
        [TestMethod]
        public void LoadPaymentQR_TraPartialViewVaGanViewBag()
        {
            var controller = CreateController();

            int maPhieu = 456;
            decimal tongTien = 500000;

            var result = controller.LoadPaymentQR(maPhieu, tongTien) as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_ThanhToan_QR", result.ViewName);

            Assert.AreEqual(maPhieu, result.ViewBag.MaPhieuDK);
            Assert.AreEqual(tongTien, result.ViewBag.TongTien);

            string maThanhToan = result.ViewBag.MaThanhToan as string;
            Assert.IsTrue(maThanhToan.StartsWith("VNVC"));

            string url = result.ViewBag.VietQR_URL as string;
            Assert.IsTrue(url.Contains("970436")); // BIN Vietcombank
            Assert.IsTrue(url.Contains(tongTien.ToString()));
        }

        // =====================================================
        // 5) LoadPaymentCard – Trả PartialView + ViewBag giá trị
        // =====================================================
        [TestMethod]
        public void LoadPaymentCard_TraPartialViewVaGanGiaTri()
        {
            var controller = CreateController();

            int maPhieu = 789;
            decimal tongTien = 123000;

            var result = controller.LoadPaymentCard(maPhieu, tongTien) as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_ThanhToan_The", result.ViewName);
            Assert.AreEqual(maPhieu, result.ViewBag.MaPhieuDK);
            Assert.AreEqual(tongTien, result.ViewBag.TongTien);
        }

        // =====================================================
        // 6) SearchVaccineAndGoi – maCoSo <= 0 => trả JSON rỗng
        // =====================================================
        [TestMethod]
        public void SearchVaccineAndGoi_MaCoSoKhongHopLe_TraJsonRong()
        {
            var controller = CreateController();

            var result = controller.SearchVaccineAndGoi("abc", 0) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var prop = result.Data.GetType().GetProperty("results");
            Assert.IsNotNull(prop);

            var value = prop.GetValue(result.Data, null) as IEnumerable<object>;
            Assert.IsNotNull(value);
            Assert.IsFalse(value.Any()); // danh sách phải rỗng
        }

        // =====================================================
        // 7) CheckVaccineAvailability – thiếu thông tin => success=false
        // =====================================================
        [TestMethod]
        public void CheckVaccineAvailability_ThieuThongTin_TraJsonThatBai()
        {
            var controller = CreateController();

            var result = controller.CheckVaccineAvailability(null, 0) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var propSuccess = result.Data.GetType().GetProperty("success");
            Assert.IsNotNull(propSuccess);

            bool successValue = (bool)propSuccess.GetValue(result.Data, null);
            Assert.IsFalse(successValue);

            var propMsg = result.Data.GetType().GetProperty("message");
            Assert.IsNotNull(propMsg);
        }

        // =====================================================
        // 8) XacNhanThanhToanQR – Luôn redirect lại với id đúng
        // =====================================================
        [TestMethod]
        public void XacNhanThanhToanQR_LuonRedirectKemIdDung()
        {
            var controller = CreateController();

            int maPhieu = 999;
            var result = controller.XacNhanThanhToanQR(maPhieu) as RedirectToRouteResult;

            Assert.IsNotNull(result);

            // Dù thành công hay thất bại, luôn redirect kèm id = maPhieu
            Assert.AreEqual(maPhieu, result.RouteValues["id"]);
        }

        // =====================================================
        // 🔥 9) FAIL DEMO 1 – Đòi mã thanh toán phải bắt đầu bằng 'ABC'
        // =====================================================
        [TestMethod]
        public void ThanhToanTaiQuay_MaThanhToanPhaiBatDauBangABC_DeMoFail()
        {
            var controller = CreateController();

            int maPhieu = 321;
            controller.ThanhToanTaiQuay(maPhieu);

            // Controller set TempData["SuccessMessage"] chứa mã 'VNVCxxxxxx'
            var msg = controller.TempData["SuccessMessage"] as string;

            Assert.IsNotNull(msg);

            // Thực tế: mã bắt đầu bằng "VNVC", nên assert này LUÔN FAIL
            Assert.IsTrue(msg.Contains("ABC"),
                "DEMO FAIL: Mã thanh toán thực tế bắt đầu bằng 'VNVC', test cố tình đòi 'ABC'.");
        }

        // =====================================================
        // 🔥 10) FAIL DEMO 2 – Đòi VietQR dùng BIN khác 970436
        // =====================================================
        [TestMethod]
        public void LoadPaymentQR_BinKhac970436_DeMoFail()
        {
            var controller = CreateController();

            var result = controller.LoadPaymentQR(1, 100000) as PartialViewResult;
            Assert.IsNotNull(result);

            string url = result.ViewBag.VietQR_URL as string;
            Assert.IsNotNull(url);

            // Thực tế URL chứa "970436" (Vietcombank),
            // test cố tình yêu cầu không được chứa => LUÔN FAIL
            Assert.IsFalse(url.Contains("970436"),
                "DEMO FAIL: Controller đang cố định BIN = 970436, test cố tình đòi khác để fail.");
        }
    }
}
