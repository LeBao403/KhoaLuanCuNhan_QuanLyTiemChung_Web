using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Controllers;
using QLTiemChung_Web.Models;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class AccountControllerTests
    {
        // ============================================
        // HELPER: Fake HttpContext + Session
        // ============================================

        private AccountController CreateControllerWithSession(Dictionary<string, object> sessionValues = null)
        {
            var controller = new AccountController();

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

            public override void Clear()
            {
                _data.Clear();
            }
        }

        // ============================================
        // 1) LOGIN (GET) – có returnUrl
        // ============================================
        [TestMethod]
        public void Login_Get_CoReturnUrl_SetDungViewBagVaModel()
        {
            var controller = new AccountController();
            string returnUrl = "/gio-hang";

            var result = controller.Login(returnUrl) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(LoginViewModel));

            Assert.AreEqual(returnUrl, result.ViewBag.ReturnUrl);
            Assert.AreEqual("login", result.ViewBag.CurrentForm);
        }

        // ============================================
        // 2) LOGIN (GET) – không có returnUrl
        // ============================================
        [TestMethod]
        public void Login_Get_KhongReturnUrl_ReturnUrlNull_CurrentFormLogin()
        {
            var controller = new AccountController();

            var result = controller.Login(null) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(LoginViewModel));

            Assert.IsNull(result.ViewBag.ReturnUrl);
            Assert.AreEqual("login", result.ViewBag.CurrentForm);
        }

        // ============================================
        // 3) LOGIN (POST) – ModelState invalid => trả lại View
        // (CHỈ test nhánh đầu, không chạm DB)
        // ============================================
        [TestMethod]
        public void Login_Post_ModelStateInvalid_TraViewVaGiuCurrentFormLogin()
        {
            var controller = new AccountController();
            var model = new LoginViewModel
            {
                Username = "",
                Password = ""
            };

            controller.ModelState.AddModelError("Username", "Thiếu tên đăng nhập");

            var result = controller.Login(model, "/") as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.AreEqual("login", result.ViewBag.CurrentForm);
        }

        // ============================================
        // 4) REGISTER (GET) – trả View + model đúng + CurrentForm=register
        // ============================================
        [TestMethod]
        public void Register_Get_TraViewVoiModelVaCurrentFormRegister()
        {
            var controller = new AccountController();

            var result = controller.Register() as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(KhachHangRegisterModel));
            Assert.AreEqual("register", result.ViewBag.CurrentForm);
        }

        // ============================================
        // 5) Login GET tạo model với Username/Password rỗng
        // ============================================
        [TestMethod]
        public void Login_Get_ModelMoi_UsernameVaPasswordRong()
        {
            var controller = new AccountController();

            var result = controller.Login(null) as ViewResult;

            Assert.IsNotNull(result);

            var model = result.Model as LoginViewModel;
            Assert.IsNotNull(model);

            Assert.IsTrue(string.IsNullOrEmpty(model.Username));
            Assert.IsTrue(string.IsNullOrEmpty(model.Password));
        }


        // ============================================
        // 6) ForgotPassword – trả View + CurrentForm = "forgot"
        // ============================================
        [TestMethod]
        public void ForgotPassword_Get_TraViewVaSetCurrentFormForgot()
        {
            var controller = new AccountController();

            var result = controller.ForgotPassword() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("forgot", result.ViewBag.CurrentForm);
        }

        // ============================================
        // 7) Profile – Redirect sang KhachHang/Profile
        // ============================================
        [TestMethod]
        public void Profile_Get_RedirectToKhachHangProfile()
        {
            var controller = new AccountController();

            var result = controller.Profile() as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Profile", result.RouteValues["action"]);
            Assert.AreEqual("KhachHang", result.RouteValues["controller"]);
        }

        // ============================================
        // 8) FAIL DEMO 1 – Cố tình đòi Login GET trả CurrentForm = "register"
        // ============================================
        [TestMethod]
        public void Login_Get_CurrentFormPhaiLaRegister_DeMoFail()
        {
            var controller = new AccountController();

            var result = controller.Login(null) as ViewResult;

            Assert.IsNotNull(result);
            // Thực tế CurrentForm = "login", nên assert này luôn FAIL
            Assert.AreEqual("register", result.ViewBag.CurrentForm,
                "DEMO FAIL: Controller đang set CurrentForm = 'login', test cố tình yêu cầu 'register'.");
        }

        // ============================================
        //  9) FAIL DEMO 2 – Cố tình đòi Logout redirect sang Login
        // ============================================
        [TestMethod]
        public void Logout_PhaiRedirectDenAccountLogin_DeMoFail()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "UserType", "Customer" }
            });

            var result = controller.Logout() as RedirectToRouteResult;

            Assert.IsNotNull(result);
            // Thực tế redirect Home/Index, nên assert này FAIL
            Assert.AreEqual("Login", result.RouteValues["action"],
                "DEMO FAIL: Controller redirect về Home/Index, test cố tình đòi về Account/Login.");
        }

        // ============================================
        // 10) REGISTER (GET) – Model mới tạo phải có SDT rỗng (demo logic đơn giản)
        // ============================================
        [TestMethod]
        public void Register_Get_ModelMoi_TatCaTruongChuoiBanDauNullHoacRong()
        {
            var controller = new AccountController();

            var result = controller.Register() as ViewResult;

            Assert.IsNotNull(result);

            var model = result.Model as KhachHangRegisterModel;
            Assert.IsNotNull(model);

            // Chỉ check vài field chính rỗng
            Assert.IsTrue(string.IsNullOrEmpty(model.SDT));
            Assert.IsTrue(string.IsNullOrEmpty(model.Email));
            Assert.IsTrue(string.IsNullOrEmpty(model.HoTen));
        }
    }
}
