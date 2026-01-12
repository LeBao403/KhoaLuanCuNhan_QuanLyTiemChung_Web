using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QLTiemChung_Web.Controllers
{
    public class VaccineController : Controller
    {
        private readonly VaccineDB db = new VaccineDB();
        private const int PageSize = 12;


        // Trong Controllers/VaccineController.cs

        public ActionResult DanhSachVaccine(int page = 1, VaccineFilterModel filter = null)
        {
            if (filter == null) filter = new VaccineFilterModel();

            ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
            ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();
            ViewBag.CurrentFilter = filter;
            ViewBag.Page = page;

            try
            {
                var allItems = db.SearchVaccines(filter);
                int totalCount = allItems.Count;
                var dsVaccine = allItems.Skip((page - 1) * PageSize).Take(PageSize).ToList();

                ViewBag.PageSize = PageSize;
                ViewBag.TotalCount = totalCount;

                // Trả về View Views/Vaccine/DanhSachVaccine.cshtml
                return View(dsVaccine);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi khi tải danh sách vaccine: " + ex.Message;
                return View(new List<Vaccine>());
            }
        }

        [HttpGet]
        public ActionResult SearchVaccineAjax(VaccineFilterModel filter)
        {
            // Cần đảm bảo Keyword, MaLoai, MaNSX, GiaTu, GiaDen được binding đúng
            // Nếu không có keyword, ta không cần hiển thị gì (hoặc có thể hiển thị trang 1, tùy logic)

            // Nếu không có Keyword nhưng có lọc, chúng ta vẫn trả về kết quả
            if (filter == null) return PartialView("_VaccineCardList", new List<Vaccine>());

            try
            {
                // 1. Lấy TẤT CẢ items đã lọc/tìm kiếm (không Skip/Take)
                var searchResults = db.SearchVaccines(filter);

                // 2. Trả về Partial View chứa các card
                return PartialView("_VaccineCardList", searchResults);
            }
            catch (Exception)
            {
                return Content("<p class='text-danger text-center'>Lỗi khi tìm kiếm vaccine.</p>");
            }
        }
        public ActionResult ChiTietVaccine(string id)
        {
            Vaccine vaccine = db.GetVaccineById(id);
            if (vaccine == null) return HttpNotFound();
            return View(vaccine);
        }









        // GET: /GoiVaccine/Index (Danh sách gói cho khách hàng)
        public ActionResult DanhSachGoiVaccine(int page = 1, string keyword = "", decimal? giaTu = null, decimal? giaDen = null)
        {
            var filter = new GoiVaccineFilterModel { Keyword = keyword, GiaTu = giaTu, GiaDen = giaDen };
            ViewBag.CurrentFilter = filter;
            ViewBag.Page = page;

            try
            {
                var allItems = db.SearchDanhSachGoiTiem(filter.Keyword);

                if (filter.GiaTu.HasValue && filter.GiaTu > 0)
                {
                    allItems = allItems.Where(g => g.Gia >= filter.GiaTu.Value).ToList();
                }
                if (filter.GiaDen.HasValue && filter.GiaDen > 0)
                {
                    allItems = allItems.Where(g => g.Gia <= filter.GiaDen.Value).ToList();
                }

                int totalCount = allItems.Count;
                var dsGoi = allItems.Skip((page - 1) * PageSize).Take(PageSize).ToList();

                ViewBag.PageSize = PageSize;
                ViewBag.TotalCount = totalCount;

                // Trả về View Views/Vaccine/DanhSachGoiVaccine.cshtml
                return View(dsGoi);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi khi tải danh sách gói vaccine: " + ex.Message;
                return View(new List<GoiVaccine>());
            }
        }

        [HttpGet]
        public ActionResult SearchGoiVaccineAjax(GoiVaccineFilterModel filter)
        {
            // Chức năng này xử lý Live Search cho Keyword và Slider
            if (filter == null) return PartialView("_GoiVaccineCardList", new List<GoiVaccine>());

            try
            {
                // Sử dụng hàm DB đã sửa để tìm kiếm theo Keyword, GiaTu, GiaDen
                var searchResults = db.SearchDanhSachGoiTiem(filter.Keyword, filter.GiaTu, filter.GiaDen);

                // Trả về Partial View chứa các card
                return PartialView("_GoiVaccineCardList", searchResults);
            }
            catch (Exception)
            {
                return Content("<p class='text-danger text-center'>Đã xảy ra lỗi khi tìm kiếm gói vaccine.</p>");
            }
        }

        // GET: /GoiVaccine/ChiTiet (Chi tiết gói cho khách hàng)
        public ActionResult ChiTietGoiVaccine(int id)
        {
            // Tái sử dụng logic lấy danh sách gói để tìm gói cụ thể
            GoiVaccine goi = db.GetDanhSachGoiTiem().FirstOrDefault(g => g.MaGoi == id);

            if (goi == null) return HttpNotFound();

            return View(goi);
        }
    }
}