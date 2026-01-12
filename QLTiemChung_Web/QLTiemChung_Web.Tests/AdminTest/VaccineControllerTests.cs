using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.Areas.Admin.Controllers;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace QLTiemChung_Web.Tests.Controllers
{
    [TestClass]
    public class VaccineControllerTests
    {
        // ======================================================
        // 1) DANH SÁCH GÓI TIÊM – TRẢ VIEW + MODEL KHÔNG NULL
        // ======================================================
        [TestMethod]
        public void DanhSachGoiTiem_Trang1_TraVeViewVaModelKhongNull()
        {
            var controller = new VaccineController();

            var result = controller.DanhSachGoiTiem(1) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<GoiVaccine>));
        }

        // ======================================================
        // 2) DANH SÁCH GÓI TIÊM – THÔNG TIN PHÂN TRANG
        // ======================================================
        [TestMethod]
        public void DanhSachGoiTiem_Trang2_ViewBagDungGiaTri()
        {
            var controller = new VaccineController();

            var result = controller.DanhSachGoiTiem(2) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.ViewBag.Page);
            Assert.AreEqual(12, result.ViewBag.PageSize);
        }

        // ======================================================
        // 3) CHI TIẾT GÓI – ID KHÔNG TỒN TẠI TRẢ VỀ ERROR
        // ======================================================
        [TestMethod]
        public void ChiTietGoiTiem_IdSai_TraViewError()
        {
            var controller = new VaccineController();

            var result = controller.ChiTietGoiTiem(99999) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Error", result.ViewName);
        }

        // ======================================================
        // 4) DANH SÁCH VACCINE – MODEL LÀ LIST<Vaccine>
        // ======================================================
        [TestMethod]
        public void DanhSachVaccine_Trang1_ModelLaListVaccine()
        {
            var controller = new VaccineController();

            var result = controller.DanhSachVaccine(1, "", null, null) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(List<Vaccine>));
        }

        // ======================================================
        // 5) DANH SÁCH VACCINE – LƯU ĐÚNG FILTER
        // ======================================================
        [TestMethod]
        public void DanhSachVaccine_LocTheoTuKhoa_LuuDungKeyword()
        {
            var controller = new VaccineController();

            var result = controller.DanhSachVaccine(1, "abc", null, null) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("abc", result.ViewBag.CurrentKeyword);
        }

        // ======================================================
        // 6) SEARCH GÓI TIÊM – TRẢ PARTIALVIEW
        // ======================================================
        [TestMethod]
        public void SearchGoiTiem_CoTuKhoa_TraPartialView()
        {
            var controller = new VaccineController();

            var result = controller.SearchGoiTiem("a") as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_DanhSachGoiTiemTable", result.ViewName);
        }

        // ======================================================
        // 7) SEARCH GÓI TIÊM – RỖNG → LẤY TRANG ĐẦU TIÊN
        // ======================================================
        [TestMethod]
        public void SearchGoiTiem_TuKhoaRong_TraPartialView()
        {
            var controller = new VaccineController();

            var result = controller.SearchGoiTiem("") as PartialViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("_DanhSachGoiTiemTable", result.ViewName);
        }

        // ======================================================
        // 8) CREATE GOI TIÊM GET – MODEL KHÔNG NULL
        // ======================================================
        [TestMethod]
        public void CreateGoiTiem_Get_TraVeViewVaModel()
        {
            var controller = new VaccineController();

            var result = controller.CreateGoiTiem() as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(GoiVaccineManageModel));
        }

        // ======================================================
        // 9) CREATE GOI TIÊM POST – MODEL STATE LỖI → TRẢ VIEW
        // ======================================================
        [TestMethod]
        public void CreateGoiTiem_Post_LoiValidation_TraView()
        {
            var controller = new VaccineController();

            var model = new GoiVaccineManageModel { TenGoi = "", Gia = 0 };
            controller.ModelState.AddModelError("err", "fake");

            var result = controller.CreateGoiTiem(model) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreSame(model, result.Model);
        }

        // ======================================================
        // 10) EDIT GOI TIÊM – ID SAI → ERROR
        // ======================================================
        [TestMethod]
        public void EditGoiTiem_IdSai_TraError()
        {
            var controller = new VaccineController();

            var result = controller.EditGoiTiem(99999) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Error", result.ViewName);
        }

        // ======================================================
        // 11) DELETE GOI TIÊM – TRẢ REDIRECT
        // ======================================================
        [TestMethod]
        public void DeleteGoiTiem_TraRedirect()
        {
            var controller = new VaccineController();

            var result = controller.DeleteGoiTiem(1) as RedirectToRouteResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("DanhSachGoiTiem", result.RouteValues["action"]);
        }

        // ======================================================
        // 12) CHI TIẾT VACCINE – ID RỖNG → LỖI
        // ======================================================
        [TestMethod]
        public void ChiTietVaccine_IdRong_TraViewError()
        {
            var controller = new VaccineController();

            var result = controller.ChiTietVaccine("") as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Error", result.ViewName);
        }

        // ======================================================
        // FAIL DEMO 1 — ĐÒI MODEL PHẢI RỖNG (THỰC TẾ KHÔNG)
        // ======================================================
        [TestMethod]
        public void DanhSachGoiTiem_ModelPhaiLaNull_DeMoFail()
        {
            var controller = new VaccineController();
            var result = controller.DanhSachGoiTiem(1) as ViewResult;

            Assert.IsNull(result.Model, "DEMO FAIL: Model thực tế không bao giờ null.");
        }

        // ======================================================
        // FAIL DEMO 2 — ĐÒI TỔNG GÓI PHẢI 1000 (KHÔNG BAO GIỜ CÓ)
        // ======================================================
        [TestMethod]
        public void DanhSachGoiTiem_TongSoGoiPhaiBang1000_DeMoFail()
        {
            var controller = new VaccineController();
            var result = controller.DanhSachGoiTiem(1) as ViewResult;

            int total = result.ViewBag.TotalCount;
            Assert.AreEqual(1000, total, "DEMO FAIL: tổng gói vaccine không phải 1000.");
        }

        // ======================================================
        // FAIL DEMO 3 — EDIT GOI TIÊM PHẢI TRẢ JSON?! (KHÔNG BAO GIỜ)
        // ======================================================
        [TestMethod]
        public void EditGoiTiem_PhaiTraJson_DeMoFail()
        {
            var controller = new VaccineController();
            var result = controller.EditGoiTiem(1);

            Assert.IsInstanceOfType(result, typeof(JsonResult),
                "DEMO FAIL: Action EditGoiTiem chưa bao giờ trả JSON.");
        }
    }
}
