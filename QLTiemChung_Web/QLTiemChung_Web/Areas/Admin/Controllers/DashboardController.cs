// Trong file: Areas/Admin/Controllers/DashboardController.cs

using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Admin.Controllers
{
    public class DashboardController : BaseAdminController
    {
        private readonly HoaDonDB db = new HoaDonDB();
        private readonly CoSoTiemDB dbCoSo = new CoSoTiemDB();

        // GET: Admin/Dashboard
        public ActionResult Index()
        {
            // 1. PHÂN QUYỀN CƠ SỞ
            int userRole = 0;
            int userCoSo = 0;

            if (Session["MaChucVu"] != null) userRole = (int)Session["MaChucVu"];
            if (Session["MaCoSo"] != null) userCoSo = (int)Session["MaCoSo"];

            var allCoSo = dbCoSo.GetAll(); // Lấy list cơ sở để đổ vào Dropdown

            // Logic hiển thị Dropdown
            if (userRole == 1 || userRole == 20) // Admin, Tổng GĐ
            {
                ViewBag.IsAdmin = true;
                // Dropdown có option "Tất cả" (Value = 0)
                var listItems = new List<SelectListItem> { new SelectListItem { Text = "-- Toàn hệ thống --", Value = "0" } };
                listItems.AddRange(allCoSo.Select(c => new SelectListItem { Text = c.TenCoSo, Value = c.MaCoSo.ToString() }));
                ViewBag.ListCoSo = listItems;
                ViewBag.SelectedCoSo = 0;
            }
            else // Quản lý cơ sở (3)
            {
                ViewBag.IsAdmin = false;
                // Dropdown chỉ có 1 option là cơ sở của họ (và bị disable ở View)
                var myCoSo = allCoSo.FirstOrDefault(c => c.MaCoSo == userCoSo);
                ViewBag.ListCoSo = new List<SelectListItem> {
                    new SelectListItem { Text = myCoSo?.TenCoSo ?? "Cơ sở của bạn", Value = userCoSo.ToString() }
                };
                ViewBag.SelectedCoSo = userCoSo;
            }

            return View();
        }

        // API LẤY DỮ LIỆU (Ajax gọi vào đây)
        [HttpPost]
        public JsonResult GetDashboardData(DateTime from, DateTime to, int maCoSo, string viewType)
        {
            try
            {
                // đọc session an toàn
                var roleObj = Session["MaChucVu"];
                var coSoObj = Session["MaCoSo"];

                if (roleObj == null || Convert.ToInt32(roleObj) == 0)
                {
                    return Json(new { success = false, message = "Unauthorized: user role missing." });
                }

                int userRole = Convert.ToInt32(roleObj);
                int userCoSo = (coSoObj != null) ? Convert.ToInt32(coSoObj) : 0;

                // Nếu không phải Admin, bắt buộc phải có MaCoSo
                if (userRole != 1 && userRole != 20)
                {
                    if (userCoSo == 0)
                        return Json(new { success = false, message = "Tài khoản chưa được gán cơ sở." });

                    maCoSo = userCoSo;
                }

                // Gọi DB và bảo vệ trường hợp trả về null
                var data = db.GetDashboardStatistics(from, to, maCoSo, viewType) ?? new DashboardViewModel();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalRevenue = data.TongDoanhThu.ToString("N0"),
                        revenueLe = data.DoanhThuLe.ToString("N0"),
                        countLe = data.SoLuongLe.ToString("N0"),
                        revenueGoi = data.DoanhThuGoi.ToString("N0"),
                        countGoi = data.SoLuongGoi.ToString("N0"),
                        totalInjections = data.TongMuiTiem.ToString("N0"),
                        totalImport = data.SoPhieuNhap.ToString("N0"),
                        totalExport = data.SoPhieuXuat.ToString("N0"),
                        chartLabels = data.ChartLabels,
                        chartValues = data.ChartValues
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}