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
    public class KhamSangLocControllerTests
    {
        // =========================
        // HELPER: Fake HttpContext + Session
        // =========================

        private KhamSangLocController CreateControllerWithSession(Dictionary<string, object> sessionValues = null)
        {
            var controller = new KhamSangLocController();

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

        // ===========================================
        // 1) GET Index – trả View, set Title
        // ===========================================
        [TestMethod]
        public void Index_Get_TraVeView_VaSetTitle()
        {
            var controller = CreateControllerWithSession();

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Tìm kiếm KSL", result.ViewBag.Title);
        }

        // ===========================================
        // 2) GET Index – luôn load DanhMucTienSu (không null)
        // ===========================================
        [TestMethod]
        public void Index_Get_LoadDanhMucTienSu_KhongNull()
        {
            var controller = CreateControllerWithSession();

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.ViewBag.DanhMucTienSu);
        }

        // ===========================================
        // 3) POST Index – ModelState invalid -> trả View(model)
        // ===========================================
        [TestMethod]
        public void Index_Post_ModelStateInvalid_TraVeView_TempDataError()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaNV", "NV001" }
            });

            var model = new KhamSangLocSubmitModel
            {
                MaPhieu = 1,
                KetLuan = "Đủ điều kiện"
            };

            controller.ModelState.AddModelError("Test", "Lỗi giả lập");

            var result = controller.Index(model) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
            Assert.IsNotNull(controller.TempData["ErrorMessage"]);
        }

        // ===========================================
        // 4) POST Index – ModelState valid -> RedirectToIndex
        // ===========================================
        [TestMethod]
        public void Index_Post_ModelStateValid_RedirectToIndex()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaNV", "NV001" }
            });

            var model = new KhamSangLocSubmitModel
            {
                MaPhieu = 1,
                KetLuan = "Không đủ điều kiện"
            };

            // ModelState mặc định là Valid
            var result = controller.Index(model) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        // ===========================================
        // 5) SearchHenKham – KHÔNG có MaPhong trong Session -> lỗi
        // ===========================================
        [TestMethod]
        public void SearchHenKham_KhongCoMaPhong_TrongSession_TraJsonError()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 } // KHÔNG set MaPhong
            });

            var result = controller.SearchHenKham("2025-01-01") as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            // Lấy property "success" bằng reflection (không dùng dynamic)
            var successProp = result.Data.GetType().GetProperty("success");
            Assert.IsNotNull(successProp, "Json trả về phải có field 'success'.");

            var valueObj = successProp.GetValue(result.Data, null);
            Assert.IsInstanceOfType(valueObj, typeof(bool));

            bool success = (bool)valueObj;
            Assert.IsFalse(success); // không có MaPhong -> phải false
        }

        // ===========================================
        // 6) SearchHenKham – Ngày sai định dạng -> lỗi
        // ===========================================
        [TestMethod]
        public void SearchHenKham_NgayHenSaiDinhDang_TraJsonError()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 },
                { "MaPhong", 2 }
            });

            var result = controller.SearchHenKham("abc") as JsonResult; // sai định dạng ngày

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var successProp = result.Data.GetType().GetProperty("success");
            Assert.IsNotNull(successProp, "Json trả về phải có field 'success'.");

            var valueObj = successProp.GetValue(result.Data, null);
            Assert.IsInstanceOfType(valueObj, typeof(bool));

            bool success = (bool)valueObj;
            Assert.IsFalse(success); // ngày sai định dạng -> success = false
        }

        // ===========================================
        // 7) SearchHenKham – Ngày đúng định dạng -> luôn trả Json (success true/false tùy DB)
        // ===========================================
        [TestMethod]
        public void SearchHenKham_NgayHenDungDinhDang_TraJsonKhongNull()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 },
                { "MaPhong", 2 }
            });

            var result = controller.SearchHenKham("2025-01-01") as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);
        }

        // ===========================================
        // 8) GetTienSuBenhNhan – luôn trả JsonResult
        // ===========================================
        [TestMethod]
        public void GetTienSuBenhNhan_TraJsonResult()
        {
            var controller = CreateControllerWithSession();

            var result = controller.GetTienSuBenhNhan("KH001") as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);
        }

        // ===========================================
        // 9) GetPhieuKhamSangLoc – luôn trả JsonResult
        // ===========================================
        [TestMethod]
        public void GetPhieuKhamSangLoc_TraJsonResult()
        {
            var controller = CreateControllerWithSession();

            var result = controller.GetPhieuKhamSangLoc(1) as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);
        }

        // ===========================================
        //  FAIL DEMO 1 – Cố tình đòi Title sai
        // ===========================================
        [TestMethod]
        public void Index_Get_TitlePhaiLaKhac_DeMoFail()
        {
            var controller = CreateControllerWithSession();

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);

            // Cố tình đòi title sai để test FAIL
            Assert.AreEqual("Trang khác", result.ViewBag.Title,
                "DEMO FAIL: thực tế Title là 'Tìm kiếm KSL'.");
        }

        // ===========================================
        // FAIL DEMO 2 – Cố tình bắt SearchHenKham trả ViewResult
        // ===========================================
        [TestMethod]
        public void SearchHenKham_PhaiTraViewResult_DeMoFail()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 },
                { "MaPhong", 2 }
            });

            var result = controller.SearchHenKham("2025-01-01");

            // Action thực tế trả JsonResult, nên assert này luôn sai
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "DEMO FAIL: SearchHenKham thực tế trả JsonResult, không phải ViewResult.");
        }
    }
}
