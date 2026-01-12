using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Staff.Controllers;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QLTiemChung_Web.Tests.Areas.Staff
{
    [TestClass]
    public class PhieuDangKyControllerTests
    {
        // =========================
        // HELPER: Fake HttpContext + Session
        // =========================
        private PhieuDangKyController CreateControllerWithSession(Dictionary<string, object> sessionValues = null)
        {
            var controller = new PhieuDangKyController();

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

        // ======================================================
        // 1) Index (GET) – Lần load đầu tiên tự set From/ToDate = hôm nay
        // ======================================================
        [TestMethod]
        public void Index_LoadLanDau_TuDongSetNgayHomNay()
        {
            var controller = CreateControllerWithSession();

            var result = controller.Index(1, null) as ViewResult;

            Assert.IsNotNull(result);

            var filter = result.ViewBag.CurrentFilter as PhieuDangKyFilterModel;
            Assert.IsNotNull(filter);

            Assert.AreEqual(DateTime.Today, filter.FromDate.Value.Date);
            Assert.AreEqual(DateTime.Today, filter.ToDate.Value.Date);
        }

        // ======================================================
        // 2) Search AJAX – filter null => trả PartialView rỗng
        // ======================================================
        [TestMethod]
        public void SearchPhieuDangKyAjax_FilterNull_TraPartialRong()
        {
            var controller = CreateControllerWithSession();

            var result = controller.SearchPhieuDangKyAjax(null) as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_PhieuDangKyTable", result.ViewName);

            Assert.IsInstanceOfType(result.Model, typeof(List<PhieuDangKyViewModel>));
            var list = (List<PhieuDangKyViewModel>)result.Model;
            Assert.AreEqual(0, list.Count);
        }

        // ======================================================
        // 3) Search AJAX – có filter => trả PartialView + Model List
        // ======================================================
        [TestMethod]
        public void SearchPhieuDangKyAjax_CoFilter_TraPartialViewVaModel()
        {
            var controller = CreateControllerWithSession();

            var filter = new PhieuDangKyFilterModel
            {
                SDT = "0123456789",
                HinhThucDangKy = "Online"
            };

            var result = controller.SearchPhieuDangKyAjax(filter) as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_PhieuDangKyTable", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(List<PhieuDangKyViewModel>));
        }

        // ======================================================
        // 4) ChiTietPhieu – id âm => Redirect về Index
        // ======================================================
        [TestMethod]
        public void ChiTietPhieu_IdAm_RedirectToIndex()
        {
            var controller = CreateControllerWithSession();

            var result = controller.ChiTietPhieu(-1) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        // ======================================================
        // 5) Create GET – set Title + CoSoTiemList + NewCustomerModel
        // ======================================================
        [TestMethod]
        public void Create_Get_TaoViewVoiTitleVaCoSoList()
        {
            var controller = CreateControllerWithSession();

            var result = controller.Create() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Tạo Phiếu đăng ký", result.ViewBag.Title);
            Assert.IsNotNull(result.ViewBag.CoSoTiemList);
            Assert.IsNotNull(result.ViewBag.NewCustomerModel);
            Assert.IsInstanceOfType(result.Model, typeof(PhieuDangKyCreateModel));
        }

        // ======================================================
        // 6) Create POST – không có người tiêm => ModelState invalid, trả View
        // ======================================================
        [TestMethod]
        public void Create_Post_KhongCoNguoiTiem_ModelStateInvalid_TraView()
        {
            var controller = CreateControllerWithSession();

            var model = new PhieuDangKyCreateModel
            {
                DanhSachNguoiTiem = new List<NguoiTiemViewModel>() // rỗng
            };

            var result = controller.Create(model) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.IsFalse(controller.ModelState.IsValid);
        }

        // ======================================================
        // 7) SearchVaccineAndGoi – không có MaCoSo trong Session => success=false
        // ======================================================
        [TestMethod]
        public void SearchVaccineAndGoi_KhongCoMaCoSo_JsonSuccessFalse()
        {
            var controller = CreateControllerWithSession(); // không set MaCoSo

            var result = controller.SearchVaccineAndGoi("abc") as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var prop = result.Data.GetType().GetProperty("success");
            Assert.IsNotNull(prop);

            var val = prop.GetValue(result.Data, null);
            Assert.IsInstanceOfType(val, typeof(bool));
            Assert.IsFalse((bool)val);
        }

        // ======================================================
        // 8) AddNewKhachHang – ModelState invalid => success=false
        // ======================================================
        [TestMethod]
        public void AddNewKhachHang_ModelStateInvalid_TraJsonSuccessFalse()
        {
            var controller = CreateControllerWithSession();

            var model = new KhachHangCreateModel
            {
                HoTen = "",      // thiếu dữ liệu => invalid
                SDT = ""         // ...
            };

            controller.ModelState.AddModelError("HoTen", "Thiếu tên");

            var result = controller.AddNewKhachHang(model) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var prop = result.Data.GetType().GetProperty("success");
            Assert.IsNotNull(prop);

            var val = prop.GetValue(result.Data, null);
            Assert.IsInstanceOfType(val, typeof(bool));
            Assert.IsFalse((bool)val);
        }

        // ======================================================
        // 🔥 FAIL DEMO 1 – Đòi Index lần đầu FromDate phải NULL (thực tế là Today)
        // ======================================================
        [TestMethod]
        public void Index_LoadLanDau_FromDatePhaiNull_DeMoFail()
        {
            var controller = CreateControllerWithSession();

            var result = controller.Index(1, null) as ViewResult;

            Assert.IsNotNull(result);

            var filter = result.ViewBag.CurrentFilter as PhieuDangKyFilterModel;
            Assert.IsNotNull(filter);

            // Cố tình sai: thực tế FromDate đã được set = DateTime.Today
            Assert.IsNull(filter.FromDate,
                "DEMO FAIL: FromDate thực tế KHÔNG null, mà bằng DateTime.Today.");
        }

        // ======================================================
        // 🔥 FAIL DEMO 2 – Đòi SearchKhachHang trả ViewResult (thực tế là Json)
        // ======================================================
        [TestMethod]
        public void SearchKhachHang_PhaiTraViewResult_DeMoFail()
        {
            var controller = CreateControllerWithSession();

            var result = controller.SearchKhachHang("0123456789", DateTime.Today);

            // Thực tế action trả JsonResult nên assert này sẽ FAIL
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "DEMO FAIL: SearchKhachHang thực tế trả JsonResult, không phải ViewResult.");
        }
    }
}
