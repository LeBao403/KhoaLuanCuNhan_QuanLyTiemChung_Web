using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Linq;
using Rotativa;

namespace QLTiemChung_Web.Areas.Staff.Controllers
{
    public class ThuNganController : BaseStaffController
    {
        private readonly TiemChungDB dbTiemChung = new TiemChungDB();
        private readonly HoaDonDB dbHoaDon = new HoaDonDB();
        private const int PageSize = 10;

        // GET: Staff/ThuNgan/Index
        [HttpGet]
        public ActionResult Index(HoaDonFilterModel filter = null, int page = 1)
        {
            // =========================================================================
            // PHẦN 1: LẤY THÔNG TIN HEADER DASHBOARD (NHÂN VIÊN - QUẦY - CƠ SỞ)
            // =========================================================================
            try
            {
                string maNV = Session["MaNV"] as string;
                string tenNhanVien = Session["HoTen"] as string;

                int maCoSo = 0;
                if (Session["MaCoSo"] != null) int.TryParse(Session["MaCoSo"].ToString(), out maCoSo);

                int? maPhong = Session["MaPhong"] as int?;

                // Giá trị mặc định
                string tenCoSo = "Chưa xác định";
                string diaChiCoSo = "";
                string tenPhong = "Quầy Thu Ngân"; // Mặc định nếu chưa phân phòng

                // Query DB (ADO.NET thuần để lấy tên từ ID trong Session)
                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();

                    // 1. Lấy tên Cơ sở & Địa chỉ
                    string sqlCoSo = "SELECT TenCoSo, DiaChi FROM COSOTIEM WHERE MaCoSo = @MaCoSo";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(sqlCoSo, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                tenCoSo = dr["TenCoSo"].ToString();
                                diaChiCoSo = dr["DiaChi"].ToString();
                            }
                        }
                    }

                    // 2. Lấy tên Phòng (Nếu có ID)
                    if (maPhong.HasValue)
                    {
                        string sqlPhong = "SELECT TenPhong FROM PHONG WHERE MaPhong = @MaPhong";
                        using (var cmd = new System.Data.SqlClient.SqlCommand(sqlPhong, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaPhong", maPhong.Value);
                            using (var dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    tenPhong = dr["TenPhong"].ToString();
                                }
                            }
                        }
                    }
                }

