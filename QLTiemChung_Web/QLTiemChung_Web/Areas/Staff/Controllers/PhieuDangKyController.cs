using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rotativa;

namespace QLTiemChung_Web.Areas.Staff.Controllers
{
    [RouteArea("Staff")]
    public class PhieuDangKyController : BaseStaffController
    {
        private readonly TiemChungDB dbTiemChung = new TiemChungDB();
        private readonly KhamSangLocDB dbKSL = new KhamSangLocDB();
        private readonly PhieuDangKyDB dbPhieuDK = new PhieuDangKyDB();
        private readonly VaccineDB dbVaccine = new VaccineDB();
        private readonly KhachHangDB dbKhachHang = new KhachHangDB();
        private readonly CoSoTiemDB dbCoSoTiem = new CoSoTiemDB();
        private const int PageSize = 10;

        // GET: Staff/PhieuDangKy/Index
        [HttpGet]
        public ActionResult Index(int page = 1, PhieuDangKyFilterModel filter = null)
        {
            // 1. Kiểm tra đăng nhập
            if (Session["UserType"] == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // =========================================================================
            // PHẦN 1: LẤY THÔNG TIN HEADER DASHBOARD (NHÂN VIÊN - QUẦY - CƠ SỞ)
            // =========================================================================
            try
            {
                string maNV = Session["MaNV"] as string;
                string tenNhanVien = Session["HoTen"] as string;

                int maCoSo = 0;
                if (Session["MaCoSo"] != null) int.TryParse(Session["MaCoSo"].ToString(), out maCoSo);

                // Với Lễ tân, thường không phân phòng cụ thể như Bác sĩ, nên mặc định là Quầy
                string tenPhong = "Quầy Lễ Tân";

                // Khởi tạo giá trị mặc định
                string tenCoSo = "Chưa xác định";
                string diaChiCoSo = "";

                // Query DB để lấy tên Cơ sở chính xác (Dùng ADO.NET thuần)
                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();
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
                }

                // Đẩy thông tin ra ViewBag để View hiển thị lên Dashboard Card
                ViewBag.MaNhanVien = maNV;
                ViewBag.TenNhanVien = tenNhanVien;
                ViewBag.TenCoSo = tenCoSo;
                ViewBag.DiaChiCoSo = diaChiCoSo;
                ViewBag.TenPhong = tenPhong;
            }
            catch (Exception ex)
            {
                // Fallback: Nếu lỗi DB thì vẫn hiện tên từ Session để không trắng trang
                ViewBag.TenNhanVien = Session["HoTen"] as string;
                ViewBag.TenPhong = "Quầy Lễ Tân";
                System.Diagnostics.Debug.WriteLine("Lỗi Header PDK: " + ex.Message);
            }

            // =========================================================================
            // PHẦN 2: XỬ LÝ LỌC VÀ PHÂN TRANG DANH SÁCH PHIẾU
            // =========================================================================

            // Kiểm tra lần tải đầu tiên (chưa có filter)
            bool isInitialLoad = (filter == null ||
                                 (string.IsNullOrEmpty(filter.SDT) &&
                                  string.IsNullOrEmpty(filter.HinhThucDangKy) &&
                                  !filter.FromDate.HasValue &&
                                  !filter.ToDate.HasValue));

            if (filter == null) filter = new PhieuDangKyFilterModel();

            // Mặc định lọc ngày hôm nay nếu mới vào trang
            if (isInitialLoad)
            {
                filter.FromDate = DateTime.Today;
                filter.ToDate = DateTime.Today;
            }

            try
            {
                // Xử lý quyền xem dữ liệu:
                // - Admin: Xem hết (maCoSo = null)
                // - Staff: Chỉ xem phiếu thuộc cơ sở mình đang làm việc
                int? maCoSoFilter = null;
                if (Session["UserType"]?.ToString() != "Admin" && Session["MaCoSo"] != null)
                {
                    maCoSoFilter = Convert.ToInt32(Session["MaCoSo"]);
                }

                // Gọi hàm tìm kiếm từ DB
                var allItems = dbPhieuDK.SearchPhieuDangKy(filter, maCoSoFilter);
                int totalCount = allItems.Count;

                // Phân trang
                var dsPhieu = allItems.Skip((page - 1) * PageSize).Take(PageSize).ToList();

                // Gán dữ liệu cho View
                ViewBag.CurrentFilter = filter;
                ViewBag.Page = page;
                ViewBag.PageSize = PageSize;
                ViewBag.TotalCount = totalCount;

                return View(dsPhieu);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi khi tải dữ liệu: " + ex.Message;
                ViewBag.CurrentFilter = filter;
                // Trả về list rỗng nếu lỗi
                return View(new List<PhieuDangKyViewModel>());
            }
        }

