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
    public class ThucHienTiemControllerTests
    {
        // =========================
        // HELPER: Fake HttpContext + Session
        // =========================
        private ThucHienTiemController CreateControllerWithSession(Dictionary<string, object> sessionValues = null)
        {
            var controller = new ThucHienTiemController();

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
        // 1) Index – có MaCoSo nhưng KHÔNG có MaPhong => trả danh sách rỗng + ErrorMessage
        // ======================================================
        [TestMethod]
        public void Index_KhongCoMaPhong_TrongSession_TraViewRongVaThongBaoLoi()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 }  // KHÔNG set MaPhong
            });

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<DanhSachChoTiem_PhieuViewModel>));

            var list = (List<DanhSachChoTiem_PhieuViewModel>)result.Model;
            Assert.AreEqual(0, list.Count); // danh sách rỗng

            Assert.IsNotNull(result.ViewBag.ErrorMessage); // có thông báo lỗi
        }

        // ======================================================
        // 2) Index – có MaPhong => View trả về không null, Title đúng
        // ======================================================
        [TestMethod]
        public void Index_CoMaPhong_TitleDungVaModelKhongNull()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 },
                { "MaPhong", 2 }
            });

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Danh sách chờ tiêm", result.ViewBag.Title);
            Assert.IsNotNull(result.Model); // không kiểm tra sâu để tránh phụ thuộc DB
        }

        // ======================================================
        // 3) Index – gọi với nhiều lần / page khác nhau vẫn trả ViewResult
        // (dù action không dùng page, test này chỉ để đảm bảo không vỡ)
        // ======================================================
        [TestMethod]
        public void Index_GoiNhieuLan_KhongGayLoi()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 },
                { "MaPhong", 2 }
            });

            var result1 = controller.Index() as ViewResult;
            var result2 = controller.Index() as ViewResult;

            Assert.IsNotNull(result1);
            Assert.IsNotNull(result2);
        }

        // ======================================================
        // 4) HoanThanhMuiTiem – ModelState invalid => redirect về ChiTietTiem + set TempData ModelStateError
        // ======================================================
        [TestMethod]
        public void HoanThanhMuiTiem_ModelStateInvalid_RedirectToChiTietVaSetTempDataLoi()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaNV", "NV001" }
            });

            var vm = new HoanThanhMuiTiemViewModel
            {
                MaPhieuTiem = 123,          // dùng cho redirect
                MaChiTietPhieuTiem = 0      // nhưng ta sẽ ép ModelState invalid
            };

            controller.ModelState.AddModelError("MaChiTietPhieuTiem", "Thiếu mã chi tiết");

            var result = controller.HoanThanhMuiTiem(vm) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("ChiTietTiem", result.RouteValues["action"]);
            Assert.AreEqual(123, result.RouteValues["id"]); // id = MaPhieuTiem

            Assert.IsNotNull(controller.TempData["ModelStateError"]);
        }

        // ======================================================
        // 5) HoanThanhMuiTiem – Model hợp lệ => luôn redirect về ChiTietTiem
        // ======================================================
        [TestMethod]
        public void HoanThanhMuiTiem_ModelHopLe_RedirectToChiTietTiem()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaNV", "NV001" }  // Bác sĩ tiêm
            });

            var vm = new HoanThanhMuiTiemViewModel
            {
                MaPhieuTiem = 10,
                MaChiTietPhieuTiem = 100,
                TinhTrangSauTiem = "Ổn",
                GhiChu = "Không có phản ứng bất thường"
            };

            var result = controller.HoanThanhMuiTiem(vm) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("ChiTietTiem", result.RouteValues["action"]);
            Assert.AreEqual(10, result.RouteValues["id"]);
        }

        // ======================================================
        // 6) HoanThanhMuiTiem – Không nhập Tình trạng sau tiêm => vẫn redirect bình thường
        // (Chỉ khác là nhánh gửi email bị bỏ qua)
        // ======================================================
        [TestMethod]
        public void HoanThanhMuiTiem_KhongNhapTinhTrangSauTiem_VanRedirectBinhThuong()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaNV", "NV002" }
            });

            var vm = new HoanThanhMuiTiemViewModel
            {
                MaPhieuTiem = 20,
                MaChiTietPhieuTiem = 200,
                TinhTrangSauTiem = null,
                GhiChu = "Tiêm xong không ghi chú"
            };

            var result = controller.HoanThanhMuiTiem(vm) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("ChiTietTiem", result.RouteValues["action"]);
            Assert.AreEqual(20, result.RouteValues["id"]);
        }

        // ======================================================
        // 7) ChiTietTiem – luôn trả ActionResult không null (View hoặc Redirect)
        // ======================================================
        [TestMethod]
        public void ChiTietTiem_GoiAction_TraVeActionResultKhongNull()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "HoTen", "Bác sĩ A" }
            });

            var result = controller.ChiTietTiem(1); // id giả

            Assert.IsNotNull(result); // Có thể là ViewResult hoặc RedirectToRouteResult tùy DB, chỉ cần không null
        }

        // ======================================================
        //  FAIL DEMO 1 – Đòi Index khi không có MaPhong phải trả Redirect (thực tế trả View)
        // ======================================================
        [TestMethod]
        public void Index_KhongCoMaPhong_PhaiRedirect_DeMoFail()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaCoSo", 1 }
            });

            var result = controller.Index();

            // Thực tế là ViewResult, nên assert này luôn FAIL
            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult),
                "DEMO FAIL: Index thực tế trả ViewResult khi thiếu MaPhong, không phải Redirect.");
        }

        // ======================================================
        // FAIL DEMO 2 – Đòi HoanThanhMuiTiem hợp lệ trả ViewResult (thực tế luôn Redirect)
        // ======================================================
        [TestMethod]
        public void HoanThanhMuiTiem_ModelHopLe_PhaiTraView_DeMoFail()
        {
            var controller = CreateControllerWithSession(new Dictionary<string, object>
            {
                { "MaNV", "NV003" }
            });

            var vm = new HoanThanhMuiTiemViewModel
            {
                MaPhieuTiem = 99,
                MaChiTietPhieuTiem = 999,
                TinhTrangSauTiem = "Ổn",
                GhiChu = "Demo"
            };

            var result = controller.HoanThanhMuiTiem(vm);

            // Thực tế là RedirectToRouteResult, nên assert này FAIL
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "DEMO FAIL: Action HoanThanhMuiTiem thực tế luôn redirect, không trả ViewResult.");
        }
    }
}
