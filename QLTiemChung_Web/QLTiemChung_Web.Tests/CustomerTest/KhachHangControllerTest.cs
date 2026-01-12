using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Controllers;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class KhachHangControllerTest
    {
        // ==============================
        // HELPER: Fake HttpContext + Session
        // ==============================
        private KhachHangController CreateController(Dictionary<string, object> sessionValues = null)
        {
            var controller = new KhachHangController();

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
        // 1) ThongTinCaNhan – id null/empty => BadRequest
        // =====================================================
        [TestMethod]
        public void ThongTinCaNhan_IdRong_TraBadRequest()
        {
            var controller = CreateController();

            var result = controller.ThongTinCaNhan("") as HttpStatusCodeResult;

            Assert.IsNotNull(result);
            Assert.AreEqual((int)System.Net.HttpStatusCode.BadRequest, result.StatusCode);
        }

        // =====================================================
        // 2) Profile (GET) – Không có Session["MaKH"] => Redirect Login
        // =====================================================
        [TestMethod]
        public void Profile_Get_KhongDangNhap_RedirectToLogin()
        {
            var controller = CreateController(); // không set MaKH

            var result = controller.Profile() as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Login", result.RouteValues["action"]);
            Assert.AreEqual("Account", result.RouteValues["controller"]);
        }

        // =====================================================
        // 3) Profile (GET) – Có MaKH => Trả View + ActiveMenu = "info"
        // =====================================================
        [TestMethod]
        public void Profile_Get_DangNhap_TraViewVaActiveMenuInfo()
        {
            var controller = CreateController(new Dictionary<string, object>
            {
                { "MaKH", "KH_TEST" }
            });

            var result = controller.Profile() as ViewResult;

            Assert.IsNotNull(result);
            // model có thể null nếu MaKH không có trong DB -> không assert kiểu Model
            Assert.AreEqual("info", result.ViewBag.ActiveMenu);
        }

        // =====================================================
        // 4) EditProfile (POST) – ModelState invalid => Trả lại View + ActiveMenu = "info"
        // =====================================================
        [TestMethod]
        public void EditProfile_Post_InvalidModel_TraLaiViewVaActiveMenuInfo()
        {
            var controller = CreateController(new Dictionary<string, object>
            {
                { "MaKH", "KH_TEST" }
            });

            var model = new ProfileViewModel(); // để trống cho chắc invalid
            controller.ModelState.AddModelError("HoTen", "Tên bắt buộc");

            var result = controller.EditProfile(model) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.AreEqual("info", result.ViewBag.ActiveMenu);
            Assert.IsFalse(controller.ModelState.IsValid);
        }

        // =====================================================
        // 5) DoiMatKhau (POST) – ModelState invalid => Trả lại View + ActiveMenu = "password"
        // =====================================================
        [TestMethod]
        public void DoiMatKhau_Post_InvalidModel_TraLaiViewVaActiveMenuPassword()
        {
            var controller = CreateController(new Dictionary<string, object>
            {
                { "MaKH", "KH_TEST" }
            });

            var model = new ChangePasswordViewModel(); // thiếu field => invalid
            controller.ModelState.AddModelError("MatKhauMoi", "Mật khẩu mới bắt buộc");

            var result = controller.DoiMatKhau(model) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.AreEqual("password", result.ViewBag.ActiveMenu);
            Assert.IsFalse(controller.ModelState.IsValid);
        }

        // =====================================================
        // 6) LichSuTiem – Không đăng nhập => Redirect Login
        // =====================================================
        [TestMethod]
        public void LichSuTiem_KhongDangNhap_RedirectToLogin()
        {
            var controller = CreateController(); // không có MaKH

            var result = controller.LichSuTiem(null) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Login", result.RouteValues["action"]);
            Assert.AreEqual("Account", result.RouteValues["controller"]);
        }

        // =====================================================
        // 🔥 7) FAIL DEMO – DoiMatKhau_Get phải có ActiveMenu = "info"
        //      (Nhưng thực tế controller set "password" => test này luôn FAIL)
        // =====================================================
        [TestMethod]
        public void DoiMatKhau_Get_ActiveMenuPhaiLaInfo_DeMoFail()
        {
            var controller = CreateController(new Dictionary<string, object>
            {
                { "MaKH", "KH_TEST" }
            });

            var result = controller.DoiMatKhau() as ViewResult;

            Assert.IsNotNull(result);

            // Controller thực tế: ViewBag.ActiveMenu = "password"
            // Test CỐ TÌNH đòi "info" để luôn FAIL
            Assert.AreEqual("info", result.ViewBag.ActiveMenu,
                "DEMO FAIL: Controller đang đặt ActiveMenu = 'password', test cố tình đòi 'info' để minh họa test fail.");
        }
    }
}