        // === ACTION (AJAX): Xử lý Live Search ===
        [HttpGet]
        public ActionResult SearchPhieuDangKyAjax(PhieuDangKyFilterModel filter)
        {
            if (filter == null)
                return PartialView("_PhieuDangKyTable", new List<PhieuDangKyViewModel>());

            try
            {
                // === LẤY MÃ CƠ SỞ TRỰC TIẾP TỪ SESSION (Tương tự Index) ===
                int? maCoSo = null;
                if (Session["UserType"]?.ToString() != "Admin" && Session["MaCoSo"] != null)
                {
                    maCoSo = Convert.ToInt32(Session["MaCoSo"]);
                }

                var searchResults = dbPhieuDK.SearchPhieuDangKy(filter, maCoSo);

                return PartialView("_PhieuDangKyTable", searchResults);
            }
            catch (Exception)
            {
                return Content("<tr><td colspan='7' class='text-danger text-center'>Lỗi khi tải dữ liệu (AJAX Error).</td></tr>");
            }
        }

        [HttpGet]
        public ActionResult ChiTietPhieu(int id) // id = MaPhieuDK
        {
            if (id <= 0)
            {
                return RedirectToAction("Index");
            }

            try
            {
                // Gọi hàm DB mới để lấy toàn bộ dữ liệu lồng nhau
                var model = dbPhieuDK.GetPhieuDangKyDetails(id);

                if (model == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy phiếu đăng ký.";
                    return RedirectToAction("Index");
                }

                ViewBag.Title = "Chi tiết Phiếu đăng ký #" + id;
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi tải chi tiết: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckInPhieuKSL(int maPhieuTiem, int maPhieuDK) // Thêm maPhieuDK để Redirect
        {
            try
            {
                // Gọi Hàm 10 (Hàm mới trả về Tuple)
                (int stt, string tenPhong) = dbKSL.CheckInPhieuKSL(maPhieuTiem);

                // Sửa: Dùng TempData thay vì Alert/Json
                TempData["SuccessMessage"] = $"Check-in thành công! STT: {stt} - Hướng dẫn bệnh nhân đến: {tenPhong}";
            }
            catch (Exception ex)
            {
                // === SỬA LỖI Ở ĐÂY: LOG CHI TIẾT LỖI RA TempData ===

                string errorMessage = "LỖI CHECK-IN DEBUG: " + ex.Message;

                // Lấy lỗi sâu hơn (nếu có)
                if (ex.InnerException != null)
                {
                    errorMessage += " | LỖI BÊN TRONG (INNER EXCEPTION): " + ex.InnerException.Message;
                }

                // Lấy StackTrace để biết lỗi ở file nào, dòng nào
                // (Đây là phần quan trọng nhất để log lỗi)
                errorMessage += " | DẤU VẾT LỖI (STACKTRACE): " + ex.StackTrace;

                TempData["ErrorMessage"] = errorMessage;
            }

            // Quay lại trang Chi Tiết Phiếu ĐK
            return RedirectToAction("ChiTietPhieu", new { id = maPhieuDK });
        }

        // === GET: TẠO PHIẾU ===
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.Title = "Tạo Phiếu đăng ký";
            LoadViewBagData(); // Load dữ liệu phụ trợ
            return View(new PhieuDangKyCreateModel());
        }

        // === POST: XỬ LÝ TẠO PHIẾU ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PhieuDangKyCreateModel model)
        {
            // 1. Validate Dữ liệu: Phải có người tiêm
            if (model.DanhSachNguoiTiem == null || !model.DanhSachNguoiTiem.Any())
            {
                ModelState.AddModelError("", "Phải có ít nhất một người trong danh sách tiêm.");
            }

            // Tự động lấy MaKHDK nếu chưa có
            if (string.IsNullOrEmpty(model.MaKHDK) && model.DanhSachNguoiTiem != null && model.DanhSachNguoiTiem.Any())
            {
                model.MaKHDK = model.DanhSachNguoiTiem.FirstOrDefault()?.MaKH;
            }

            // LƯU Ý: Không check required cho 'SelectedVaccineOrGoiIds' 
            // để cho phép trường hợp "Khách chưa chọn vắc xin" đi qua.

            if (!ModelState.IsValid)
            {
                LoadViewBagData();
                return View(model);
            }

            try
            {
                // 2. Gọi DB để tạo phiếu
                // Hàm này trong DB đã có logic phân loại:
                // - Có vắc xin -> Tạo chi tiết.
                // - Không có -> Tạo phiếu rỗng.
                bool success = dbPhieuDK.CreatePhieuDangKy(model);

                if (success)
                {
                    TempData["SuccessMessage"] = "Tạo phiếu đăng ký thành công!";
                    return RedirectToAction("Index", "PhieuDangKy");
                }
                else
                {
                    ViewBag.ErrorMessage = "Không thể tạo phiếu. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi hệ thống: " + ex.Message;
            }

            // Nếu thất bại, load lại view để người dùng nhập lại
            LoadViewBagData();
            return View(model);
        }

        // Hàm phụ trợ để load ViewBag (tránh lặp code)
        private void LoadViewBagData()
        {
            try
            {
                ViewBag.CoSoTiemList = dbCoSoTiem.GetAll().Where(cs => cs.TrangThai == true).ToList();
            }
            catch
            {
                ViewBag.CoSoTiemList = new List<CoSoTiem>();
            }
            ViewBag.NewCustomerModel = new KhachHangCreateModel();
        }

        // ==========================================================
        // === CÁC ACTION AJAX HỖ TRỢ ===
        // ==========================================================

        // === AJAX 1: TÌM KHÁCH HÀNG (SĐT + NGÀY SINH) ===
        [HttpGet]
        public JsonResult SearchKhachHang(string sdt, DateTime ngaySinh)
        {
            try
            {
                // Tận dụng Hàm 1 (KhachHangDB)
                var khachHang = dbKhachHang.SearchKhachHangBySdtAndNgaySinh(sdt, ngaySinh);

                if (khachHang != null)
                {
                    return Json(new { success = true, data = khachHang }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false, message = "Không tìm thấy. Vui lòng kiểm tra lại hoặc thêm mới." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // === AJAX 2: TÌM VẮC XIN/GÓI (THEO CƠ SỞ CỦA NHÂN VIÊN) ===
        [HttpGet]
        public JsonResult SearchVaccineAndGoi(string term)
        {
            // Lấy MaCoSo của Lễ tân từ Session
            int? maCoSo = Session["MaCoSo"] as int?;
            if (!maCoSo.HasValue)
            {
                return Json(new { success = false, message = "Lỗi: Nhân viên không thuộc cơ sở nào." }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                // Tận dụng Hàm 3 (VaccineDB), lọc theo MaCoSo của Lễ tân
                var results = dbVaccine.SearchVaccineOrGoi(term, maCoSo.Value);

                var select2Data = results.GroupBy(r => r.Loai)
                                        .Select(g => new
                                        {
                                            text = (g.Key == "Lẻ" ? "Vắc xin Lẻ (Theo Lô)" : "Gói Vắc xin"),
                                            children = g.Select(r => new {
                                                id = r.Id,
                                                text = r.TenHienThi,
                                                gia = r.Gia,
                                                type = g.Key
                                            }).ToList()
                                        });

                return Json(new { results = select2Data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // === AJAX 3: THÊM KHÁCH HÀNG MỚI (TAB 2 VÀ MODAL) ===
        [HttpPost]
        public JsonResult AddNewKhachHang(KhachHangCreateModel model)
        {
            if (!ModelState.IsValid)
            {
                string error = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage;
                return Json(new { success = false, message = error ?? "Dữ liệu không hợp lệ." });
            }

            try
            {
                // Chuẩn bị dữ liệu để gọi hàm Create của KhachHangDB
                KhachHang kh = new KhachHang
                {
                    MaKH = dbKhachHang.GenerateNextMaKH(),
                    HoTen = model.HoTen,
                    NgaySinh = model.NgaySinh,
                    GioiTinh = model.GioiTinh,
                    SDT = model.SDT,
                    CCCD = model.CCCD,
                    Email = model.Email,
                    DiaChi = model.DiaChi
                };

                NguoiGiamHo ngh = null;
                if (model.CoNguoiGiamHo)
                {
                    ngh = new NguoiGiamHo
                    {
                        MaNGH = dbKhachHang.GenerateNextMaNGH(),
                        HoTen = model.NGH_HoTen,
                        SDT = model.NGH_SDT,
                        MoiQuanHe = model.NGH_MoiQuanHe
                    };
                }

                // Tận dụng Hàm 5 (KhachHangDB.Create)
                bool success = dbKhachHang.Create(kh, ngh, null);

                if (success)
                {
                    return Json(new { success = true, data = kh });
                }
                else
                {
                    return Json(new { success = false, message = "Lỗi khi lưu khách hàng vào CSDL." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // === (MỚI) GET: DANH SÁCH ĐÃ HOÀN THÀNH TRONG NGÀY (CHO LỄ TÂN) ===
        [HttpGet]
        public ActionResult HoanThanhTiem(int page = 1)
        {
            ViewBag.Title = "Phiếu đã hoàn thành hôm nay";
            int maCoSo = (int)Session["MaCoSo"]; // Lấy MaCoSo của Lễ tân

            try
            {
                // Gọi Hàm 15
                var allItems = dbTiemChung.GetDanhSachDaTiemTrongNgay(maCoSo, DateTime.Today);
                int totalCount = allItems.Count;

                var dsPhieuDaTiem = allItems.Skip((page - 1) * PageSize).Take(PageSize).ToList();

                ViewBag.Page = page;
                ViewBag.PageSize = PageSize;
                ViewBag.TotalCount = totalCount;

                return View(dsPhieuDaTiem);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi tải danh sách đã hoàn thành: " + ex.Message;
                return View(new List<DaHoanThanhViewModel>());
            }
        }

        // === (MỚI) ACTION IN GIẤY CHỨNG NHẬN PDF ===
        [HttpGet]
        public ActionResult InChungNhan(int id) // id = MaPhieuTiem
        {
            var model = dbTiemChung.GetChungNhanForPrint(id);

            if (model == null || !model.MuiTiemList.Any())
            {
                TempData["ErrorMessage"] = "Không thể in. Bệnh nhân này chưa hoàn thành bất kỳ mũi tiêm nào trong phiếu này.";
                // (Bạn cần biết MaPhieuDK để quay lại)
                // (Tạm thời quay về Index)
                return RedirectToAction("Index");
            }

            return new ViewAsPdf("InChungNhan", model)
            {
                FileName = $"ChungNhanTiem_{model.HoTen.Replace(" ", "")}.pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait
            };
        }

        // (Đây là trang Lễ tân xem chi tiết các mũi đã tiêm)
        [HttpGet]
        public ActionResult ChiTietHoanThanh(int id) // id = MaPhieuTiem
        {
            ViewBag.Title = "Chi tiết Phiếu tiêm hoàn thành #" + id;
            try
            {
                // (SỬA) Dùng hàm GetChiTietPhieu của Bác sĩ tiêm để lấy data
                // (Giả sử tên BS không cần thiết ở đây)
                var model = dbTiemChung.GetChiTietPhieu(id, "Lễ tân");

                if (model == null)
                {
                    return HttpNotFound();
                }

                // Chỉ cho phép xem nếu đã Hoàn thành
                if (model.TrangThaiPhieuTiem != "Hoàn thành")
                {
                    TempData["ErrorMessage"] = "Phiếu này chưa hoàn thành tiêm.";
                    return RedirectToAction("HoanThanhTiem");
                }

                return View(model); // Trả về View: ChiTietHoanThanh.cshtml
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi tải chi tiết: " + ex.Message;
                return RedirectToAction("HoanThanhTiem");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiLichHen(int maPhieuTiem, int maPhieuDK, DateTime ngayMoi, string lyDo)
        {
            try
            {
                // Gọi hàm DB để cập nhật
                // Lưu ý: Vì bạn đã chuyển NgayHen xuống chi tiết, cần cập nhật tất cả chi tiết của phiếu này
                bool result = dbPhieuDK.UpdateNgayHen(maPhieuTiem, ngayMoi, lyDo); // Bạn cần viết hàm này trong DB

                if (result)
                {
                    TempData["SuccessMessage"] = $"Đã dời lịch hẹn sang ngày {ngayMoi:dd/MM/yyyy}.";

                    // (Tùy chọn) Gửi email thông báo cho khách hàng về lịch mới
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy phiếu hoặc lỗi cập nhật.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi dời lịch: " + ex.Message;
            }

            return RedirectToAction("ChiTietPhieu", new { id = maPhieuDK });
        }
    }
}