// File: ~/Controllers/HoaDonController.cs
using System.Web.Mvc;
using QLTiemChung_Web.DBContext;

namespace QLTiemChung_Web.Controllers
{
    public class HoaDonController : Controller
    {
        private readonly HoaDonDB dbHoaDon = new HoaDonDB();

        // Action này dùng để Rotativa gọi vào -> Render ra View PDF mẫu có sẵn
        public ActionResult InHoaDonPDF(int id)
        {
            // 1. Lấy dữ liệu từ hàm DB bạn đã viết
            var model = dbHoaDon.GetHoaDonForPrint(id);

            if (model == null)
            {
                return Content("Không tìm thấy dữ liệu hóa đơn.");
            }

            // 2. Trả về View có sẵn trong Area Staff
            // Lưu ý: Phải dùng đường dẫn tuyệt đối (~)
            return View("~/Areas/Staff/Views/ThuNgan/HoaDonPDF.cshtml", model);
        }
    }
}