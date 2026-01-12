using QLTiemChung_Web.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLTiemChung_Web.Models;
using System.Web.Configuration;
using System.Web.Script.Serialization;

namespace QLTiemChung_Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly VaccineDB vcdb = new VaccineDB();
        private readonly CoSoTiemDB dbCoSoTiem = new CoSoTiemDB();
        public ActionResult Index()
        {


            var topVaccines = vcdb.GetTopSellingVaccines();
            ViewBag.TopVaccines = topVaccines;

            // 2. Lấy các gói vắc xin đặc biệt (Mã 1, 2, 30)
            var maGoiCanLay = new List<int> { 1, 2, 30 };
            var danhSachGoiDacBiet = vcdb.GetGoiVaccineDacBiet(maGoiCanLay); 

            ViewBag.CacGoiDacBiet = danhSachGoiDacBiet;

            return View();

        }

        // Trong HomeController.cs
        public ActionResult About()
        {
            // 1. Lấy dữ liệu cơ sở từ DB
            var coSoList = dbCoSoTiem.GetAll();

            // 2. Serialize dữ liệu cho JavaScript
            var jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            ViewBag.CoSoJson = jsSerializer.Serialize(coSoList);

            // 3. (QUAN TRỌNG) Đặt API Key của bạn vào đây
            ViewBag.GoogleMapsApiKey = WebConfigurationManager.AppSettings["GoogleMapsApiKey"];

            // Các Viewbag khác (nếu có)
            // ViewBag.TopVaccines = ...

            return View();
        }


        public ActionResult DanhSachCoSo()
        {
            try
            {
                // 1. Lấy dữ liệu cơ sở từ DB (Hàm đã được sửa để trả về List<CoSoTiem>)
                var coSoList = dbCoSoTiem.GetAll();

                ViewBag.TinhThanhPhoList = dbCoSoTiem.GetAllUniqueTinhThanhPho();

                // 2. Serialize dữ liệu cho JavaScript
                var jsSerializer = new JavaScriptSerializer();
                ViewBag.CoSoJson = jsSerializer.Serialize(coSoList);

                // 3. Đọc API Key
                ViewBag.GoogleMapsApiKey = WebConfigurationManager.AppSettings["GoogleMapsApiKey"];

                // 4. Trả dữ liệu về View dưới dạng Model (List<CoSoTiem>)
                return View(coSoList);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi khi tải dữ liệu bản đồ: " + ex.Message;
                ViewBag.CoSoJson = "[]";
                ViewBag.GoogleMapsApiKey = WebConfigurationManager.AppSettings["GoogleMapsApiKey"];

                // (SỬA) Trả về list rỗng của kiểu CoSoTiem
                return View(new List<CoSoTiem>());
            }
        }

        // (Thêm vào HomeController.cs)

        [HttpGet]
        public ActionResult SearchCoSoAjax(string q, string tinhThanhPho)
        {
            try
            {
                // 1. TRIM ngay lập tức
                string trimmedQ = q?.Trim() ?? "";
                string trimmedProvince = tinhThanhPho?.Trim() ?? ""; // Đảm bảo trim C#

                // 2. Chạy hàm DB
                var searchResults = dbCoSoTiem.SearchCoSoTiem(trimmedQ, trimmedProvince);

                // Trả về Partial View để Render lại danh sách
                return PartialView("_CoSoCardList", searchResults);
            }
            catch (Exception)
            {
                return Content("<p class='text-danger text-center'>Lỗi khi tải dữ liệu cơ sở tiêm chủng.</p>");
            }
        }
        public ActionResult TinTuc()
        {
            ViewBag.Title = "Tin tức tiêm chủng";
            return View();
        }

        public ActionResult LienHe()
        {
            ViewBag.Title = "Liên hệ VNVC";
            return View();
        }
    }
}