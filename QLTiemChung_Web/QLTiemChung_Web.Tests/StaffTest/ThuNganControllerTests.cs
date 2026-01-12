using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Staff.Controllers;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QLTiemChung_Web.Tests.Areas.Staff
{
    [TestClass]
    public class ThuNganControllerTests
    {
        // =========================
        // HELPER: Fake HttpContext + Session + Request
        // =========================

        private ThuNganController CreateController(
            bool isAjax = false,
            Dictionary<string, object> sessionValues = null,
            Dictionary<string, string> requestValues = null)
        {
            var controller = new ThuNganController();

            var httpContext = new FakeHttpContext(isAjax, requestValues);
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
            private readonly HttpRequestBase _request;

            public FakeHttpContext(bool isAjax, Dictionary<string, string> requestValues)
            {
                _request = new FakeRequest(isAjax, requestValues);
            }

            public override HttpSessionStateBase Session => _session;
            public override HttpRequestBase Request => _request;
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

        private class FakeRequest : HttpRequestBase
        {
            private readonly bool _isAjax;
            private readonly Dictionary<string, string> _values;
            private readonly NameValueCollection _headers = new NameValueCollection();

            public FakeRequest(bool isAjax, Dictionary<string, string> values)
            {
                _isAjax = isAjax;
                _values = values ?? new Dictionary<string, string>();

                if (_isAjax)
                {
                    _headers["X-Requested-With"] = "XMLHttpRequest";
                }
            }

            public override string this[string key]
            {
                get
                {
                    if (_isAjax && key == "X-Requested-With")
                        return "XMLHttpRequest";

                    return _values.ContainsKey(key) ? _values[key] : null;
                }
            }

            public override NameValueCollection Headers => _headers;
        }

        // ======================================================
        // 1) Index – filter null => tự set NgayDangKy & NgayKetThuc = hôm nay
        // ======================================================
        [TestMethod]
        public void Index_FilterNull_TuDongSetNgayHomNay()
        {
            var controller = CreateController(); // không Ajax, không request đặc biệt

            var result = controller.Index(null, 1) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<HoaDonIndexViewModel>));

            var filter = result.ViewBag.CurrentFilter as HoaDonFilterModel;
            Assert.IsNotNull(filter);

            Assert.AreEqual(DateTime.Today, filter.NgayDangKy.Value.Date);
            Assert.AreEqual(DateTime.Today, filter.NgayKetThuc.Value.Date);
        }

        // ======================================================
        // 2) Index – Request có NgayKetThuc => override filter.NgayKetThuc
        // ======================================================
        [TestMethod]
        public void Index_RequestCoNgayKetThuc_OverrideFilter()
        {
            var ngayCustom = new DateTime(2024, 12, 25);

            var controller = CreateController(
                isAjax: false,
                sessionValues: null,
                requestValues: new Dictionary<string, string>
                {
                    { "NgayKetThuc", ngayCustom.ToString("yyyy-MM-dd") }
                });

            var filterInput = new HoaDonFilterModel
            {
                NgayDangKy = DateTime.Today.AddDays(-7),
                NgayKetThuc = DateTime.Today // sẽ bị override
            };

            var result = controller.Index(filterInput, 1) as ViewResult;

            Assert.IsNotNull(result);

            var filterOut = result.ViewBag.CurrentFilter as HoaDonFilterModel;
            Assert.IsNotNull(filterOut);

            Assert.AreEqual(ngayCustom.Date, filterOut.NgayKetThuc.Value.Date);
        }

        // ======================================================
        // 3) Index – Là Ajax request => phải trả PartialView "_HoaDonListPartial"
        // ======================================================
        [TestMethod]
        public void Index_AjaxRequest_TraPartialViewHoaDonList()
        {
            var controller = CreateController(
                isAjax: true,
                sessionValues: null,
                requestValues: null);

            var result = controller.Index(null, 1) as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_HoaDonListPartial", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(List<HoaDonIndexViewModel>));
        }

        // ======================================================
        // 4) ChiTietThanhToan – id âm => RedirectToIndex
        // ======================================================
        [TestMethod]
        public void ChiTietThanhToan_IdAm_RedirectToIndex()
        {
            var controller = CreateController();

            var result = controller.ChiTietThanhToan(-1) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        // ======================================================
        // 5) ConfirmPayment – thiếu hình thức thanh toán => success=false
        // ======================================================
        [TestMethod]
        public void ConfirmPayment_ThieuHinhThucThanhToan_TraJsonSuccessFalse()
        {
            var controller = CreateController();

            var result = controller.ConfirmPayment(123, "") as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var prop = result.Data.GetType().GetProperty("success");
            Assert.IsNotNull(prop);

            var val = prop.GetValue(result.Data, null);
            Assert.IsInstanceOfType(val, typeof(bool));
            Assert.IsFalse((bool)val);
        }

        // ======================================================
        // 6) ConfirmPayment – có hình thức thanh toán => Json có field success
        // (không ép phải true vì phụ thuộc DB)
        // ======================================================
        [TestMethod]
        public void ConfirmPayment_CoHinhThucThanhToan_TraJsonCoFieldSuccess()
        {
            var controller = CreateController();

            var result = controller.ConfirmPayment(123, "TienMat") as JsonResult;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var prop = result.Data.GetType().GetProperty("success");
            Assert.IsNotNull(prop);
        }

        // ======================================================
        //  7) Index – TotalCount trong ViewBag luôn >= 0
        // ======================================================      
        [TestMethod]
        public void Index_FilterNull_TotalCountKhongAm()
        {
            var controller = CreateController(); // không Ajax

            var result = controller.Index(null, 1) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<HoaDonIndexViewModel>));

            int totalCount = result.ViewBag.TotalCount;
            Assert.IsTrue(totalCount >= 0);  // chỉ kiểm tra không âm
        }


        // ======================================================
        //  8) FAIL DEMO – Đòi Ajax Index phải trả VIEW chính (thực tế là PartialView)
        // ======================================================
        [TestMethod]
        public void Index_Ajax_PhaiTraViewChinh_DeMoFail()
        {
            var controller = CreateController(
                isAjax: true,
                sessionValues: null,
                requestValues: null);

            var result = controller.Index(null, 1);

            // Thực tế: Index trả PartialViewResult khi IsAjaxRequest = true
            // -> Assert này sẽ luôn FAIL
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "DEMO FAIL: Index(Ajax) thực tế trả PartialViewResult '_HoaDonListPartial', không phải ViewResult.");
        }
    }
}
