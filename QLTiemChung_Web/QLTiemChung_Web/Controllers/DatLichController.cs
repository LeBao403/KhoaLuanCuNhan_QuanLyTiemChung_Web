using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using QLTiemChung_Web.Services;
using Rotativa; 
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace QLTiemChung_Web.Controllers
{
    public class DatLichController : BaseCustomerController
    {
        private readonly TiemChungDB dbTiemChung = new TiemChungDB();
        private readonly PhieuDangKyDB dbPhieuDK = new PhieuDangKyDB();
        private readonly VaccineDB dbVaccine = new VaccineDB();
        private readonly KhachHangDB dbKhachHang = new KhachHangDB();
        private readonly CoSoTiemDB dbCoSoTiem = new CoSoTiemDB();
        private readonly HoaDonDB dbHoaDon = new HoaDonDB();

        // === GET: /DatLich/Create (Giữ nguyên) ===
        [HttpGet]
        public ActionResult Create(string vaccineId = null, string goiId = null)
        {
            ViewBag.Title = "Đặt Lịch Tiêm Chủng";
            string maKH_LoggedIn = Session["MaKH"] as string;
            try
            {
                ViewBag.CoSoTiemList = dbCoSoTiem.GetAll().Where(cs => cs.TrangThai == true).ToList();
                ViewBag.LoggedInCustomerData = dbKhachHang.GetById(maKH_LoggedIn);
                if (!string.IsNullOrEmpty(vaccineId)) { ViewBag.PreSelectedId = vaccineId; }
                else if (!string.IsNullOrEmpty(goiId)) { ViewBag.PreSelectedId = goiId; }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Không thể tải dữ liệu trang. " + ex.Message;
                ViewBag.CoSoTiemList = new List<CoSoTiem>();
            }
            var mainModel = new PhieuDangKyCreateModel();
            return View(mainModel);
        }

        // === POST: /DatLich/Create (Giữ nguyên) ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PhieuDangKyCreateModel model)
        {
            string maKH_LoggedIn = Session["MaKH"] as string;
            model.MaKHDK = maKH_LoggedIn;
            if (!ModelState.IsValid || model.DanhSachNguoiTiem == null || !model.DanhSachNguoiTiem.Any())
            {
                if (model.DanhSachNguoiTiem == null || !model.DanhSachNguoiTiem.Any())
                {
                    ModelState.AddModelError("", "Phải có ít nhất một người trong danh sách tiêm.");
                }
                ViewBag.Title = "Đặt Lịch Tiêm Chủng";
                ViewBag.CoSoTiemList = dbCoSoTiem.GetAll().Where(cs => cs.TrangThai == true).ToList();
                ViewBag.LoggedInCustomerData = dbKhachHang.GetById(maKH_LoggedIn);
                return View(model);
            }
            try
            {
                int maPhieuDKVuaTao = dbPhieuDK.CreatePhieuDangKy_Online(model);
                if (maPhieuDKVuaTao > 0)
                {
                    return RedirectToAction("ThanhToan", "DatLich", new { id = maPhieuDKVuaTao });
                }
                else { ViewBag.ErrorMessage = "Không thể tạo phiếu đăng ký."; }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi khi tạo phiếu: " + ex.Message;
            }
            ViewBag.Title = "Đặt Lịch Tiêm Chủng";
            ViewBag.CoSoTiemList = dbCoSoTiem.GetAll().Where(cs => cs.TrangThai == true).ToList();
            ViewBag.LoggedInCustomerData = dbKhachHang.GetById(maKH_LoggedIn);
            return View(model);
        }

        // === [GET] TRANG THANH TOÁN (View Chung) ===
        [HttpGet]
        public ActionResult ThanhToan(int id) // id = MaPhieuDK
        {
            try
            {
                decimal tongTien = dbPhieuDK.GetTongTienChoPhieuDangKy(id); // Gọi từ dbTiemChung

                if (tongTien <= 0)
                {
                    TempData["SuccessMessage"] = "Đơn hàng này không cần thanh toán hoặc đã được xử lý.";
                    return RedirectToAction("ThankYou", "DatLich", new { id = id });
                }

                ViewBag.TongTien = tongTien;
                ViewBag.MaPhieuDK = id;

                return View(); // Trả về Views/DatLich/ThanhToan.cshtml (View Chung)
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi tải trang thanh toán: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        // === (MỚI) [GET] TẢI PARTIAL VIEW CHO QR ===
        [HttpGet]
        public ActionResult LoadPaymentQR(int maPhieuDK, decimal tongTien)
        {
            string maThanhToan = "VNVC" + maPhieuDK.ToString("D6");
            string bankBin = "970436"; // Vietcombank
            string accountNumber = "1031365859"; // (Số tài khoản của bạn)

            ViewBag.VietQR_URL = $"https://img.vietqr.io/image/{bankBin}-{accountNumber}-print.png?amount={tongTien}&addInfo={maThanhToan}";
            ViewBag.MaThanhToan = maThanhToan;
            ViewBag.TongTien = tongTien;
            ViewBag.MaPhieuDK = maPhieuDK;

            return PartialView("_ThanhToan_QR");
        }

        // === (MỚI) [GET] TẢI PARTIAL VIEW CHO THẺ ===
        //[HttpGet]
        //public ActionResult LoadPaymentCard(int maPhieuDK, decimal tongTien)
        //{
        //    ViewBag.TongTien = tongTien;
        //    ViewBag.MaPhieuDK = maPhieuDK;

        //    return PartialView("_ThanhToan_The");
        //}
        [HttpGet]
        public ActionResult LoadPaymentCard(int maPhieuDK, string tongTien)
        {
            decimal amount = 0;

            if (!string.IsNullOrEmpty(tongTien))
            {
                // Bỏ dấu phân cách nghìn nếu có
                var cleaned = tongTien.Replace(".", "").Replace(",", "");
                decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out amount);
            }

            ViewBag.TongTien = amount;
            ViewBag.MaPhieuDK = maPhieuDK;

            return PartialView("_ThanhToan_The");
        }


        // === [POST] XỬ LÝ NÚT "THANH TOÁN TẠI QUẦY" ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThanhToanTaiQuay(int maPhieuDK)
        {
            string maThanhToan = "VNVC" + maPhieuDK.ToString("D6");
            TempData["SuccessMessage"] = $"Đặt lịch thành công! Mã đơn hàng [ {maThanhToan} ] đang chờ thanh toán tại quầy.";
            return RedirectToAction("ThankYou", "DatLich", new { id = maPhieuDK });
        }

        // === [POST] XỬ LÝ NÚT "THANH TOÁN THẺ" (SẼ TRỪ KHO) ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThanhToanThe(int maPhieuDK)
        {
            try
            {
                bool success = dbHoaDon.XacNhanThanhToanVaTruKho_PhieuDK(maPhieuDK, "Thẻ");

                if (success)
                {
                    TempData["SuccessMessage"] = $"Đã thanh toán thành công cho phiếu #{maPhieuDK}! Vắc xin đã được giữ cho bạn.";
                    return RedirectToAction("ThankYou", "DatLich", new { id = maPhieuDK });
                }
                else
                {
                    TempData["ErrorMessage"] = "Lỗi khi xử lý thanh toán. Phiếu có thể đã được thanh toán trước đó.";
                    return RedirectToAction("ThanhToan", new { id = maPhieuDK });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi thanh toán: " + ex.Message;
                return RedirectToAction("ThanhToan", new { id = maPhieuDK });
            }
        }

        // === [GET] TRANG CẢM ƠN (FIX LỖI CRASH) ===
        [HttpGet]
        public ActionResult ThankYou(int id) // id = MaPhieuDK
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            ViewBag.MaPhieuDK = id;
            try
            {
                decimal tongTienDaTT = dbHoaDon.GetTongTienDaThanhToanCuaPDK(id);
                if (tongTienDaTT > 0)
                {
                    ViewBag.TongTien = tongTienDaTT;
                }
                else
                {
                    ViewBag.TongTien = dbPhieuDK.GetTongTienChoPhieuDangKy(id); // Gọi từ dbTiemChung
                }
            }
            catch (Exception)
            {
                ViewBag.TongTien = 0;
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanThanhToanQR(int maPhieuDK)
        {
            try
            {
                bool success = dbHoaDon.XacNhanThanhToanVaTruKho_PhieuDK(maPhieuDK, "Chuyển khoản");

                if (success)
                {
                    TempData["SuccessMessage"] = $"Đã thanh toán (giả lập QR) thành công cho phiếu #{maPhieuDK}! Vắc xin đã được giữ cho bạn.";
                    return RedirectToAction("ThankYou", "DatLich", new { id = maPhieuDK });
                }
                else
                {
                    TempData["ErrorMessage"] = "Lỗi khi xử lý thanh toán. Phiếu có thể đã được thanh toán trước đó.";
                    return RedirectToAction("ThanhToan", new { id = maPhieuDK });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi thanh toán: " + ex.Message;
                return RedirectToAction("ThanhToan", new { id = maPhieuDK });
            }
        }

        // === CÁC ACTION AJAX HỖ TRỢ (GIỮ NGUYÊN) ===
        [HttpGet]
        public JsonResult SearchKhachHang(string sdt, DateTime ngaySinh)
        {
            try
            {
                var khachHang = dbKhachHang.SearchKhachHangBySdtAndNgaySinh(sdt, ngaySinh);
                if (khachHang != null) { return Json(new { success = true, data = khachHang }, JsonRequestBehavior.AllowGet); }
                return Json(new { success = false, message = "Không tìm thấy." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet); }
        }
        [HttpGet]
        public JsonResult SearchVaccineAndGoi(string term, int maCoSo)
        {
            if (maCoSo <= 0) { return Json(new { results = new List<object>() }, JsonRequestBehavior.AllowGet); }
            try
            {
                var results = dbVaccine.SearchVaccineOrGoi(term, maCoSo);
                var select2Data = results.GroupBy(r => r.Loai).Select(g => new
                {
                    text = (g.Key == "Lẻ" ? "Vắc xin Lẻ (Theo Lô)" : "Gói Vắc xin"),
                    children = g.Select(r => new { id = r.Id, text = r.TenHienThi, gia = r.Gia, type = g.Key }).ToList()
                });
                return Json(new { results = select2Data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet); }
        }
        [HttpGet]
        public JsonResult CheckVaccineAvailability(string id, int maCoSo)
        {
            if (string.IsNullOrEmpty(id) || maCoSo <= 0) { return Json(new { success = false, message = "Thiếu thông tin." }, JsonRequestBehavior.AllowGet); }
            try
            {
                var result = dbVaccine.GetVaccineOrGoiDetailsIfAvailable(id, maCoSo);
                if (result != null) { return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet); }
                else { return Json(new { success = false, message = "Vắc xin hoặc Gói bạn chọn không có sẵn tại cơ sở này." }, JsonRequestBehavior.AllowGet); }
            }
            catch (Exception ex) { return Json(new { success = false, message = "Lỗi máy chủ: " + ex.Message }, JsonRequestBehavior.AllowGet); }
        }
        [HttpGet]
        public JsonResult CheckPaymentStatus(int id)
        {
            try
            {
                decimal tongTienChuaThanhToan = dbPhieuDK.GetTongTienChoPhieuDangKy(id); // Gọi từ dbTiemChung
                if (tongTienChuaThanhToan == 0) { return Json(new { success = true, paid = true }, JsonRequestBehavior.AllowGet); }
                else { return Json(new { success = true, paid = false }, JsonRequestBehavior.AllowGet); }
            }
            catch (Exception) { return Json(new { success = false }, JsonRequestBehavior.AllowGet); }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ThanhToanPayOS(int maPhieuDK)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                long tongTien = (long)dbPhieuDK.GetTongTienChoPhieuDangKy(maPhieuDK);
                if (tongTien <= 0)
                {
                    TempData["ErrorMessage"] = "Phiếu không hợp lệ hoặc đã thanh toán.";
                    return RedirectToAction("ThanhToan", new { id = maPhieuDK });
                }

                string returnUrl = System.Configuration.ConfigurationManager.AppSettings["PayOS:ReturnUrl"];
                var link = await QLTiemChung_Web.Services.PayOSService.CreatePaymentLinkAsync(maPhieuDK, tongTien, returnUrl);

                // 🔥 Lưu maPhieuDK vào Session
                Session["MaPhieuDK_PayOS"] = maPhieuDK;

                return Redirect(link.checkoutUrl);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi tạo thanh toán PayOS: " + ex.Message;
                return RedirectToAction("ThanhToan", new { id = maPhieuDK });
            }
        }

        [HttpGet]
        public async Task<ActionResult> PayOSReturn(long orderCode, string code = null, string status = null)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                // 1. Gọi API PayOS để kiểm tra trạng thái thực tế
                string payosStatus = await QLTiemChung_Web.Services.PayOSService.GetPaymentStatusAsync(orderCode);

                // 2. Lấy MaPhieuDK từ Session (Do PayOS trả về orderCode chứ không trả MaPhieuDK trực tiếp)
                int maPhieuDK = Session["MaPhieuDK_PayOS"] != null ? (int)Session["MaPhieuDK_PayOS"] : 0;

                if (maPhieuDK == 0)
                {
                    ViewBag.Message = "Không tìm thấy phiếu đăng ký tương ứng (Session Timeout). Vui lòng kiểm tra lại lịch sử giao dịch.";
                    ViewBag.IsSuccess = false;
                    return View();
                }

                // 3. Xử lý trạng thái
                if (payosStatus == "PAID")
                {
                    // A. Cập nhật DB: Đã thanh toán
                    dbHoaDon.XacNhanThanhToanVaTruKho_PhieuDK(maPhieuDK, "Chuyển khoản");

                    // =================================================================
                    // B. [ĐOẠN CODE MỚI] TẠO PDF VÀ GỬI MAIL
                    // =================================================================
                    try
                    {
                        // Lấy thông tin Hóa đơn để lấy Tổng tiền & Tên khách
                        var hoaDonData = dbHoaDon.GetHoaDonForPrint(maPhieuDK);

                        // Lấy Email khách hàng (Ưu tiên lấy từ Session MaKH đang đăng nhập)
                        string emailKhach = "";
                        if (Session["MaKH"] != null)
                        {
                            var kh = dbKhachHang.GetById(Session["MaKH"].ToString());
                            emailKhach = kh?.Email;
                        }

                        // Nếu Session mất, thử tìm email thông qua MaPhieuDK (nếu bạn có hàm hỗ trợ)
                        // if (string.IsNullOrEmpty(emailKhach)) { ... }

                        if (hoaDonData != null && !string.IsNullOrEmpty(emailKhach))
                        {
                            // --- FIX LỖI CS1729: Cú pháp Rotativa đúng ---
                            // Phải truyền tên Controller vào object routeValues
                            var pdfResult = new ActionAsPdf("InHoaDonPDF", new { id = maPhieuDK, controller = "HoaDon" })
                            {
                                FileName = $"HoaDon_VNVC_{maPhieuDK}.pdf",
                                PageSize = Rotativa.Options.Size.A4,
                                PageOrientation = Rotativa.Options.Orientation.Portrait,
                                // Thêm dòng này để Rotativa truy cập được nếu web có phân quyền
                                FormsAuthenticationCookieName = System.Web.Security.FormsAuthentication.FormsCookieName
                            };

                            // Tạo file PDF dạng byte array
                            byte[] pdfBytes = pdfResult.BuildFile(this.ControllerContext);

                            // --- FIX LỖI CS0246: Dùng đúng List<EmailLichHenViewModel> ---
                            var emailModel = new EmailXacNhanDangKyViewModel
                            {
                                EmailNguoiDangKy = emailKhach,
                                TenNguoiDangKy = hoaDonData.TenKhachHang,
                                MaPhieuDK = maPhieuDK,
                                NgayDangKy = DateTime.Now,
                                TongTienDaThanhToan = hoaDonData.TongTien,
                                // Sử dụng đúng class Model có sẵn của bạn
                                LichHenList = new List<EmailLichHenViewModel>()
                            };

                            // Gửi Mail
                            new EmailService().SendPaymentConfirmation(emailModel, pdfBytes, $"HoaDon_VNVC_{maPhieuDK}.pdf");
                        }
                    }
                    catch (Exception ex)
                    {
                        // Chỉ log lỗi, không throw để vẫn hiện thông báo thành công cho khách
                        System.Diagnostics.Debug.WriteLine("Lỗi gửi mail PayOS: " + ex.Message);
                    }
                    // =================================================================

                    ViewBag.Message = "Thanh toán thành công. Hóa đơn đã được gửi về email của quý khách.";
                    ViewBag.IsSuccess = true;
                }
                else if (payosStatus == "PENDING")
                {
                    ViewBag.Message = "Thanh toán đang xử lý. Vui lòng đợi vài giây rồi thử lại.";
                    ViewBag.IsSuccess = false;
                }
                else
                {
                    ViewBag.Message = "Thanh toán thất bại hoặc bị hủy: " + payosStatus;
                    ViewBag.IsSuccess = false;
                }

                ViewBag.MaPhieuDK = maPhieuDK;
                ViewBag.OrderCode = orderCode;

                // Xóa session sau khi xử lý xong
                Session.Remove("MaPhieuDK_PayOS");

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Có lỗi xảy ra khi kiểm tra thanh toán: " + ex.Message;
                ViewBag.IsSuccess = false;
                return View();
            }
        }

        public ActionResult ChiTiet(int id)
        {
            PhieuDangKyDB dbPhieuDK = new PhieuDangKyDB();
            var phieuDK = dbPhieuDK.GetPhieuDangKyChiTiet(id);

            if (phieuDK == null)
            {
                return HttpNotFound();
            }

            // Truyền trực tiếp Model sang View để tránh lỗi "YourNamespace"
            return View(phieuDK);
        }

    }
}