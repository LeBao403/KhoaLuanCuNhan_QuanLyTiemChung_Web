using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Admin.Controllers
{
    [Authorize]
    public class HoaDonController : Controller
    {
        private readonly HoaDonDB dbHoaDon = new HoaDonDB();
        private readonly CoSoTiemDB dbCoSoTiem = new CoSoTiemDB();

        [HttpGet]
        public ActionResult Index(
            DateTime? fromDate,
            DateTime? toDate,
            int? maCoSo,
            string trangThaiTT,
            string keyword,
            int page = 1,
            int pageSize = 10)
        {
            // 1. Lấy tất cả hoá đơn theo filter
            var all = dbHoaDon.SearchHoaDonAdmin(fromDate, toDate, maCoSo, trangThaiTT, keyword);

            // 2. Sắp xếp + phân trang
            int total = all.Count;

            var paged = all
                .OrderByDescending(x => x.NgayThanhToan ?? DateTime.MinValue)
                .ThenByDescending(x => x.MaHD)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // 3. Chuẩn bị dropdown Cơ sở
            var coSoDbList = dbCoSoTiem.GetAll();
            var coSoList = coSoDbList
                .Select(cs => new SelectListItem
                {
                    Value = cs.MaCoSo.ToString(),
                    Text = cs.TenCoSo,
                    Selected = maCoSo.HasValue && cs.MaCoSo == maCoSo.Value
                })
                .ToList();

            // Thêm option "Tất cả"
            coSoList.Insert(0, new SelectListItem
            {
                Value = "",
                Text = "-- Tất cả cơ sở --",
                Selected = !maCoSo.HasValue
            });

            // 4. Dropdown trạng thái
            var trangThaiList = new[]
            {
                new SelectListItem { Text = "Tất cả", Value = "", Selected = string.IsNullOrEmpty(trangThaiTT) },
                new SelectListItem { Text = "Đã thanh toán", Value = "Đã thanh toán", Selected = trangThaiTT == "Đã thanh toán" },
                new SelectListItem { Text = "Chưa thanh toán", Value = "Chưa thanh toán", Selected = trangThaiTT == "Chưa thanh toán" }
            }.ToList();

            // 5. Gói vào ViewModel
            var vm = new HoaDonAdminIndexViewModel
            {
                Items = paged,
                Filter = new HoaDonAdminFilterModel
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    MaCoSo = maCoSo,
                    TrangThaiThanhToan = trangThaiTT,
                    Keyword = keyword
                },
                Paging = new PagingInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalItems = total
                },
                CoSoList = coSoList,
                TrangThaiList = trangThaiList
            };

            return View(vm);
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var model = dbHoaDon.GetHoaDonAdminDetail(id);
            if (model == null) return HttpNotFound("Không tìm thấy hóa đơn.");

            return View(model);
        }
    }
}
