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
    public class VaccineControllerTest
    {
        // ==============================
        // HELPER GIẢ LẬP HttpContext
        // ==============================
        private VaccineController CreateController()
        {
            var controller = new VaccineController();
            controller.ControllerContext = new ControllerContext(
                new FakeHttpContext(),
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
        // 1) DanhSachVaccine – filter null => không crash, trả View
        // =====================================================
        [TestMethod]
        public void DanhSachVaccine_FilterNull_TraView()
        {
            var controller = CreateController();

            var result = controller.DanhSachVaccine(1, null) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<Vaccine>));
        }

        // =====================================================
        // 2) DanhSachVaccine – Page truyền vào => ViewBag.Page = page
        // =====================================================
        [TestMethod]
        public void DanhSachVaccine_ViewBagPageDungGiaTri()
        {
            var controller = CreateController();

            var result = controller.DanhSachVaccine(5, new VaccineFilterModel()) as ViewResult;

            Assert.AreEqual(5, result.ViewBag.Page);
        }

        // =====================================================
        // 3) SearchVaccineAjax – filter null => trả PartialView rỗng
        // =====================================================
        [TestMethod]
        public void SearchVaccineAjax_FilterNull_TraListRong()
        {
            var controller = CreateController();

            var result = controller.SearchVaccineAjax(null) as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<Vaccine>));
        }

        // =====================================================
        // 4) ChiTietVaccine – id không tồn tại => HttpNotFound
        // =====================================================
        [TestMethod]
        public void ChiTietVaccine_IdKhongTonTai_TraNotFound()
        {
            var controller = CreateController();

            var result = controller.ChiTietVaccine("KHONG_CO") as HttpNotFoundResult;

            Assert.IsNotNull(result);
        }

        // =====================================================
        // 5) SearchGoiVaccineAjax – filter null => trả list rỗng
        // =====================================================
        [TestMethod]
        public void SearchGoiVaccineAjax_FilterNull_TraListRong()
        {
            var controller = CreateController();

            var result = controller.SearchGoiVaccineAjax(null) as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<GoiVaccine>));
        }

        // =====================================================
        // 6) DanhSachGoiVaccine – Phân trang hoạt động
        // =====================================================
        [TestMethod]
        public void DanhSachGoiVaccine_SetPageDungGiaTri()
        {
            var controller = CreateController();

            var result = controller.DanhSachGoiVaccine(3) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.ViewBag.Page);
        }

        // =====================================================
        // 7) ChiTietGoiVaccine – id không tồn tại => NotFound
        // =====================================================
        [TestMethod]
        public void ChiTietGoiVaccine_IdKhongTonTai_NotFound()
        {
            var controller = CreateController();

            var result = controller.ChiTietGoiVaccine(999999) as HttpNotFoundResult;

            Assert.IsNotNull(result);
        }

        // =====================================================
        // 🔥 8) FAIL DEMO – Mong đợi ViewName = "SaiTenView"
        // =====================================================
        [TestMethod]
        public void DanhSachVaccine_TenViewPhaiLa_SaiTenView_DeMoFail()
        {
            var controller = CreateController();

            var result = controller.DanhSachVaccine() as ViewResult;

            // Controller trả về View() => ViewName = "" (mặc định)
            // Test cố tình đòi sai tên => FAIL
            Assert.AreEqual("SaiTenView", result.ViewName,
                "DEMO FAIL: ViewName thực tế rỗng (mặc định), test cố tình đòi 'SaiTenView'.");
        }
    }
}
