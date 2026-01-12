using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization; // <-- Thư viện BẮT BUỘC PHẢI CÓ
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Staff.Controllers
{
    // Kế thừa BaseStaffController để bảo vệ
    public class KhamSangLocController : BaseStaffController
    {
        private readonly TiemChungDB dbTiemChung = new TiemChungDB();
        private readonly KhamSangLocDB dbKSL = new KhamSangLocDB();
        private readonly PhieuDangKyDB dbPhieuDK = new PhieuDangKyDB();
        private readonly HoaDonDB dbHoaDon = new HoaDonDB();

        // Trong KhamSangLocController.cs

        //[HttpGet]
        //public ActionResult Index()
        //{
        //    ViewBag.Title = "Khám Sàng Lọc";

        //    // --- CODE ADO.NET THUẦN: LẤY THÔNG TIN HIỂN THỊ ---
        //    try
        //    {
        //        // 1. Lấy thông tin từ Session
        //        string maNV = Session["MaNV"] as string;
        //        string tenBacSi = Session["HoTen"] as string;

        //        int maCoSo = 0;
        //        if (Session["MaCoSo"] != null) int.TryParse(Session["MaCoSo"].ToString(), out maCoSo);

        //        int? maPhong = Session["MaPhong"] as int?;

        //        // 2. Khởi tạo giá trị mặc định
        //        string tenCoSo = "Chưa xác định";
        //        string diaChiCoSo = "";
        //        string tenPhong = "Chưa phân phòng";

        //        // 3. Kết nối DB để lấy tên Cơ sở và Phòng (Dùng chuỗi kết nối từ Web.config)
        //        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        //        using (SqlConnection conn = new SqlConnection(connStr))
        //        {
        //            conn.Open();

        //            // A. Query lấy Tên Cơ Sở
        //            string sqlCoSo = "SELECT TenCoSo, DiaChi FROM COSOTIEM WHERE MaCoSo = @MaCoSo";
        //            using (SqlCommand cmd = new SqlCommand(sqlCoSo, conn))
        //            {
        //                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
        //                using (SqlDataReader dr = cmd.ExecuteReader())
        //                {
        //                    if (dr.Read())
        //                    {
        //                        tenCoSo = dr["TenCoSo"].ToString();
        //                        diaChiCoSo = dr["DiaChi"].ToString();
        //                    }
        //                }
        //            }

        //            // B. Query lấy Tên Phòng (Nếu có mã phòng)
        //            if (maPhong.HasValue)
        //            {
        //                string sqlPhong = "SELECT TenPhong FROM PHONG WHERE MaPhong = @MaPhong";
        //                using (SqlCommand cmd = new SqlCommand(sqlPhong, conn))
        //                {
        //                    cmd.Parameters.AddWithValue("@MaPhong", maPhong.Value);
        //                    using (SqlDataReader dr = cmd.ExecuteReader())
        //                    {
        //                        if (dr.Read())
        //                        {
        //                            tenPhong = dr["TenPhong"].ToString();
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        // 4. Đẩy ra ViewBag
        //        ViewBag.MaBacSi = maNV;
        //        ViewBag.TenBacSi = tenBacSi;
        //        ViewBag.TenCoSo = tenCoSo;
        //        ViewBag.DiaChiCoSo = diaChiCoSo;
        //        ViewBag.TenPhong = tenPhong;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Gán mặc định nếu lỗi kết nối
        //        ViewBag.TenBacSi = Session["HoTen"] as string;
        //        ViewBag.TenCoSo = "VNVC System";
        //        ViewBag.TenPhong = "Phòng Khám";
        //        System.Diagnostics.Debug.WriteLine("Lỗi ADO.NET Header: " + ex.Message);
        //    }
        //    // ----------------------------------------

        //    // Phần lấy danh mục tiền sử giữ nguyên
        //    try
        //    {
        //        ViewBag.DanhMucTienSu = dbKSL.GetDanhMucTienSuYTe();
        //    }
        //    catch
        //    {
        //        ViewBag.DanhMucTienSu = new List<DanhMucTienSuYTe>();
        //    }

        //    return View();
        //}
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Khám Sàng Lọc";

            // --- CODE ADO.NET THUẦN: LẤY THÔNG TIN HIỂN THỊ ---
            try
            {
                // 1. Lấy thông tin từ Session
                string maNV = Session["MaNV"] as string;
                string tenBacSi = Session["HoTen"] as string;

                int maCoSo = 0;
                if (Session["MaCoSo"] != null) int.TryParse(Session["MaCoSo"].ToString(), out maCoSo);

                int? maPhong = Session["MaPhong"] as int?;

                // 2. Khởi tạo giá trị mặc định
                string tenCoSo = "Chưa xác định";
                string diaChiCoSo = "";
                string tenPhong = "Chưa phân phòng";

                // 3. Kết nối DB để lấy tên Cơ sở và Phòng (Dùng chuỗi kết nối từ Web.config)
                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // A. Query lấy Tên Cơ Sở
                    string sqlCoSo = "SELECT TenCoSo, DiaChi FROM COSOTIEM WHERE MaCoSo = @MaCoSo";
                    using (SqlCommand cmd = new SqlCommand(sqlCoSo, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                tenCoSo = dr["TenCoSo"].ToString();
                                diaChiCoSo = dr["DiaChi"].ToString();
                            }
                        }
                    }

                    // B. Query lấy Tên Phòng (Nếu có mã phòng)
                    if (maPhong.HasValue)
                    {
                        string sqlPhong = "SELECT TenPhong FROM PHONG WHERE MaPhong = @MaPhong";
                        using (SqlCommand cmd = new SqlCommand(sqlPhong, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaPhong", maPhong.Value);
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    tenPhong = dr["TenPhong"].ToString();
                                }
                            }
                        }
                    }
                }

                // 4. Đẩy ra ViewBag
                ViewBag.MaBacSi = maNV;
                ViewBag.TenBacSi = tenBacSi;
                ViewBag.TenCoSo = tenCoSo;
                ViewBag.DiaChiCoSo = diaChiCoSo;
                ViewBag.TenPhong = tenPhong;
            }
            catch (Exception ex)
            {
                // Gán mặc định nếu lỗi kết nối
                ViewBag.TenBacSi = Session["HoTen"] as string;
                ViewBag.TenCoSo = "VNVC System";
                ViewBag.TenPhong = "Phòng Khám";
                System.Diagnostics.Debug.WriteLine("Lỗi ADO.NET Header: " + ex.Message);
            }
            // ----------------------------------------

            // Phần lấy danh mục tiền sử giữ nguyên
            try
            {
                ViewBag.DanhMucTienSu = dbKSL.GetDanhMucTienSuYTe();
            }
            catch
            {
                ViewBag.DanhMucTienSu = new List<DanhMucTienSuYTe>();
            }

            // Ensure the view (and partial) always receive a non-null model.
            var model = new KhamSangLocSubmitModel
            {
                NgayKham = DateTime.Today,
                MaBacSiKham = Session["MaNV"] as string ?? string.Empty,
                MaKH = string.Empty,
                MaPhieu = 0
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(KhamSangLocSubmitModel model)
        {
            model.MaBacSiKham = Session["MaNV"] as string;

            // 1. Kiểm tra dữ liệu đầu vào
            if (!ModelState.IsValid)
            {
                // Nếu là request từ nút In (Ajax) -> Trả về lỗi JSON để hiện thông báo
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Dữ liệu nhập chưa đủ hoặc không hợp lệ." });
                }

                // Nếu submit thường -> Trả về View cũ
                ViewBag.Title = "Tìm kiếm KSL";
                ViewBag.DanhMucTienSu = dbKSL.GetDanhMucTienSuYTe();
                TempData["ErrorMessage"] = "Dữ liệu không hợp lệ. Vui lòng thử lại.";
                return View(model);
            }

            try
            {
                // 2. Lưu kết quả khám
                // Hàm SaveKhamSangLoc cần gán lại model.MaPhieu sau khi insert xong
                bool successKSL = dbKSL.SaveKhamSangLoc(model);

                if (successKSL)
                {
                    string message = "Đã lưu kết quả thành công.";

                    // Logic kiểm tra thanh toán & chuyển phòng tiêm
                    if (model.KetLuan == "Đủ điều kiện")
                    {
                        bool daThanhToan = dbKSL.KiemTraDaThanhToan(model.MaPhieu);
                        if (daThanhToan)
                        {
                            try
                            {
                                dbTiemChung.GanPhongTiem(model.MaPhieu);
                                message += " (Khách ĐÃ THANH TOÁN -> Chuyển sang phòng Tiêm)";
                            }
                            catch { /* Bỏ qua lỗi gán phòng nếu chỉ cần in */ }
                        }
                        else
                        {
                            message += " (Khách CHƯA THANH TOÁN -> Vui lòng qua quầy Thu ngân)";
                        }
                    }

                    // --- QUAN TRỌNG: TRẢ VỀ JSON CHO NÚT IN ---
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new
                        {
                            success = true,
                            maPhieu = model.MaPhieu, // Trả về ID mới để JS mở trang in
                            message = message
                        });
                    }
                    // -------------------------------------------

                    TempData["SuccessMessage"] = message;
                }
            }
            catch (Exception ex)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
                }
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("Index");
        }


        // ==========================================================
        // === CÁC ACTION AJAX HỖ TRỢ ===
        // ==========================================================

        // === AJAX 1: TÌM DANH SÁCH HẸN KHÁM (ĐÃ SỬA LỖI PARSE DATE) ===
        [HttpGet]
        public JsonResult SearchHenKham(string ngayHen) // Chỉ cần Ngày Hẹn
        {
            int maCoSo = (int)Session["MaCoSo"];

            // === SỬA ĐỔI 1: LẤY MaPhong TỪ SESSION ===
            int? maPhong = Session["MaPhong"] as int?;

            // Bác sĩ KSL bắt buộc phải có phòng
            if (!maPhong.HasValue)
            {
                return Json(new { success = false, message = "Lỗi: Tài khoản Bác sĩ này chưa được gán vào phòng khám nào." }, JsonRequestBehavior.AllowGet);
            }
            // === KẾT THÚC SỬA ĐỔI 1 ===

            DateTime ngayHenParsed;
            if (!DateTime.TryParseExact(ngayHen, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayHenParsed))
            {
                return Json(new { success = false, message = "Lỗi định dạng ngày gửi lên." }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                // === SỬA ĐỔI 2: Thêm tham số maPhong.Value vào hàm DB ===
                // (Giả định GetDanhSachHenKham giờ là: (ngayHen, maCoSo, maPhong))
                var results = dbKSL.GetDanhSachHenKham(ngayHenParsed, maCoSo, maPhong.Value);
                return Json(new { success = true, data = results }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi DB: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // === AJAX 2: LẤY TIỀN SỬ CŨ CỦA BỆNH NHÂN ===
        [HttpGet]
        public JsonResult GetTienSuBenhNhan(string maKH)
        {
            try
            {
                var results = dbKSL.GetTienSuBenhNhan(maKH);
                return Json(new { success = true, data = results }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // === AJAX 3 (MỚI): LẤY CHI TIẾT PHIẾU KHÁM ĐÃ LƯU BẰNG MaPhieu ===
        [HttpGet]
        public JsonResult GetPhieuKhamSangLoc(int maPhieu)
        {
            try
            {
                // Gọi Hàm 10 (mới)
                var phieuKham = dbKSL.GetChiTietPhieuKham(maPhieu);

                // phieuKham sẽ là null nếu không có, và JS sẽ tự xử lý
                return Json(new { success = true, data = phieuKham }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // =============================================================
        // === PHẦN MỚI: XỬ LÝ CHỈ ĐỊNH MŨI TIÊM (INSERT/DELETE/LIST) ===
        // =============================================================

        // 1. Lấy danh sách mũi tiêm đã chỉ định của Phiếu này
        // API 1: Lấy danh sách mũi tiêm đã chỉ định (Đã sửa query theo Schema mới nhất)
        // 1. Lấy danh sách mũi tiêm đã có trong phiếu (Dùng LEFT JOIN để không bị mất dữ liệu nếu Lô lỗi)
        [HttpGet]
        public JsonResult GetDanhSachMuiTiem(int maPhieu)
        {
            var list = new List<object>();
            string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Dùng LEFT JOIN để lấy cả những dòng chưa chọn thuốc (MaLo = NULL)
                    string query = @"
                SELECT 
                    CT.MaChiTietPhieuTiem, 
                    V.TenVacXin, 
                    CT.MaLo, 
                    V.Gia, 
                    CT.NgayTiem
                FROM CHI_TIET_PHIEU_TIEM CT
                LEFT JOIN LO_VACCINE L ON CT.MaLo = L.MaLo
                LEFT JOIN VACCINE V ON L.MaVaccine = V.MaVaccine
                WHERE CT.MaPhieu = @MaPhieu";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Chú ý xử lý DBNull để không bị crash
                            list.Add(new
                            {
                                MaChiTiet = dr["MaChiTietPhieuTiem"],
                                TenVacXin = dr["TenVacXin"] != DBNull.Value ? dr["TenVacXin"].ToString() : "",
                                MaLo = dr["MaLo"] != DBNull.Value ? dr["MaLo"].ToString() : "",
                                Gia = dr["Gia"] != DBNull.Value ? Convert.ToDecimal(dr["Gia"]) : 0,
                                DaTiem = dr["NgayTiem"] != DBNull.Value
                            });
                        }
                    }
                }
                return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // 2. Tìm kiếm Vaccine (Đảm bảo trả về đúng trường dữ liệu)
        [HttpGet] 
        public JsonResult SearchVaccine(string kw)
        {
            int maCoSo = (Session["MaCoSo"] as int?) ?? 0;
            try
            {
                // Gọi hàm tìm kiếm đã có trong TiemChungDB
                var data = dbKSL.SearchVaccineForDoctor(kw, maCoSo);
                return Json(new { success = true, data = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API 3: Thêm Vaccine
        [HttpPost]
        public JsonResult AddVaccine(int maPhieu, string maLo)
        {
            try
            {
                // Gọi hàm DB mới (Đã bao gồm logic tự động Update/Insert)
                bool ok = dbKSL.AddChiTietMuiTiem(maPhieu, maLo, DateTime.Today);
                if (ok) return Json(new { success = true });
                return Json(new { success = false, msg = "Lỗi DB." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        // API 4: Xóa Vaccine
        [HttpPost]
        public JsonResult RemoveVaccine(int id)
        {
            try
            {
                // Gọi hàm DB mới (Đã bao gồm logic tự động Delete/Nullify)
                bool ok = dbKSL.RemoveChiTietMuiTiem(id);
                if (ok) return Json(new { success = true });
                return Json(new { success = false, msg = "Không thể xóa." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }
        // =========================================================================
        // ACTION IN PHIẾU KHÁM (Dành cho việc in ấn sau khi Hoàn tất hoặc Hủy)
        // =========================================================================
        [HttpGet]
        public ActionResult InPhieuKham(int maPhieu)
        {
            // 1. Khởi tạo model để hứng dữ liệu
            var model = new PHIEUKHAMSANGLOC();

            // Các biến để hứng thông tin hiển thị thêm (Ngoài bảng PHIEUKHAMSANGLOC)
            string tenKhachHang = "";
            string ngaySinh = "";
            string gioiTinh = "";
            string diaChi = "";
            string tenBacSi = "";

            // 2. Kết nối CSDL để lấy dữ liệu chi tiết
            string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Câu truy vấn JOIN các bảng để lấy đầy đủ thông tin:
                // PHIEUKHAMSANGLOC -> PHIEUTIEM -> NGUOI_TIEM_DK -> KHACHHANG
                // PHIEUKHAMSANGLOC -> NHANVIEN (Bác sĩ)
                string query = @"
                    SELECT 
                        -- Thông tin phiếu khám
                        ksl.MaPhieu, ksl.NgayKham, ksl.ChieuCao, ksl.CanNang, ksl.Mach, 
                        ksl.HuyetAp, ksl.NhipTho, ksl.KetLuan, ksl.GhiChu, ksl.MaBacSiKham,
                        
                        -- Thông tin khách hàng
                        kh.HoTen AS TenKhachHang, 
                        kh.NgaySinh, 
                        kh.GioiTinh, 
                        kh.DiaChi,

                        -- Thông tin bác sĩ
                        nv.HoTen AS TenBacSi
                    FROM PHIEUKHAMSANGLOC ksl
                    JOIN PHIEUTIEM pt ON ksl.MaPhieu = pt.MaPhieu
                    JOIN NGUOI_TIEM_DK ntdk ON pt.MaNguoiDK = ntdk.MaNguoiDK
                    JOIN KHACHHANG kh ON ntdk.MaKH = kh.MaKH
                    LEFT JOIN NHANVIEN nv ON ksl.MaBacSiKham = nv.MaNV
                    WHERE ksl.MaPhieu = @MaPhieu";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // A. Đổ dữ liệu vào Model PHIEUKHAMSANGLOC
                            model.MaPhieu = Convert.ToInt32(dr["MaPhieu"]);

                            if (dr["NgayKham"] != DBNull.Value)
                                model.NgayKham = Convert.ToDateTime(dr["NgayKham"]);

                            if (dr["ChieuCao"] != DBNull.Value) model.ChieuCao = Convert.ToDecimal(dr["ChieuCao"]);
                            if (dr["CanNang"] != DBNull.Value) model.CanNang = Convert.ToDecimal(dr["CanNang"]);
                            if (dr["Mach"] != DBNull.Value) model.Mach = Convert.ToInt32(dr["Mach"]);
                            if (dr["NhipTho"] != DBNull.Value) model.NhipTho = Convert.ToInt32(dr["NhipTho"]);

                            model.HuyetAp = dr["HuyetAp"] != DBNull.Value ? dr["HuyetAp"].ToString() : "";
                            model.KetLuan = dr["KetLuan"] != DBNull.Value ? dr["KetLuan"].ToString() : "";
                            model.GhiChu = dr["GhiChu"] != DBNull.Value ? dr["GhiChu"].ToString() : "";
                            model.MaBacSiKham = dr["MaBacSiKham"] != DBNull.Value ? dr["MaBacSiKham"].ToString() : "";

                            // B. Đổ dữ liệu vào biến phụ (Khách hàng & Bác sĩ)
                            tenKhachHang = dr["TenKhachHang"].ToString();

                            if (dr["NgaySinh"] != DBNull.Value)
                            {
                                // Chỉ lấy Năm sinh hoặc Ngày/Tháng/Năm tùy nhu cầu
                                DateTime ns = Convert.ToDateTime(dr["NgaySinh"]);
                                ngaySinh = ns.ToString("yyyy") + " (" + (DateTime.Now.Year - ns.Year) + " tuổi)";
                            }

                            gioiTinh = dr["GioiTinh"] != DBNull.Value ? dr["GioiTinh"].ToString() : "";
                            diaChi = dr["DiaChi"] != DBNull.Value ? dr["DiaChi"].ToString() : "";
                            tenBacSi = dr["TenBacSi"] != DBNull.Value ? dr["TenBacSi"].ToString() : "Chưa xác định";
                        }
                        else
                        {
                            // Trường hợp không tìm thấy phiếu (VD: Truyền sai ID)
                            return Content("LỖI: Không tìm thấy dữ liệu phiếu khám sàng lọc #" + maPhieu);
                        }
                    }
                }
            }

            // 3. Truyền dữ liệu sang View thông qua ViewBag
            ViewBag.TenKhachHang = tenKhachHang;
            ViewBag.NamSinh = ngaySinh;
            ViewBag.GioiTinh = gioiTinh;
            ViewBag.DiaChi = diaChi;
            ViewBag.TenBacSi = tenBacSi;

            // 4. Trả về View in
            return View(model);
        }
    }
}