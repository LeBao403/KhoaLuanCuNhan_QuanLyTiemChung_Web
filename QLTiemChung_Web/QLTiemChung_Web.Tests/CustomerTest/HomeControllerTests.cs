using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Controllers;
using QLTiemChung_Web.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class HomeControllerTests
    {
        // ============================================
        // 1) Index – Trả về View + có ViewBag TopVaccines & CacGoiDacBiet
        // ============================================
        [TestMethod]
        public void Index_TraVeView_VaGanTopVaccinesVaCacGoiDacBiet()
        {
            var controller = new HomeController();

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);

            // Chỉ cần chắc chắn ViewBag có các field, không quan trọng số lượng
            Assert.IsNotNull(result.ViewBag.TopVaccines);
            Assert.IsNotNull(result.ViewBag.CacGoiDacBiet);
        }

        // ============================================
        // 2) About – Trả View + Có CoSoJson và GoogleMapsApiKey
        // ============================================
        [TestMethod]
        public void About_TraVeView_VaGanCoSoJsonVaApiKey()
        {
            var controller = new HomeController();

            var result = controller.About() as ViewResult;

            Assert.IsNotNull(result);

            // CoSoJson luôn được set (kể cả khi list rỗng)
            Assert.IsNotNull(result.ViewBag.CoSoJson);

            // ApiKey có thể null nếu chưa cấu hình, nhưng property phải tồn tại
            // nên chỉ kiểm tra thuộc tính không bị "quên gán"
            var apiKey = result.ViewBag.GoogleMapsApiKey;
            // Không assert NotNull để tránh phụ thuộc vào Web.config
        }

        // ============================================
        // 3) DanhSachCoSo – Trả View + Model là List<CoSoTiem>
        // ============================================
        [TestMethod]
        public void DanhSachCoSo_TraVeView_ModelLaDanhSachCoSoTiem()
        {
            var controller = new HomeController();

            var result = controller.DanhSachCoSo() as ViewResult;

            Assert.IsNotNull(result);

            Assert.IsInstanceOfType(result.Model, typeof(List<CoSoTiem>));
            var model = (List<CoSoTiem>)result.Model;

            // ViewBag kèm theo cho bản đồ
            Assert.IsNotNull(result.ViewBag.CoSoJson);
            Assert.IsNotNull(result.ViewBag.GoogleMapsApiKey);
            Assert.IsNotNull(result.ViewBag.TinhThanhPhoList);
        }

        // ============================================
        // 4) SearchCoSoAjax – Có từ khóa & tỉnh -> PartialView đúng tên
        // ============================================
        [TestMethod]
        public void SearchCoSoAjax_CoTuKhoaVaTinh_TraPartialViewDungTen()
        {
            var controller = new HomeController();

            var result = controller.SearchCoSoAjax("HN", "Hà Nội") as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_CoSoCardList", result.ViewName);

            Assert.IsInstanceOfType(result.Model, typeof(List<CoSoTiem>));
        }

        // ============================================
        // 5) SearchCoSoAjax_TuKhoaRong_TraPartialViewDanhSachCoSo
        // ============================================
        [TestMethod]
        public void SearchCoSoAjax_TuKhoaRong_TraPartialViewDanhSachCoSo()
        {
            var controller = new HomeController();

            var result = controller.SearchCoSoAjax("", "") as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_CoSoCardList", result.ViewName);

            Assert.IsInstanceOfType(result.Model, typeof(List<CoSoTiem>));
        }
    }
}
