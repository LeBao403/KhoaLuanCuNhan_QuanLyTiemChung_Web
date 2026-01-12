using Newtonsoft.Json;
using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using QLTiemChung_Web.Services;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace QLTiemChung_Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly TaiKhoanDB db = new TaiKhoanDB();
        private readonly KhachHangDB dbKhachHang = new KhachHangDB();

        // GET: /Account/Login
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.CurrentForm = "login";
            return View(new LoginViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CurrentForm = "login";
                return View(model);
            }

            model.Username = model.Username?.Trim();
            model.Password = model.Password?.Trim();

            // 1. Xác thực (Hàm AuthenticateUser đã lấy MaChucVu và MaCoSo trong NhanVienAuthInfo)
            object userInfo = db.AuthenticateUser(model.Username, model.Password);

            if (userInfo == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                ViewBag.CurrentForm = "login";
                return View(model);
            }

            FormsAuthentication.SetAuthCookie(model.Username, false);

            // === LOGIC PHÂN QUYỀN MỚI (DÙNG MaChucVu) ===

            if (userInfo is NhanVienAuthInfo nvInfo)
            {
                // 2. LƯU SESSION NHÂN VIÊN
                Session["UserType"] = "Employee";
                Session["MaNV"] = nvInfo.MaNV;
                Session["HoTen"] = nvInfo.HoTen;
                Session["MaCoSo"] = nvInfo.MaCoSo;
                Session["MaChucVu"] = nvInfo.MaChucVu; // <<< LƯU MÃ CHỨC VỤ (INT)
                Session["MaPhong"] = nvInfo.MaPhong;
                Session["Username"] = model.Username;


                // 3. PHÂN QUYỀN THEO MÃ CHỨC VỤ (INT)
                // (Sử dụng ID từ bảng CHUCVU bạn cung cấp)
                switch (nvInfo.MaChucVu)
                {
                    // === NHÓM ADMIN ===
                    case 20: // 20: Nhân viên quản trị hệ thống
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

                    case 8:  // 8: Nhân viên kho
                             // Đổi redirect: nhân viên kho vào trang Kho thay vì Dashboard
                        return RedirectToAction("Index", "Kho", new { area = "Admin" });

                    // === NHÓM STAFF ===
                    case 10: // 10: Nhân viên lễ tân
                        return RedirectToAction("Index", "PhieuDangKy", new { area = "Staff" });
                    case 4:  // 4: Bác sĩ khám sàng lọc
                        return RedirectToAction("Index", "KhamSangLoc", new { area = "Staff" });
                    case 5:  // 5: Bác sĩ tiêm chủng
                        return RedirectToAction("Index", "ThucHienTiem", new { area = "Staff" });
                    case 9:  // 9: Thu ngân
                        return RedirectToAction("Index", "ThuNgan", new { area = "Staff" });

                    // Các chức vụ khác (Giám đốc, Kế toán...)
                    default:
                        // Mặc định cho Admin (nếu không phải Staff)
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }
            }
            else if (userInfo is KhachHangAuthInfo khInfo)
            {
                // === KHÁCH HÀNG ===
                Session["UserType"] = "Customer";
                Session["MaKH"] = khInfo.MaKH;
                string maKH = khInfo.MaKH;
                Session["HoTen"] = khInfo.HoTen;

                // --- LOGIC NHẮC HẸN SẮP TỚI ---
                try
                {
                    var lichHen = dbKhachHang.GetLichHenSapToiByMaKH_3Day(maKH);

                    if (lichHen.Any())
                    {
                        string lichHenJson = JsonConvert.SerializeObject(lichHen);
                        Session["LichHenSapToiJson"] = lichHenJson;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Lỗi lấy lịch hẹn: {ex.Message}");
                }
                // --- KẾT THÚC LOGIC NHẮC HẸN ---

                if (Url.IsLocalUrl(returnUrl) && !string.IsNullOrEmpty(returnUrl) && !returnUrl.Contains("/Admin") && !returnUrl.Contains("/Staff"))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            return RedirectToAction("Index", "Home", new { area = "" });
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Login(LoginViewModel model, string returnUrl)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.CurrentForm = "login";
        //        return View(model);
        //    }

        //    model.Username = model.Username?.Trim();
        //    model.Password = model.Password?.Trim();

        //    // 1. Xác thực (Hàm AuthenticateUser đã lấy MaChucVu và MaCoSo trong NhanVienAuthInfo)
        //    object userInfo = db.AuthenticateUser(model.Username, model.Password);

        //    if (userInfo == null)
        //    {
        //        ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
        //        ViewBag.CurrentForm = "login";
        //        return View(model);
        //    }

        //    FormsAuthentication.SetAuthCookie(model.Username, false);

        //    // === LOGIC PHÂN QUYỀN MỚI (DÙNG MaChucVu) ===

        //    if (userInfo is NhanVienAuthInfo nvInfo)
        //    {
        //        // 2. LƯU SESSION NHÂN VIÊN
        //        Session["UserType"] = "Employee";
        //        Session["MaNV"] = nvInfo.MaNV;
        //        Session["HoTen"] = nvInfo.HoTen;
        //        Session["MaCoSo"] = nvInfo.MaCoSo;
        //        Session["MaChucVu"] = nvInfo.MaChucVu; // <<< LƯU MÃ CHỨC VỤ (INT)
        //        Session["MaPhong"] = nvInfo.MaPhong;
        //        Session["Username"] = model.Username;


        //        // 3. PHÂN QUYỀN THEO MÃ CHỨC VỤ (INT)
        //        // (Sử dụng ID từ bảng CHUCVU bạn cung cấp)
        //        switch (nvInfo.MaChucVu)
        //        {
        //            // === NHÓM ADMIN ===
        //            case 20: // 20: Nhân viên quản trị hệ thống
        //            case 8:  // 8: Nhân viên kho
        //                     // Chuyển hướng cả hai đến Area Admin
        //                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

        //            // === NHÓM STAFF ===
        //            case 10: // 10: Nhân viên lễ tân
        //                return RedirectToAction("Index", "PhieuDangKy", new { area = "Staff" });
        //            case 4:  // 4: Bác sĩ khám sàng lọc
        //                return RedirectToAction("Index", "KhamSangLoc", new { area = "Staff" });
        //            case 5:  // 5: Bác sĩ tiêm chủng
        //                     // Chuyển hướng nhóm này đến Area Staff
        //                return RedirectToAction("Index", "ThucHienTiem", new { area = "Staff" });
        //            case 9:  // 9: Thu ngân
        //                     // Chuyển hướng nhóm này đến Area Staff
        //                return RedirectToAction("Index", "ThuNgan", new { area = "Staff" });

        //            // Các chức vụ khác (Giám đốc, Kế toán...)
        //            default:
        //                // Mặc định cho Admin (nếu không phải Staff)
        //                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        //        }
        //    }
        //    else if (userInfo is KhachHangAuthInfo khInfo)
        //    {
        //        // === KHÁCH HÀNG ===
        //        Session["UserType"] = "Customer";
        //        Session["MaKH"] = khInfo.MaKH;
        //        string maKH = khInfo.MaKH;
        //        Session["HoTen"] = khInfo.HoTen;

        //        // --- LOGIC NHẮC HẸN SẮP TỚI ---
        //        try
        //        {
        //            // Đảm bảo hàm này đã được thêm vào KhachHangDB.cs
        //            var lichHen = dbKhachHang.GetLichHenSapToiByMaKH_3Day(maKH);

        //            if (lichHen.Any())
        //            {
        //                string lichHenJson = JsonConvert.SerializeObject(lichHen);

        //                // ĐÃ SỬA: Dùng SESSION (an toàn hơn TempData)
        //                Session["LichHenSapToiJson"] = lichHenJson;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            System.Diagnostics.Debug.WriteLine($"Lỗi lấy lịch hẹn: {ex.Message}");
        //        }
        //        // --- KẾT THÚC LOGIC NHẮC HẸN ---

        //        if (Url.IsLocalUrl(returnUrl) && !string.IsNullOrEmpty(returnUrl) && !returnUrl.Contains("/Admin") && !returnUrl.Contains("/Staff"))
        //        {
        //            return Redirect(returnUrl);
        //        }
        //        return RedirectToAction("Index", "Home", new { area = "" });
        //    }

        //    return RedirectToAction("Index", "Home", new { area = "" });
        //}

        // GET: /Account/Register
        [HttpGet]
        public ActionResult Register()
        {
            ViewBag.CurrentForm = "register";
            return View(new KhachHangRegisterModel());
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(KhachHangRegisterModel model)
        {
            model.SDT = model.SDT?.Trim();
            model.Password = model.Password?.Trim();
            model.HoTen = model.HoTen?.Trim();
            model.Email = model.Email?.Trim();

            if (db.IsEmployeePhone(model.SDT))
            {
                ModelState.AddModelError("SDT", "Số điện thoại này đã được đăng ký cho Nhân viên.");
            }

            if (db.IsRegistrationInfoExists(model.SDT, model.Email))
            {
                ModelState.AddModelError("", "Số điện thoại hoặc Email đã được sử dụng bởi một tài khoản khác.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CurrentForm = "register";
                return View(model);
            }

            try
            {
                bool success = db.RegisterKhachHang(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                    return RedirectToAction("Login");
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("SĐT, Email hoặc Tên đăng nhập đã tồn tại"))
                {
                    ModelState.AddModelError("", ex.Message);
                }
                else
                {
                    ModelState.AddModelError("", "Lỗi hệ thống không xác định.");
                }
            }

            ViewBag.CurrentForm = "register";
            return View(model);
        }

        // GET: /Account/Logout
        [HttpGet]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        // Trong AccountController.cs

        // GET: /Account/ForgotPassword
        [HttpGet]
        public ActionResult ForgotPassword()
        {
            ViewBag.CurrentForm = "forgot";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập địa chỉ email.";
                return View();
            }

            try
            {
                // 1. Sinh mật khẩu ngẫu nhiên (8 ký tự, chỉ chữ và số)
                string newPassword = GenerateRandomPassword(8);

                // 2. Gọi DB để Reset (Cập nhật vào CSDL)
                // (Hàm này vừa viết ở trên)
                string userName = db.ResetPasswordByEmail(email, newPassword);

                if (!string.IsNullOrEmpty(userName))
                {
                    // 3. Gửi email chứa mật khẩu mới về cho khách
                    try
                    {
                        EmailService emailService = new EmailService();
                        // (Hàm gửi mail này bạn xem ở bước 3)
                        emailService.SendPasswordResetEmail(email, userName, newPassword);

                        TempData["SuccessMessage"] = "Thành công! Mật khẩu mới đã được gửi vào email của bạn.";
                        return RedirectToAction("Login");
                    }
                    catch (Exception exEmail)
                    {
                        // Đã đổi pass thành công nhưng gửi mail lỗi -> Báo khách liên hệ Admin
                        TempData["WarningMessage"] = "Đã cấp lại mật khẩu nhưng không gửi được email. Vui lòng liên hệ hotline.";
                        System.Diagnostics.Debug.WriteLine("Lỗi gửi mail: " + exEmail.Message);
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Email này chưa được đăng ký tài khoản nào.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
            }

            return View();
        }

        // Hàm Helper tạo mật khẩu ngẫu nhiên (Chỉ chữ và số)
        private string GenerateRandomPassword(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        [HttpGet]
        public ActionResult Profile()
        {
            // Chuyển sang trang Profile của khách hàng
            return RedirectToAction("Profile", "KhachHang");
        }
    }
}