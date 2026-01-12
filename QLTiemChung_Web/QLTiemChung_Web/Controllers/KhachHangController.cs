using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTiemChung_Web.Controllers
{
    public class KhachHangController : BaseCustomerController
    {
        private readonly KhachHangDB dbKhachHang = new KhachHangDB();
        private readonly PhieuDangKyDB dbPhieuDK = new PhieuDangKyDB();

        // Thông tin cá nhân + hồ sơ tiêm
        public ActionResult ThongTinCaNhan(string id = "KH0001")
        {
            if (string.IsNullOrEmpty(id))
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "Mã khách hàng không hợp lệ");

            // Lấy thông tin khách hàng
            var kh = dbKhachHang.GetById(id);
            if (kh == null)
                return HttpNotFound("Không tìm thấy khách hàng!");

            // Lấy người giám hộ nếu có
            NguoiGiamHo ngh = null;
            if (!string.IsNullOrEmpty(kh.MaNGH))
            {
                ngh = dbKhachHang.GetNguoiGiamHoById(kh.MaNGH);
            }

            // Lấy lịch sử tiêm
            var lichSuTiem = dbKhachHang.GetLichSuTiem(id);

            // Tạo ViewModel
            var model = new KhachHangDetailsViewModel
            {
                KhachHang = kh,
                NguoiGiamHo = ngh,
                HoSoTiemList = lichSuTiem
            };

            return View(model);
        }

        // ===============================Lấy thông tin Profile =======================
        [HttpGet]
        public ActionResult Profile()
        {
            var maKH = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKH))
                return RedirectToAction("Login", "Account");

            var model = dbKhachHang.GetProfileByMaKH(maKH);
            ViewBag.ActiveMenu = "info";

            // nhận message từ EditProfile
            if (TempData["Success"] != null)
                ViewBag.Success = TempData["Success"];

            return View(model);
        }
        // GET: form chỉnh sửa
        [HttpGet]
        public ActionResult EditProfile()
        {
            var maKH = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKH))
                return RedirectToAction("Login", "Account");

            var model = dbKhachHang.GetProfileByMaKH(maKH);
            ViewBag.ActiveMenu = "info";
            return View(model); // -> EditProfile.cshtml
        }

        // POST: lưu chỉnh sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(ProfileViewModel model)
        {
            var maKH = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKH))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                ViewBag.ActiveMenu = "info";
                return View(model);
            }

            dbKhachHang.SaveProfile(maKH, model);

            TempData["Success"] = "Cập nhật hồ sơ thành công.";
            return RedirectToAction("Profile");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Profile(ProfileViewModel model)
        {
            var maKH = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKH))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.ActiveMenu = "info";
                return View(model);
            }

            dbKhachHang.SaveProfile(maKH, model);
            ViewBag.Success = "Cập nhật hồ sơ thành công.";

            var newModel = dbKhachHang.GetProfileByMaKH(maKH);
            ViewBag.ActiveMenu = "info";
            return View(newModel);
        }
        [HttpGet]
        public ActionResult DoiMatKhau()
        {
            var maKH = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKH))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.ActiveMenu = "password";
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(ChangePasswordViewModel model)
        {
            var maKH = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKH))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.ActiveMenu = "password";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string errorMessage;
            bool ok = dbKhachHang.ChangePasswordForKhachHang(maKH, model.MatKhauHienTai, model.MatKhauMoi, out errorMessage);

            if (!ok)
            {
                ModelState.AddModelError("", errorMessage ?? "Đổi mật khẩu thất bại.");
                return View(model);
            }

            ViewBag.Success = "Đổi mật khẩu thành công.";
            // Clear form
            return View(new ChangePasswordViewModel());
        }

        // ========= LỊCH SỬ TIÊM – cho khách hàng đã đăng nhập =========
        [HttpGet]
        public ActionResult LichSuTiem(string selectedMaKH = null)
        {
            var maKHLogin = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKHLogin))
                return RedirectToAction("Login", "Account");

            var nguoiList = dbKhachHang.GetNguoiTiemCuaKhachHang(maKHLogin);
            if (nguoiList == null || !nguoiList.Any())
            {
                ViewBag.ActiveMenu = "history";
                return View(new LichSuTiemViewModel());
            }

            // nếu chưa chọn thì mặc định là người đầu tiên
            var maKHTiem = string.IsNullOrEmpty(selectedMaKH)
                ? nguoiList.First().MaKH
                : selectedMaKH;

            var lichSu = dbKhachHang.GetLichSuTiemByMaKH(maKHTiem);
            var khInfo = dbKhachHang.GetProfileByMaKH(maKHLogin);

            var vm = new LichSuTiemViewModel
            {
                MaKH = maKHLogin,
                HoTen = khInfo?.HoTen,
                SDT = khInfo?.SDT,
                SelectedMaKH = maKHTiem,
                NguoiTiemList = nguoiList.Select(x => new SelectListItem
                {
                    Value = x.MaKH,
                    Text = x.HoTenHienThi,
                    Selected = (x.MaKH == maKHTiem)
                }).ToList(),
                LichSu = lichSu
            };

            ViewBag.ActiveMenu = "history";
            return View(vm);
        }
        //===============================LỊCH TIÊM TIẾP THEO =========================
        [HttpGet]
        public ActionResult LichHenSapToi(string selectedMaKH = null)
        {
            var maKHLogin = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKHLogin))
                return RedirectToAction("Login", "Account");

            // Danh sách người có thể xem lịch (những người trong các phiếu mà KH này đăng ký)
            var nguoiList = dbKhachHang.GetNguoiTiemCuaKhachHang(maKHLogin);
            if (nguoiList == null || !nguoiList.Any())
            {
                ViewBag.ActiveMenu = "upcoming";
                return View(new LichHenSapToiPageViewModel());
            }

            // Nếu chưa chọn thì mặc định người đầu tiên trong danh sách
            var maKHTiem = string.IsNullOrEmpty(selectedMaKH)
                ? nguoiList.First().MaKH
                : selectedMaKH;

            var lichHen = dbKhachHang.GetLichHenSapToiByMaKH(maKHTiem);
            var khInfo = dbKhachHang.GetProfileByMaKH(maKHLogin);

            var vm = new LichHenSapToiPageViewModel
            {
                MaKH = maKHLogin,
                HoTen = khInfo?.HoTen,
                SDT = khInfo?.SDT,

                SelectedMaKH = maKHTiem,
                NguoiTiemList = nguoiList.Select(x => new SelectListItem
                {
                    Value = x.MaKH,
                    Text = x.HoTenHienThi,
                    Selected = (x.MaKH == maKHTiem)
                }).ToList(),

                LichHen = lichHen
            };

            ViewBag.ActiveMenu = "upcoming";
            return View(vm);  // Views/KhachHang/LichHenSapToi.cshtml
        }

        // Trong KhachHangController.cs

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiLichHen(int maPhieuTiem, DateTime ngayMoi, string lyDo)
        {
            string maKH_LoggedIn = Session["MaKH"] as string;

            try
            {
                // 1. Kiểm tra quyền sở hữu (Quan trọng!)
                // Phải chắc chắn phiếu tiêm này thuộc về MaKH đang đăng nhập (hoặc người thân của họ)
                bool isOwner = dbKhachHang.CheckPhieuTiemBelongsToCustomer(maPhieuTiem, maKH_LoggedIn);

                if (!isOwner)
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền thay đổi lịch hẹn này.";
                    return RedirectToAction("LichHenSapToi");
                }

                // 2. Gọi hàm update DB (Tận dụng hàm đã viết cho Staff)
                // Giả sử dbTiemChung đã được khai báo
                bool result = dbPhieuDK.UpdateNgayHen(maPhieuTiem, ngayMoi, lyDo + " (Khách tự đổi)");

                if (result)
                {
                    TempData["SuccessMessage"] = $"Đã dời lịch hẹn sang ngày {ngayMoi:dd/MM/yyyy}.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Lỗi khi cập nhật lịch hẹn.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("LichHenSapToi");
        }
        // ========== HỒ SƠ TIÊM CHỦNG (DANH SÁCH PHIẾU) ==========
        [HttpGet]
        public ActionResult HoSoTiemChung(
            string selectedMaKH = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string vaccineKeyword = null)
        {
            var maKHLogin = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKHLogin))
                return RedirectToAction("Login", "Account");

            // 1. Danh sách người tiêm thuộc khách hàng này
            var nguoiList = dbKhachHang.GetNguoiTiemCuaKhachHang(maKHLogin); // dùng hàm bạn đã có

            if (nguoiList == null || !nguoiList.Any())
            {
                // Không có ai để xem hồ sơ
                ViewBag.NguoiTiemList = new List<SelectListItem>();
                ViewBag.ActiveMenu = "record";
                ViewBag.HoTen = maKHLogin;
                return View(new List<HoSoTiem>());
            }

            // Nếu chưa chọn thì mặc định người đầu tiên
            var maKHTiem = string.IsNullOrEmpty(selectedMaKH)
                ? nguoiList.First().MaKH
                : selectedMaKH;

            // Dropdown data
            ViewBag.NguoiTiemList = nguoiList
                .Select(x => new SelectListItem
                {
                    Value = x.MaKH,
                    Text = x.HoTenHienThi,
                    Selected = (x.MaKH == maKHTiem)
                })
                .ToList();

            // 2. Lấy hồ sơ tiêm của đúng người đang chọn
            var list = dbKhachHang.GetHoSoTiemByMaKH(maKHTiem);   // List<HoSoTiem>

            // 3. Lọc theo ngày
            if (fromDate.HasValue)
                list = list.Where(x => x.NgayTiem.Date >= fromDate.Value.Date).ToList();
            if (toDate.HasValue)
                list = list.Where(x => x.NgayTiem.Date <= toDate.Value.Date).ToList();

            // 4. Lọc theo vaccine (tên hoặc mã)
            if (!string.IsNullOrWhiteSpace(vaccineKeyword))
            {
                var kw = vaccineKeyword.Trim().ToLower();
                list = list.Where(x =>
                       (!string.IsNullOrEmpty(x.TenVacXin) && x.TenVacXin.ToLower().Contains(kw))
                    || (!string.IsNullOrEmpty(x.MaVaccine) && x.MaVaccine.ToLower().Contains(kw))
                ).ToList();
            }

            // Thông tin KH dùng cho header
            var profile = dbKhachHang.GetProfileByMaKH(maKHLogin);
            ViewBag.HoTen = profile?.HoTen;
            ViewBag.SDT = profile?.SDT;
            ViewBag.MaKH = maKHLogin;

            ViewBag.SelectedMaKH = maKHTiem;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.VaccineKeyword = vaccineKeyword;
            ViewBag.ActiveMenu = "record";

            return View(list);   // model = IEnumerable<HoSoTiem>
        }
        [HttpGet]
        public ActionResult ChiTietPhieuTiem(int id, string maKHTiem)
        {
            var maKHLogin = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKHLogin))
                return RedirectToAction("Login", "Account");

            // Bảo vệ: chỉ cho xem người thuộc khách hàng đăng nhập
            var nguoiList = dbKhachHang.GetNguoiTiemCuaKhachHang(maKHLogin);
            if (!nguoiList.Any(x => x.MaKH == maKHTiem))
                return new HttpStatusCodeResult(403, "Không có quyền xem hồ sơ này");

            // Lấy chi tiết các mũi của phiếu này cho đúng người
            var list = dbKhachHang.GetHoSoTiemByMaKH(maKHTiem)
                         .Where(x => x.MaPhieu == id)
                         .OrderBy(x => x.MuiThuMay)
                         .ToList();

            if (!list.Any())
                return HttpNotFound("Không tìm thấy phiếu tiêm.");

            ViewBag.ActiveMenu = "record";
            ViewBag.SelectedMaKH = maKHTiem;

            return View(list);       // IEnumerable<HoSoTiem>
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HuyLichHen(int maPhieuTiem, string lyDoHuy)
        {
            // 1. Kiểm tra đăng nhập
            var maKH = Session["MaKH"] as string;
            if (string.IsNullOrEmpty(maKH)) return RedirectToAction("Login", "Account");

            try
            {
                // 2. Gọi hàm DB để xử lý hủy
                bool result = dbPhieuDK.HuyLichHen(maPhieuTiem, maKH, lyDoHuy);

                if (result)
                {
                    TempData["SuccessMessage"] = "Đã hủy lịch hẹn thành công. Vắc xin (nếu có) đã được trả lại kho.";

                    // (Tùy chọn) Gửi email xác nhận hủy cho khách ở đây
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("LichHenSapToi");
        }
    }
}