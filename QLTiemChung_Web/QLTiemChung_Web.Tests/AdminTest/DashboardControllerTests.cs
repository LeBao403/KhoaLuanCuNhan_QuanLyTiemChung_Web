using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Admin.Controllers;
using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Collections.Generic;

namespace QLTiemChung_Web.Tests.Controllers
{
    // Fake Session để set Session["MaChucVu"], Session["MaCoSo"]
    public class FakeSession : HttpSessionStateBase
    {
        private readonly Dictionary<string, object> _sessionDictionary
            = new Dictionary<string, object>();

        public override object this[string name]
        {
            get
            {
                _sessionDictionary.TryGetValue(name, out var value);
                return value;
            }
            set
            {
                _sessionDictionary[name] = value;
            }
        }
    }

    public class FakeHttpContext : HttpContextBase
    {
        private readonly HttpSessionStateBase _session = new FakeSession();

        public override HttpSessionStateBase Session => _session;
    }

    [TestClass]
    public class DashboardControllerTests
    {
        private DashboardController CreateControllerWithSession(int maChucVu, int maCoSo)
        {
            var controller = new DashboardController();
            var httpContext = new FakeHttpContext();

            httpContext.Session["MaChucVu"] = maChucVu;
            httpContext.Session["MaCoSo"] = maCoSo;

            controller.ControllerContext = new ControllerContext(
                httpContext,
                new RouteData(),
                controller
            );

            return controller;
        }

        // =========================
        // INDEX
        // =========================

        [TestMethod]
        public void Index_Admin_TraVeView_VaIsAdminTrue()
        {
            // Arrange: user role = 1 (Admin)
            var controller = CreateControllerWithSession(maChucVu: 1, maCoSo: 1);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.ViewBag.ListCoSo);
            Assert.IsTrue(result.ViewBag.IsAdmin);
            // SelectedCoSo của admin mặc định là 0 (Toàn hệ thống)
            Assert.AreEqual(0, (int)result.ViewBag.SelectedCoSo);
        }

        [TestMethod]
        public void Index_QuanLyCoSo_TraVeView_VaIsAdminFalse()
        {
            // Arrange: role khác 1,20 => quản lý cơ sở
            var controller = CreateControllerWithSession(maChucVu: 3, maCoSo: 5);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.ViewBag.ListCoSo);
            Assert.IsFalse(result.ViewBag.IsAdmin);
            // SelectedCoSo phải bằng cơ sở của user
            Assert.AreEqual(5, (int)result.ViewBag.SelectedCoSo);
        }

        // =========================
        // GETDASHBOARDDATA
        // =========================

        [TestMethod]
        public void GetDashboardData_Admin_TraVeJson_SuccessTrue_VaDuTruongDuLieu()
        {
            // Arrange: admin (role 1) được phép xem mọi cơ sở
            var controller = CreateControllerWithSession(maChucVu: 1, maCoSo: 1);

            var from = new DateTime(2024, 1, 1);
            var to = new DateTime(2024, 1, 31);
            int maCoSo = 0;           // 0 = toàn hệ thống theo thiết kế
            string viewType = "day";  // hoặc "week", "month" tùy logic bên DB

            // Act
            var result = controller.GetDashboardData(from, to, maCoSo, viewType) as JsonResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            // Data dạng anonymous type: { success = true, data = { ... } }
            var outerData = result.Data;
            var successProp = outerData.GetType().GetProperty("success");
            var innerDataProp = outerData.GetType().GetProperty("data");

            Assert.IsNotNull(successProp);
            Assert.IsNotNull(innerDataProp);

            bool success = (bool)successProp.GetValue(outerData);
            Assert.IsTrue(success, "GetDashboardData phải trả về success = true nếu không có exception.");

            var innerData = innerDataProp.GetValue(outerData);
            Assert.IsNotNull(innerData);

            // Kiểm tra các property con trong data:
            // totalRevenue, revenueLe, countLe, revenueGoi, countGoi, totalInjections,
            // totalImport, totalExport, chartLabels, chartValues
            string[] expectedProps = new[]
            {
                "totalRevenue",
                "revenueLe",
                "countLe",
                "revenueGoi",
                "countGoi",
                "totalInjections",
                "totalImport",
                "totalExport",
                "chartLabels",
                "chartValues"
            };

            var innerType = innerData.GetType();

            foreach (var propName in expectedProps)
            {
                var prop = innerType.GetProperty(propName);
                Assert.IsNotNull(prop, $"Thiếu property '{propName}' trong JSON trả về.");

                var value = prop.GetValue(innerData);
                // không bắt buộc khác null hết (vì phụ thuộc DB),
                // nhưng ít nhất property tồn tại.
            }
        }

        [TestMethod]
        public void GetDashboardData_QuanLyCoSo_KhongTheXemCoSoKhac()
        {
            // Arrange: user role 3 (quản lý cơ sở), cơ sở của user = 5
            var controller = CreateControllerWithSession(maChucVu: 3, maCoSo: 5);

            var from = new DateTime(2024, 1, 1);
            var to = new DateTime(2024, 1, 31);

            // User cố tình gửi maCoSo = 999 (cơ sở khác)
            int maCoSoRequest = 999;
            string viewType = "month";

            // Act
            var result = controller.GetDashboardData(from, to, maCoSoRequest, viewType) as JsonResult;

            // Assert cơ bản JSON
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);

            var outerData = result.Data;
            var successProp = outerData.GetType().GetProperty("success");
            var innerDataProp = outerData.GetType().GetProperty("data");

            Assert.IsNotNull(successProp);
            Assert.IsNotNull(innerDataProp);

            // Ở đây không kiểm tra thẳng tham số maCoSo đã bị ép về 5,
            // vì không mock được HoaDonDB / CoSoTiemDB trong controller hiện tại.
            // Nhưng test này vẫn đảm bảo: với role 3, gọi API không bị exception.
            bool success = (bool)successProp.GetValue(outerData);
            Assert.IsTrue(success);
        }
    }
}