                // Đẩy ra ViewBag để View hiển thị lên Dashboard Card
                ViewBag.MaNhanVien = maNV;
                ViewBag.TenNhanVien = tenNhanVien;
                ViewBag.TenCoSo = tenCoSo;
                ViewBag.DiaChiCoSo = diaChiCoSo;
                ViewBag.TenPhong = tenPhong;
            }
            catch (Exception ex)
            {
                // Fallback để không lỗi trang nếu DB kết nối kém
                ViewBag.TenNhanVien = Session["HoTen"] as string;
                ViewBag.TenPhong = "Quầy Thu Ngân";
                System.Diagnostics.Debug.WriteLine("Lỗi Header Thu Ngan: " + ex.Message);
            }

            // =========================================================================
            // PHẦN 2: XỬ LÝ LỌC VÀ PHÂN TRANG DANH SÁCH HÓA ĐƠN
            // =========================================================================

            // 1. Khởi tạo và xử lý giá trị mặc định cho Filter
            if (filter == null)
            {
                filter = new HoaDonFilterModel();
            }

            // Đảm bảo NgayBatDau (NgayDangKy) có giá trị
            if (filter.NgayDangKy == null)
            {
                filter.NgayDangKy = DateTime.Today;
            }

            // Lấy NgayKetThuc từ request (hoặc gán mặc định là hôm nay)
            // NgayKetThuc được truyền dưới dạng biến độc lập trong View khi dùng Live Search
            if (Request["NgayKetThuc"] != null && DateTime.TryParse(Request["NgayKetThuc"], out DateTime endDay))
            {
                filter.NgayKetThuc = endDay;
            }
            else if (filter.NgayKetThuc == null)
            {
                filter.NgayKetThuc = DateTime.Today;
            }

            // Đảm bảo các giá trị phân trang và filter được set cho ViewBag
            ViewBag.CurrentFilter = filter;
            ViewBag.Page = page;
            ViewBag.PageSize = PageSize;
            ViewBag.TotalCount = 0; // Mặc định

            List<HoaDonIndexViewModel> dsHoaDon = new List<HoaDonIndexViewModel>();

            try
            {
                // Gọi hàm DB tìm kiếm
                var allItems = dbHoaDon.SearchHoaDonChoThanhToan(filter);
                int totalCount = allItems.Count;

                // Phân trang (Skip/Take)
                dsHoaDon = allItems.Skip((page - 1) * PageSize).Take(PageSize).ToList();

                ViewBag.TotalCount = totalCount;
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi khi tải danh sách hóa đơn: " + ex.Message;
                // dsHoaDon là list rỗng
            }

            // === QUAN TRỌNG: AJAX RESPONSE cho Live Search/Phân trang ===
            if (Request.IsAjaxRequest())
            {
                // Chỉ trả về Partial View khi là AJAX để không load lại cả trang
                return PartialView("_HoaDonListPartial", dsHoaDon);
            }

            // Trả về View chính (lần load đầu tiên)
            return View(dsHoaDon);
        }

        // --- ACTION 1: XEM CHI TIẾT THANH TOÁN (Detail/MaPhieuDK) ---
        [HttpGet]
        public ActionResult ChiTietThanhToan(int id) // id là MaPhieuDK
        {
            try
            {
                // Gọi hàm DB để lấy chi tiết thanh toán cho MaPhieuDK này
                var detailModel = dbHoaDon.GetChiTietThanhToanByMaPDK(id);

                if (detailModel == null)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy chi tiết thanh toán cho Phiếu ĐK #{id}.";
                    return RedirectToAction("Index");
                }

                return View(detailModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi tải chi tiết thanh toán: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        // --- ACTION 2: XÁC NHẬN THU TIỀN (AJAX POST) ---
        // Dùng AJAX POST để tránh reload trang và dễ dàng cập nhật trạng thái
        [HttpPost]
        public JsonResult ConfirmPayment(int maPhieuDK, string hinhThucTT)
        {
            if (string.IsNullOrEmpty(hinhThucTT))
            {
                return Json(new { success = false, message = "Vui lòng chọn hình thức thanh toán." });
            }

            try
            {
                // Gọi hàm DB để cập nhật trạng thái thanh toán cho tất cả các giao dịch (HĐ/PDG) chưa TT
                bool result = dbHoaDon.XacNhanThanhToanVaTruKho_PhieuDK(maPhieuDK, hinhThucTT);

                if (result)
                {
                    return Json(new { success = true, message = $"Đã xác nhận thu tiền thành công cho Phiếu ĐK #{maPhieuDK}." });
                }
                else
                {
                    return Json(new { success = false, message = $"Không thể xác nhận thu tiền cho Phiếu ĐK #{maPhieuDK}. Có thể không có khoản nợ nào." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống khi cập nhật: " + ex.Message });
            }
        }


        // (MỚI) ACTION ĐỂ XEM TRANG IN (HTML)
        [HttpGet]
        public ActionResult HoaDonPDF(int id) // id giờ là MaPhieuDK
        {
            var model = dbHoaDon.GetHoaDonForPrint(id); // Gọi hàm mới
            if (model == null) return HttpNotFound();

            return View(model);
        }

        [HttpGet]
        public ActionResult InHoaDon(int id)
        {
            // 1. Lấy dữ liệu từ DB
            var model = dbHoaDon.GetHoaDonForPrint(id);

            if (model == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy hóa đơn.";
                return RedirectToAction("Index");
            }

            // 2. [QUAN TRỌNG] LẤY TÊN NHÂN VIÊN TỪ SESSION GÁN VÀO MODEL
            // Kiểm tra nếu có Session nhân viên thì lấy, không thì để trống
            if (Session["UserType"] != null && Session["UserType"].ToString() == "Employee")
            {
                model.TenNhanVien = Session["HoTen"] as string;
                model.MaNhanVien = Session["MaNV"] as string;
            }
            else
            {
                model.TenNhanVien = "Hệ thống tự động"; // Trường hợp Admin hoặc chạy ngầm
            }

            // 3. Xuất file PDF
            return new ViewAsPdf("HoaDonPDF", model)
            {
                FileName = $"HoaDon_VNVC_{id}.pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait,

                // Cấu hình để Rotativa giữ session (đề phòng view cần authen)
                FormsAuthenticationCookieName = System.Web.Security.FormsAuthentication.FormsCookieName,
                Cookies = Request.Cookies.AllKeys.ToDictionary(k => k, k => Request.Cookies[k].Value)
            };
        }
    }
}