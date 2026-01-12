using System;
using System.Configuration;
using System.Web.Mvc;
using QLTiemChung_Web.Libraries;
using QLTiemChung_Web.DBContext;
using Rotativa;
using QLTiemChung_Web.Services;
using QLTiemChung_Web.Models;
using System.Collections.Generic;

namespace QLTiemChung_Web.Controllers
{
    public class PaymentController : Controller
    {
        private readonly HoaDonDB dbHoaDon = new HoaDonDB();

        // 1. TẠO URL VÀ CHUYỂN HƯỚNG SANG VNPAY
        public ActionResult CreatePaymentUrl(int maPhieuDK, decimal tongTien)
        {
            // Lấy cấu hình từ Web.config
            string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"]; // https://sandbox.vnpayment.vn/paymentv2/vpcpay.html
            string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"]; // KHONGT01
            string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"]; // XNBCJ...
            string vnp_Returnurl = ConfigurationManager.AppSettings["vnp_Returnurl"]; // http://localhost:44336/Payment/VnpayReturn

            if (string.IsNullOrEmpty(vnp_TmnCode) || string.IsNullOrEmpty(vnp_HashSecret))
            {
                return Content("Lỗi: Chưa cấu hình VNPAY trong Web.config");
            }

            // Khởi tạo thư viện
            VnPayLibrary vnpay = new VnPayLibrary();

            // Thêm các dữ liệu bắt buộc
            vnpay.AddRequestData("vnp_Version", VnPayLibrary.VERSION);
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);

            // Số tiền (Bắt buộc nhân 100)
            //long amount = (long)(tongTien * 100);
            long amount = (long)tongTien;
            vnpay.AddRequestData("vnp_Amount", amount.ToString());

            // Mã Ngân hàng (Để trống để khách tự chọn trên VNPAY)
            // vnpay.AddRequestData("vnp_BankCode", "NCB"); 

            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");

            // Lấy IP người dùng (Dùng hàm Utils trong thư viện bạn cung cấp)
            vnpay.AddRequestData("vnp_IpAddr", Utils.GetIpAddress());

            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", "Thanh toan phieu DK " + maPhieuDK);
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", vnp_Returnurl);

            // Mã tham chiếu giao dịch (Unique Id)
            // Thêm ticks để tránh trùng lặp khi khách tắt đi bật lại thanh toán nhiều lần
            string txnRef = maPhieuDK.ToString() + "_" + DateTime.Now.Ticks.ToString();
            vnpay.AddRequestData("vnp_TxnRef", txnRef);

            // Tạo URL
            string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);

