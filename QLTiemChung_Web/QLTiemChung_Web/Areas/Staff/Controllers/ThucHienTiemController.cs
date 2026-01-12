using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using QLTiemChung_Web.Services;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Staff.Controllers
{
    // Bác sĩ tiêm (MaChucVu = 5)
    public class ThucHienTiemController : BaseStaffController
    {
        private readonly TiemChungDB dbTiemChung = new TiemChungDB();
        private readonly KhamSangLocDB dbKSL = new KhamSangLocDB();
        private readonly PhieuDangKyDB dbPhieuDK = new PhieuDangKyDB();
        private readonly EmailService _emailService = new EmailService();

        // Trong ThucHienTiemController.cs

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Danh sách chờ tiêm";

            // --- 1. LẤY THÔNG TIN HIỂN THỊ (HEADER DASHBOARD) ---
            try
            {
                string maNV = Session["MaNV"] as string;
                string tenBacSi = Session["HoTen"] as string;

                int maCoSo = 0;
                if (Session["MaCoSo"] != null) int.TryParse(Session["MaCoSo"].ToString(), out maCoSo);

                int? maPhong = Session["MaPhong"] as int?;

                // Mặc định
                string tenCoSo = "Chưa xác định";
                string diaChiCoSo = "";
                string tenPhong = "Chưa phân phòng";

                // Query DB lấy tên (ADO.NET)
                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();
                    // Lấy Cơ sở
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
                    // Lấy Phòng
                    if (maPhong.HasValue)
                    {
                        string sqlPhong = "SELECT TenPhong FROM PHONG WHERE MaPhong = @MaPhong";
                        using (var cmd = new System.Data.SqlClient.SqlCommand(sqlPhong, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaPhong", maPhong.Value);
                            using (var dr = cmd.ExecuteReader())
                            {
                                if (dr.Read()) tenPhong = dr["TenPhong"].ToString();
                            }
                        }
                    }
                }

                ViewBag.MaBacSi = maNV;
                ViewBag.TenBacSi = tenBacSi;
                ViewBag.TenCoSo = tenCoSo;
                ViewBag.DiaChiCoSo = diaChiCoSo;
                ViewBag.TenPhong = tenPhong;
            }
            catch (Exception ex)
            {
                ViewBag.TenBacSi = Session["HoTen"] as string;
                System.Diagnostics.Debug.WriteLine("Lỗi Header Tiem Index: " + ex.Message);
            }
            // ----------------------------------------------------

            // --- 2. LẤY DANH SÁCH BỆNH NHÂN ---
            int maCoSoSS = (int)Session["MaCoSo"];
            int? maPhongSS = Session["MaPhong"] as int?;

            if (!maPhongSS.HasValue)
            {
                ViewBag.ErrorMessage = "Lỗi: Tài khoản Bác sĩ Tiêm này chưa được gán vào phòng nào.";
                return View(new List<DanhSachChoTiem_PhieuViewModel>());
            }

            try
            {
                var model = dbTiemChung.GetDanhSachChoTiem_TheoPhieu(maCoSoSS, DateTime.Today, maPhongSS.Value);
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi tải danh sách chờ: " + ex.Message;
                return View(new List<DanhSachChoTiem_PhieuViewModel>());
            }
        }


        // === (SỬA) GET: Staff/ThucHienTiem/ChiTietPhieu ===
        // (Trang chính để thực hiện tiêm)
        [HttpGet]
        public ActionResult ChiTietTiem(int id) // id = MaPhieuTiem
        {
            string tenBacSiTiem = Session["HoTen"] as string;

            try
            {
                // Sửa: Truyền tên BS vào hàm
                var model = dbTiemChung.GetChiTietPhieu(id, tenBacSiTiem);
                ViewBag.Title = $"Thực hiện tiêm - Phiếu #{id} - {model.BenhNhanInfo.HoTen}";

                // Lấy lỗi validation từ POST (nếu có)
                if (TempData["ModelStateError"] != null)
                {
                    ModelState.AddModelError("", TempData["ModelStateError"].ToString());
                }

                return View(model); // Trả về View "ChiTietPhieu.cshtml"
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi tải chi tiết phiếu tiêm: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HoanThanhMuiTiem(HoanThanhMuiTiemViewModel model)
        {
            string maBacSiTiem = Session["MaNV"] as string;

            if (!ModelState.IsValid)
            {
                // Các trường [Required] trong Model (MaChiTietPhieuTiem, MaPhieuTiem) bị lỗi
                TempData["ModelStateError"] = "Lỗi: Dữ liệu gửi đi không hợp lệ (thiếu mã).";
                return RedirectToAction("ChiTietTiem", new { id = model.MaPhieuTiem });
            }

            try
            {
                // BƯỚC 1: Lưu vào DB
                bool success = dbTiemChung.HoanThanhMotMui(
                    model.MaChiTietPhieuTiem,
                    maBacSiTiem,
                    model.TinhTrangSauTiem,
                    model.GhiChu,
                    model.MaPhieuTiem
                );

                if (success)
                {
                    TempData["SuccessMessage"] = $"Đã cập nhật mũi tiêm (ID: {model.MaChiTietPhieuTiem}).";

                    // === (SỬA) BƯỚC 2: GỬI EMAIL (CHỈ KHI CÓ TÌNH TRẠNG SAU TIÊM) ===
                    try
                    {
                        // (MỚI) CHỈ GỬI EMAIL NẾU TÌNH TRẠNG SAU TIÊM ĐÃ ĐƯỢC NHẬP
                        if (!string.IsNullOrWhiteSpace(model.TinhTrangSauTiem))
                        {
                            // Lấy thông tin đầy đủ để gửi email
                            var emailData = dbTiemChung.GetThongTinGuiEmail(model.MaChiTietPhieuTiem);
                            if (emailData != null && !string.IsNullOrEmpty(emailData.EmailKhachHang))
                            {
                                // Gán thông tin từ form
                                emailData.TinhTrangSauTiem = model.TinhTrangSauTiem;
                                emailData.GhiChu = model.GhiChu;

                                // Gọi dịch vụ gửi mail
                                _emailService.SendCompletionEmail(emailData);
                            }
                        }
                    }
                    catch (Exception exEmail)
                    {
                        // Nếu gửi email lỗi, chỉ log lại chứ không làm sập trang
                        // (Bạn có thể thêm code log lỗi ở đây)
                        // Ví dụ: System.Diagnostics.Debug.WriteLine("Lỗi gửi mail: " + exEmail.Message);
                    }
                    // === HẾT PHẦN GỬI EMAIL ===
                }
                else
                {
                    TempData["ErrorMessage"] = "Không thể cập nhật mũi tiêm.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi lưu kết quả: " + ex.Message;
            }

            // Luôn redirect về trang ChiTietTiem
            return RedirectToAction("ChiTietTiem", new { id = model.MaPhieuTiem });
        }
    }
}