            // Chuyển hướng
            return Redirect(paymentUrl);
        }

        // 2. XỬ LÝ KẾT QUẢ TRẢ VỀ (Return URL)
        public ActionResult VnpayReturn()
        {
            if (Request.QueryString.Count > 0)
            {
                string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
                var vnpayData = Request.QueryString;
                VnPayLibrary vnpay = new VnPayLibrary();

                // Lấy toàn bộ dữ liệu trả về để kiểm tra chữ ký
                foreach (string s in vnpayData)
                {
                    if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                    {
                        vnpay.AddResponseData(s, vnpayData[s]);
                    }
                }

                // Lấy các tham số quan trọng
                // Mã giao dịch (vnp_TxnRef: 50_6383472...) -> Cắt lấy số 50
                string orderIdRaw = vnpay.GetResponseData("vnp_TxnRef");
                int maPhieuDK = 0;
                if (!string.IsNullOrEmpty(orderIdRaw) && orderIdRaw.Contains("_"))
                {
                    maPhieuDK = Convert.ToInt32(orderIdRaw.Split('_')[0]);
                }
                else
                {
                    // Fallback nếu không có dấu _
                    int.TryParse(orderIdRaw, out maPhieuDK);
                }

                long vnp_Amount = Convert.ToInt64(vnpay.GetResponseData("vnp_Amount")) / 100;
                string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                string vnp_SecureHash = Request.QueryString["vnp_SecureHash"];

                // Kiểm tra chữ ký
                bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

                if (checkSignature)
                {
                    if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                    {
                        // === THANH TOÁN THÀNH CÔNG ===

                        // Gọi hàm DB để cập nhật trạng thái và trừ kho
                        // (Hàm này nằm trong HoaDonDB bạn đã viết)
                        dbHoaDon.UpdateTrangThaiHoaDon(maPhieuDK, "Đã thanh toán", "Thẻ");

                        // =================================================================
                        // 2. GỬI MAIL KÈM HÓA ĐƠN PDF
                        // =================================================================
                        try
                        {
                            // A. Lấy dữ liệu Hóa đơn để lấy thông tin tiền & tên
                            var hoaDonData = dbHoaDon.GetHoaDonForPrint(maPhieuDK);

                            // B. Lấy Email khách hàng (Cần query từ DB KhachHang)
                            // Giả sử bạn lấy từ Session cho nhanh (vì khách đang login để thanh toán)
                            // Hoặc query từ DB nếu sợ mất Session
                            string emailKhach = "";
                            if (Session["MaKH"] != null)
                            {
                                var kh = new KhachHangDB().GetById(Session["MaKH"].ToString());
                                emailKhach = kh?.Email;
                            }

                            // Nếu không có trong Session (trường hợp thanh toán lại), query từ PhieuDangKy
                            if (string.IsNullOrEmpty(emailKhach))
                            {
                                // Bạn cần query ngược từ MaPhieuDK -> MaKH -> Email
                                // Ví dụ: emailKhach = dbKhachHang.GetEmailByMaPhieu(maPhieuDK);
                                // Tạm thời tôi dùng Session, bạn tự điều chỉnh nếu cần query DB
                            }

                            if (hoaDonData != null && !string.IsNullOrEmpty(emailKhach))
                            {
                                // C. TẠO PDF (QUAN TRỌNG)
                                // Gọi đến Action "InHoaDonPDF" ở Bước 1
                                var pdfResult = new ActionAsPdf("InHoaDonPDF", new { id = maPhieuDK, controller = "HoaDon" })
                                {
                                    FileName = $"HoaDon_VNVC_{maPhieuDK}.pdf",
                                    PageSize = Rotativa.Options.Size.A4,
                                    PageOrientation = Rotativa.Options.Orientation.Portrait,
                                    // Nếu View PDF trong Area Staff yêu cầu Login mới xem được, cần dòng này:
                                    FormsAuthenticationCookieName = System.Web.Security.FormsAuthentication.FormsCookieName
                                };

                                // Chuyển PDF thành byte[]
                                byte[] pdfBytes = pdfResult.BuildFile(this.ControllerContext);

                                // D. CHUẨN BỊ DATA EMAIL
                                var emailModel = new EmailXacNhanDangKyViewModel
                                {
                                    EmailNguoiDangKy = emailKhach,
                                    TenNguoiDangKy = hoaDonData.TenKhachHang,
                                    MaPhieuDK = maPhieuDK,
                                    NgayDangKy = DateTime.Now,
                                    TongTienDaThanhToan = hoaDonData.TongTien,
                                    LichHenList = new List<EmailLichHenViewModel>()
                                };

                                // E. GỬI MAIL
                                new EmailService().SendPaymentConfirmation(emailModel, pdfBytes, $"HoaDon_VNVC_{maPhieuDK}.pdf");
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine("Lỗi gửi mail PDF: " + ex.Message);
                        }

                        TempData["SuccessMessage"] = $"Thanh toán thành công {vnp_Amount:N0} VNĐ!";

                        // Chuyển về trang Cảm ơn
                        return RedirectToAction("ThankYou", "DatLich", new { id = maPhieuDK });
                    }
                    else
                    {
                        // Thanh toán thất bại / Khách hủy
                        TempData["ErrorMessage"] = "Giao dịch thất bại hoặc bị hủy. Mã lỗi: " + vnp_ResponseCode;
                        return RedirectToAction("ThanhToan", "DatLich", new { id = maPhieuDK });
                    }
                }
                else
                {
                    // Sai chữ ký (Có thể do HashSecret sai hoặc dữ liệu bị can thiệp)
                    TempData["ErrorMessage"] = "Lỗi bảo mật: Sai chữ ký (Invalid Signature). Vui lòng kiểm tra HashSecret.";
                    return RedirectToAction("ThanhToan", "DatLich", new { id = maPhieuDK });
                }
            }

            return RedirectToAction("Index", "Home");
        }
    }
}