using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web.DBContext
{
    public class KhachHangDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        // --- Lấy toàn bộ khách hàng theo trang ---
        public List<KhachHangDetailsViewModel> GetAll(int page = 1, int pageSize = 10)
        {
            List<KhachHangDetailsViewModel> list = new List<KhachHangDetailsViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // SỬA CÂU QUERY: Thêm "tk.PasswordHash"
                string query = @"
                    SELECT 
                        kh.*, 
                        tk.Username, tk.PasswordHash
                    FROM KHACHHANG kh
                    LEFT JOIN TAIKHOAN tk ON kh.MaTK = tk.MaTK
                    ORDER BY kh.MaKH
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Offset", (page - 1) * pageSize);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    KhachHang kh = new KhachHang
                    {
                        MaKH = dr["MaKH"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        MaNGH = dr["MaNGH"] != DBNull.Value ? dr["MaNGH"].ToString() : null,
                        MaTK = dr["MaTK"] != DBNull.Value ? (int?)Convert.ToInt32(dr["MaTK"]) : null,
                        CCCD = dr["CCCD"] != DBNull.Value ? dr["CCCD"].ToString() : null
                    };

                    TaiKhoan tk = null;
                    if (dr["Username"] != DBNull.Value)
                    {
                        tk = new TaiKhoan
                        {
                            MaTK = kh.MaTK.Value,
                            Username = dr["Username"].ToString(),
                            // THÊM DÒNG NÀY:
                            PasswordHash = dr["PasswordHash"] != DBNull.Value ? dr["PasswordHash"].ToString() : null
                        };
                    }

                    list.Add(new KhachHangDetailsViewModel
                    {
                        KhachHang = kh,
                        TaiKhoan = tk
                    });
                }
            }
            return list;
        }

        // --- Lấy tổng số khách hàng để phân trang ---
        public int GetCount()
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM KHACHHANG", conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }


        // --- Lấy thông tin 1 khách hàng theo mã ---
        public KhachHang GetById(string maKH)
        {
            KhachHang kh = null;
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM KHACHHANG WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH.Trim());

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    kh = new KhachHang
                    {
                        MaKH = dr["MaKH"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        MaNGH = dr["MaNGH"] != DBNull.Value ? dr["MaNGH"].ToString() : null,
                        CCCD = dr["CCCD"] != DBNull.Value ? dr["CCCD"].ToString() : null,
                        MaTK = dr["MaTK"] != DBNull.Value ? (int?)Convert.ToInt32(dr["MaTK"]) : null
                    };
                }
            }
            return kh;
        }

        // --- Lấy người giám hộ theo mã ---
        public NguoiGiamHo GetNguoiGiamHoById(string maNGH)
        {
            if (string.IsNullOrEmpty(maNGH)) return null;

            NguoiGiamHo ngh = null;
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM NGUOIGIAMHO WHERE MaNGH = @MaNGH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNGH", maNGH);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    ngh = new NguoiGiamHo
                    {
                        MaNGH = dr["MaNGH"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        NgaySinh = dr["NgaySinh"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(dr["NgaySinh"]) : null,
                        GioiTinh = dr["GioiTinh"].ToString(),
                        SDT = dr["SDT"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        MoiQuanHe = dr["MoiQuanHe"].ToString()
                    };
                }
            }
            return ngh;
        }

        // --- Lấy lịch sử tiêm ---
        public List<HoSoTiem> GetLichSuTiem(string maKH)
        {
            List<HoSoTiem> list = new List<HoSoTiem>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
        SELECT 
            -- Ưu tiên lấy ngày đã tiêm, nếu chưa tiêm lấy ngày hẹn
            ISNULL(ctp.NgayTiem, ctp.NgayHen) AS NgayTiem, 
            
            ctp.MuiThuMay,
            cs.TenCoSo AS CoSoTiem,
            v.TenVacXin,
            
            -- Hiển thị tình trạng sau tiêm hoặc trạng thái chung
            ISNULL(ctp.TinhTrangSauTiem, pt.TrangThai) AS TinhTrangSauTiem
            
        FROM NGUOI_TIEM_DK nt
        INNER JOIN PHIEUTIEM pt ON nt.MaNguoiDK = pt.MaNguoiDK
        INNER JOIN CHI_TIET_PHIEU_TIEM ctp ON pt.MaPhieu = ctp.MaPhieu
        INNER JOIN LO_VACCINE l ON ctp.MaLo = l.MaLo
        INNER JOIN VACCINE v ON l.MaVaccine = v.MaVaccine
        INNER JOIN COSOTIEM cs ON pt.MaCoSo = cs.MaCoSo
        WHERE nt.MaKH = @MaKH
        ORDER BY NgayTiem DESC"; // Sắp xếp mới nhất lên đầu

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    HoSoTiem hs = new HoSoTiem
                    {
                        NgayTiem = Convert.ToDateTime(dr["NgayTiem"]),
                        TenVacXin = dr["TenVacXin"].ToString(),
                        MuiThuMay = dr["MuiThuMay"] != DBNull.Value ? Convert.ToInt32(dr["MuiThuMay"]) : 0,
                        CoSoTiem = dr["CoSoTiem"].ToString(),
                        TinhTrangSauTiem = dr["TinhTrangSauTiem"]?.ToString() ?? "Chưa cập nhật"
                    };
                    list.Add(hs);
                }
            }
            return list;
        }

        // --- Xóa khách hàng ---
        public bool Delete(string maKH)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                int? maTK = null;
                string queryCheck = "SELECT MaTK FROM KHACHHANG WHERE MaKH = @MaKH";
                SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                cmdCheck.Parameters.AddWithValue("@MaKH", maKH);

                // Dùng ExecuteScalar để lấy 1 giá trị duy nhất
                object result = cmdCheck.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    maTK = (int?)result;
                }

                // Bước 2: Xoá khách hàng (giống code cũ của bạn)
                string queryKh = "DELETE FROM KHACHHANG WHERE MaKH = @MaKH";
                SqlCommand cmdKh = new SqlCommand(queryKh, conn);
                cmdKh.Parameters.AddWithValue("@MaKH", maKH);
                int rows = cmdKh.ExecuteNonQuery();

                if (rows == 0)
                {
                    // Không tìm thấy khách hàng nào để xoá
                    return false;
                }

                // Bước 3: Nếu xoá KH thành công (rows > 0) VÀ khách hàng này có MaTK
                if (maTK.HasValue)
                {
                    try
                    {
                        // Thì tiến hành xoá TAIKHOAN
                        string queryTk = "DELETE FROM TAIKHOAN WHERE MaTK = @MaTK";
                        SqlCommand cmdTk = new SqlCommand(queryTk, conn);
                        cmdTk.Parameters.AddWithValue("@MaTK", maTK.Value);
                        cmdTk.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Ghi log lỗi ở đây (ví dụ: Log.Error(ex.Message))
                        // CẢNH BÁO: Khách hàng đã bị xoá, nhưng tài khoản xoá lỗi và VẪN CÒN.
                        // Đây chính là rủi ro khi không dùng Transaction.
                    }
                }

                return true; // Xoá KHACHHANG thành công
            }
        }

        public bool Create(KhachHang kh, NguoiGiamHo ngh = null, TaiKhoan tk = null) // Thêm tham số TaiKhoan
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1. THÊM TÀI KHOẢN (NẾU CÓ)
                    if (tk != null)
                    {
                        string queryTk = @"
                            INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) 
                            OUTPUT INSERTED.MaTK 
                            VALUES (@Username, @Password, 1)"; // Lưu plain text vào PasswordHash
                        SqlCommand cmdTk = new SqlCommand(queryTk, conn, tran);
                        cmdTk.Parameters.AddWithValue("@Username", tk.Username);
                        cmdTk.Parameters.AddWithValue("@Password", tk.PasswordHash); // PasswordHash giờ chứa plain text

                        // Lấy MaTK vừa insert
                        object insertedMaTK = cmdTk.ExecuteScalar();
                        if (insertedMaTK != null && insertedMaTK != DBNull.Value)
                        {
                            kh.MaTK = Convert.ToInt32(insertedMaTK); // Gán MaTK cho khách hàng
                        }
                        else
                        {
                            throw new Exception("Không thể tạo tài khoản."); // Nếu không lấy được MaTK -> lỗi
                        }
                    }

                    // 2. THÊM NGƯỜI GIÁM HỘ (NẾU CÓ)
                    if (ngh != null)
                    {
                        string queryNgh = @"
                            INSERT INTO NGUOIGIAMHO (MaNGH, HoTen, NgaySinh, GioiTinh, SDT, DiaChi, MoiQuanHe)
                            VALUES (@MaNGH, @HoTen, @NgaySinh, @GioiTinh, @SDT, @DiaChi, @MoiQuanHe)";
                        SqlCommand cmdNgh = new SqlCommand(queryNgh, conn, tran);
                        cmdNgh.Parameters.AddWithValue("@MaNGH", ngh.MaNGH);
                        cmdNgh.Parameters.AddWithValue("@HoTen", ngh.HoTen);
                        cmdNgh.Parameters.AddWithValue("@NgaySinh", (object)ngh.NgaySinh ?? DBNull.Value);
                        cmdNgh.Parameters.AddWithValue("@GioiTinh", (object)ngh.GioiTinh ?? DBNull.Value); // Chấp nhận NULL
                        cmdNgh.Parameters.AddWithValue("@SDT", (object)ngh.SDT ?? DBNull.Value);
                        cmdNgh.Parameters.AddWithValue("@DiaChi", (object)ngh.DiaChi ?? DBNull.Value);
                        cmdNgh.Parameters.AddWithValue("@MoiQuanHe", (object)ngh.MoiQuanHe ?? DBNull.Value);
                        cmdNgh.ExecuteNonQuery();

                        kh.MaNGH = ngh.MaNGH; // Gán MaNGH cho khách hàng
                    }

                    // 3. THÊM KHÁCH HÀNG
                    string queryKh = @"
                        INSERT INTO KHACHHANG (MaKH, HoTen, CCCD, SDT, Email, NgaySinh, GioiTinh, DiaChi, MaTK, MaNGH)
                        VALUES (@MaKH, @HoTen, @CCCD, @SDT, @Email, @NgaySinh, @GioiTinh, @DiaChi, @MaTK, @MaNGH)";
                    SqlCommand cmdKh = new SqlCommand(queryKh, conn, tran);
                    cmdKh.Parameters.AddWithValue("@MaKH", kh.MaKH);
                    cmdKh.Parameters.AddWithValue("@HoTen", kh.HoTen);
                    cmdKh.Parameters.AddWithValue("@CCCD", (object)kh.CCCD ?? DBNull.Value); // Chấp nhận NULL
                    cmdKh.Parameters.AddWithValue("@SDT", (object)kh.SDT ?? DBNull.Value);
                    cmdKh.Parameters.AddWithValue("@Email", (object)kh.Email ?? DBNull.Value);
                    cmdKh.Parameters.AddWithValue("@NgaySinh", kh.NgaySinh);
                    cmdKh.Parameters.AddWithValue("@GioiTinh", kh.GioiTinh);
                    cmdKh.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
                    cmdKh.Parameters.AddWithValue("@MaTK", (object)kh.MaTK ?? DBNull.Value); // Có thể null nếu ko tạo TK
                    cmdKh.Parameters.AddWithValue("@MaNGH", (object)kh.MaNGH ?? DBNull.Value); // Có thể null nếu ko có NGH

                    int rows = cmdKh.ExecuteNonQuery();

                    tran.Commit(); // Hoàn tất nếu không có lỗi
                    return rows > 0;
                }
                catch (Exception ex) // Bắt lỗi để Rollback
                {
                    tran.Rollback(); // Hoàn tác tất cả thay đổi nếu có lỗi
                    // Ghi log lỗi ở đây nếu cần
                    // Log.Error("Lỗi khi tạo khách hàng: " + ex.ToString());
                    throw; // Ném lại lỗi để Controller biết và báo cho người dùng
                }
            }
        }
        
        public string GenerateNextMaKH()
        {
            string lastMaKH = null;
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT TOP 1 MaKH FROM KHACHHANG ORDER BY MaKH DESC", conn);
                lastMaKH = cmd.ExecuteScalar() as string;
            }

            if (string.IsNullOrEmpty(lastMaKH))
                return "KH0001";

            int num = int.Parse(lastMaKH.Substring(2)) + 1;
            return "KH" + num.ToString("D4"); // D4 để luôn 4 chữ số
        }

        public string GenerateNextMaNGH()
        {
            string lastMaNGH = null;
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT TOP 1 MaNGH FROM NGUOIGIAMHO ORDER BY MaNGH DESC", conn);
                lastMaNGH = cmd.ExecuteScalar() as string;
            }

            if (string.IsNullOrEmpty(lastMaNGH))
                return "NGH0001";

            int num = int.Parse(lastMaNGH.Substring(3)) + 1;
            return "NGH" + num.ToString("D4");
        }

        public List<KhachHangDetailsViewModel> Search(string keyword)
        {
            List<KhachHangDetailsViewModel> list = new List<KhachHangDetailsViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // SỬA LẠI QUERY CHO ĐÚNG CHỨC NĂNG TÌM KIẾM (thêm WHERE, bỏ OFFSET)
                string query = @"
                    SELECT 
                        kh.*, 
                        tk.Username, tk.PasswordHash
                    FROM KHACHHANG kh
                    LEFT JOIN TAIKHOAN tk ON kh.MaTK = tk.MaTK
                    WHERE kh.MaKH LIKE @kw OR kh.HoTen LIKE @kw OR kh.SDT LIKE @kw";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    // 1. Tạo đối tượng KhachHang (model DB)
                    KhachHang kh = new KhachHang
                    {
                        MaKH = dr["MaKH"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                        GioiTinh = dr["GioiTinh"].ToString(),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        MaNGH = dr["MaNGH"] != DBNull.Value ? dr["MaNGH"].ToString() : null,
                        MaTK = dr["MaTK"] != DBNull.Value ? (int?)Convert.ToInt32(dr["MaTK"]) : null,
                        CCCD = dr["CCCD"] != DBNull.Value ? dr["CCCD"].ToString() : null
                    };

                    // 2. Tạo đối tượng TaiKhoan (nếu có)
                    TaiKhoan tk = null;
                    if (dr["Username"] != DBNull.Value)
                    {
                        tk = new TaiKhoan
                        {
                            MaTK = kh.MaTK.Value,
                            Username = dr["Username"].ToString(),
                            PasswordHash = dr["PasswordHash"] != DBNull.Value ? dr["PasswordHash"].ToString() : null
                        };
                    }

                    // 3. Đóng gói vào ViewModel
                    list.Add(new KhachHangDetailsViewModel
                    {
                        KhachHang = kh,
                        TaiKhoan = tk
                    });
                }
            }
            return list;
        }

        // === SỬA 1: Thêm tham số TaiKhoan tk = null ===
        public bool Update(KhachHang kh, NguoiGiamHo ngh, TaiKhoan tk = null)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // --- PHẦN 1: XỬ LÝ NGƯỜI GIÁM HỘ (NGH) ---
                    // (Toàn bộ logic NGH của bạn ở đây là chính xác, giữ nguyên)
                    string oldMaNGH = null;
                    SqlCommand cmdGetOldNGH = new SqlCommand("SELECT MaNGH FROM KHACHHANG WHERE MaKH = @MaKH", conn, tran);
                    cmdGetOldNGH.Parameters.AddWithValue("@MaKH", kh.MaKH);
                    var result = cmdGetOldNGH.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        oldMaNGH = result.ToString();
                    }

                    if (ngh != null)
                    {
                        SqlCommand cmdCheckNGH = new SqlCommand("SELECT COUNT(*) FROM NGUOIGIAMHO WHERE MaNGH = @MaNGH", conn, tran);
                        cmdCheckNGH.Parameters.AddWithValue("@MaNGH", ngh.MaNGH);
                        bool nghExists = (int)cmdCheckNGH.ExecuteScalar() > 0;

                        if (nghExists)
                        {
                            // --- UPDATE NGUOIGIAMHO ---
                            string queryNgh = @"UPDATE NGUOIGIAMHO SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, SDT = @SDT, DiaChi = @DiaChi, MoiQuanHe = @MoiQuanHe WHERE MaNGH = @MaNGH";
                            SqlCommand cmdNgh = new SqlCommand(queryNgh, conn, tran);
                            cmdNgh.Parameters.AddWithValue("@MaNGH", ngh.MaNGH);
                            cmdNgh.Parameters.AddWithValue("@HoTen", ngh.HoTen);
                            cmdNgh.Parameters.AddWithValue("@NgaySinh", (object)ngh.NgaySinh ?? DBNull.Value);
                            // Dùng (object) ?? DBNull.Value thay vì ?? "" để an toàn hơn cho CSDL
                            cmdNgh.Parameters.AddWithValue("@GioiTinh", (object)ngh.GioiTinh ?? DBNull.Value);
                            cmdNgh.Parameters.AddWithValue("@SDT", (object)ngh.SDT ?? DBNull.Value);
                            cmdNgh.Parameters.AddWithValue("@DiaChi", (object)ngh.DiaChi ?? DBNull.Value);
                            cmdNgh.Parameters.AddWithValue("@MoiQuanHe", (object)ngh.MoiQuanHe ?? DBNull.Value);
                            cmdNgh.ExecuteNonQuery();
                        }
                        else
                        {
                            // --- INSERT NGUOIGIAMHO MỚI ---
                            string queryNgh = @"INSERT INTO NGUOIGIAMHO (MaNGH, HoTen, NgaySinh, GioiTinh, SDT, DiaChi, MoiQuanHe) VALUES (@MaNGH, @HoTen, @NgaySinh, @GioiTinh, @SDT, @DiaChi, @MoiQuanHe)";
                            SqlCommand cmdNgh = new SqlCommand(queryNgh, conn, tran);
                            cmdNgh.Parameters.AddWithValue("@MaNGH", ngh.MaNGH);
                            cmdNgh.Parameters.AddWithValue("@HoTen", ngh.HoTen);
                            cmdNgh.Parameters.AddWithValue("@NgaySinh", (object)ngh.NgaySinh ?? DBNull.Value);
                            cmdNgh.Parameters.AddWithValue("@GioiTinh", (object)ngh.GioiTinh ?? DBNull.Value);
                            cmdNgh.Parameters.AddWithValue("@SDT", (object)ngh.SDT ?? DBNull.Value);
                            cmdNgh.Parameters.AddWithValue("@DiaChi", (object)ngh.DiaChi ?? DBNull.Value);
                            cmdNgh.Parameters.AddWithValue("@MoiQuanHe", (object)ngh.MoiQuanHe ?? DBNull.Value);
                            cmdNgh.ExecuteNonQuery();
                        }
                        kh.MaNGH = ngh.MaNGH;
                    }
                    else
                    {
                        // --- TRƯỜNG HỢP 4 (VẪN RẤT CẦN THIẾT) ---
                        kh.MaNGH = null;
                        // (Tùy chọn: Xóa NGH mồ côi (oldMaNGH) nếu bạn muốn)
                    }
                    // --- KẾT THÚC PHẦN 1 (NGH) ---


                    // === SỬA 2: BỔ SUNG PHẦN XỬ LÝ TÀI KHOẢN (TK) ===
                    if (tk != null)
                    {
                        // TH 1: Tài khoản đã tồn tại (MaTK > 0) -> UPDATE
                        if (tk.MaTK > 0)
                        {
                            string queryTk = @"
                        UPDATE TAIKHOAN SET
                            Username = @Username,
                            PasswordHash = @Password,
                            IsActive = @IsActive
                        WHERE MaTK = @MaTK";

                            SqlCommand cmdTk = new SqlCommand(queryTk, conn, tran);
                            cmdTk.Parameters.AddWithValue("@Username", tk.Username);
                            cmdTk.Parameters.AddWithValue("@Password", tk.PasswordHash); // PasswordHash này đã được xử lý ở Controller (nếu rỗng là giữ pass cũ)
                            cmdTk.Parameters.AddWithValue("@IsActive", tk.IsActive);
                            cmdTk.Parameters.AddWithValue("@MaTK", tk.MaTK);

                            cmdTk.ExecuteNonQuery();
                            kh.MaTK = tk.MaTK; // Gán MaTK vào khách hàng
                        }
                        // TH 2: Tài khoản mới (MaTK=0) và có nhập mật khẩu -> INSERT
                        else if (tk.MaTK == 0 && !string.IsNullOrWhiteSpace(tk.PasswordHash))
                        {
                            string queryTkInsert = @"
                        INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) 
                        OUTPUT INSERTED.MaTK 
                        VALUES (@Username, @Password, @IsActive)";

                            SqlCommand cmdTkInsert = new SqlCommand(queryTkInsert, conn, tran);
                            cmdTkInsert.Parameters.AddWithValue("@Username", tk.Username);
                            cmdTkInsert.Parameters.AddWithValue("@Password", tk.PasswordHash);
                            cmdTkInsert.Parameters.AddWithValue("@IsActive", tk.IsActive);

                            object insertedMaTK = cmdTkInsert.ExecuteScalar();
                            if (insertedMaTK != null && insertedMaTK != DBNull.Value)
                            {
                                kh.MaTK = Convert.ToInt32(insertedMaTK); // Gán MaTK mới vào khách hàng
                            }
                            else
                            {
                                throw new Exception("Không thể tạo tài khoản mới.");
                            }
                        }
                    }
                    // === KẾT THÚC SỬA 2 ===


                    // --- SỬA 3: CẬP NHẬT LẠI QUERY CHO KHÁCH HÀNG ---
                    string queryKh = @"
                UPDATE KHACHHANG SET
                    HoTen = @HoTen, 
                    CCCD = @CCCD, 
                    SDT = @SDT, 
                    Email = @Email, 
                    NgaySinh = @NgaySinh, 
                    GioiTinh = @GioiTinh, 
                    DiaChi = @DiaChi, 
                    MaNGH = @MaNGH,
                    MaTK = @MaTK  -- Bổ sung MaTK
                WHERE MaKH = @MaKH";

                    SqlCommand cmdKh = new SqlCommand(queryKh, conn, tran);
                    cmdKh.Parameters.AddWithValue("@MaKH", kh.MaKH);
                    cmdKh.Parameters.AddWithValue("@HoTen", kh.HoTen);
                    cmdKh.Parameters.AddWithValue("@CCCD", (object)kh.CCCD ?? DBNull.Value);
                    cmdKh.Parameters.AddWithValue("@SDT", (object)kh.SDT ?? DBNull.Value);
                    cmdKh.Parameters.AddWithValue("@Email", (object)kh.Email ?? DBNull.Value);
                    cmdKh.Parameters.AddWithValue("@NgaySinh", kh.NgaySinh);
                    cmdKh.Parameters.AddWithValue("@GioiTinh", (object)kh.GioiTinh ?? DBNull.Value);
                    cmdKh.Parameters.AddWithValue("@DiaChi", (object)kh.DiaChi ?? DBNull.Value);
                    cmdKh.Parameters.AddWithValue("@MaNGH", (object)kh.MaNGH ?? DBNull.Value);
                    // === SỬA 4: Thêm tham số MaTK ===
                    cmdKh.Parameters.AddWithValue("@MaTK", (object)kh.MaTK ?? DBNull.Value);

                    int rows = cmdKh.ExecuteNonQuery();

                    tran.Commit();
                    return rows > 0;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // === HÀM KIỂM TRA USERNAME TỒN TẠI ===
        public bool UsernameExists(string username)
        {
            if (string.IsNullOrEmpty(username)) return false;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT COUNT(1) FROM TAIKHOAN WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public bool UsernameExistsForAnotherAccount(string username, int currentMaTK)
        {
            if (string.IsNullOrEmpty(username)) return false;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // Kiểm tra xem username này có tồn tại VÀ MaTK không phải là của tài khoản hiện tại
                string query = "SELECT COUNT(1) FROM TAIKHOAN WHERE Username = @Username AND MaTK != @MaTK";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@MaTK", currentMaTK); // ID của tài khoản đang sửa

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public TaiKhoan GetTaiKhoanByMaTK(int? maTK)
        {
            // Nếu không có MaTK thì không cần tìm
            if (maTK == null || maTK == 0) return null;

            TaiKhoan tk = null;
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM TAIKHOAN WHERE MaTK = @MaTK";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTK", maTK.Value);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    tk = new TaiKhoan
                    {
                        MaTK = Convert.ToInt32(dr["MaTK"]),
                        Username = dr["Username"].ToString(),
                        // Lấy cả mật khẩu (đang là plain text)
                        PasswordHash = dr["PasswordHash"].ToString(),
                        IsActive = Convert.ToBoolean(dr["IsActive"]),
                        CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                    };
                }
            }
            return tk;
        }

        public KhachHang SearchKhachHangBySdtAndNgaySinh(string sdt, DateTime ngaySinh)
        {
            KhachHang kh = null;
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM KHACHHANG WHERE SDT = @SDT AND CAST(NgaySinh AS DATE) = @NgaySinh";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SDT", sdt.Trim());
                cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh.Date);
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        kh = new KhachHang
                        {
                            MaKH = dr["MaKH"].ToString().Trim(),
                            HoTen = dr["HoTen"].ToString(),
                            CCCD = dr["CCCD"]?.ToString(),
                            SDT = dr["SDT"]?.ToString(),
                            Email = dr["Email"]?.ToString(),
                            NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"]?.ToString(),
                            DiaChi = dr["DiaChi"]?.ToString()
                        };
                    }
                }
            }
            return kh;
        }


        // Đã bỏ tham số int daysAhead vì bạn muốn cố định 3 ngày
        public List<LichHenSapToiViewModel> GetLichHenSapToiByMaKH_3Day(string maKH)
        {
            var list = new List<LichHenSapToiViewModel>();

            // Sửa câu query: Thay tham số @DaysAhead bằng số 3 trực tiếp
            string query = @"
        SELECT 
            V.TenVacXin, 
            CTPT.NgayHen, 
            CS.TenCoSo, 
            CTPT.MuiThuMay
        FROM PHIEUTIEM PT
        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
        JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
        JOIN COSOTIEM CS ON PT.MaCoSo = CS.MaCoSo
        JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu 
        LEFT JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
        LEFT JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine

        WHERE KH.MaKH = @MaKH 
          AND PT.TrangThai = N'Đang thực hiện'
          -- Lọc ngay tại DB: Lớn hơn hôm nay VÀ nhỏ hơn hoặc bằng 3 ngày tới
          AND CTPT.NgayHen >= CAST(GETDATE() AS DATE) 
          AND CTPT.NgayHen <= DATEADD(day, 3, CAST(GETDATE() AS DATE)) 
        
        ORDER BY CTPT.NgayHen ASC
    ";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                // Đã xóa dòng cmd.Parameters.AddWithValue("@DaysAhead", ...);

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        DateTime? ngayHen = dr["NgayHen"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["NgayHen"]);

                        if (ngayHen.HasValue)
                        {
                            list.Add(new LichHenSapToiViewModel
                            {
                                TenVaccine = dr["TenVacXin"] == DBNull.Value ? "Chưa xác định" : dr["TenVacXin"].ToString(),
                                NgayHen = ngayHen.Value,
                                CoSoTiem = dr["TenCoSo"].ToString(),
                                MuiThuMay = dr["MuiThuMay"] == DBNull.Value ? 1 : Convert.ToInt32(dr["MuiThuMay"])
                            });
                        }
                    }
                }
            }
            return list;
        }
        // =======================Lấy ProfileViewModel cho khách hàng đang đăng nhập=========================
        public ProfileViewModel GetProfileByMaKH(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH)) return null;

            using (var conn = new SqlConnection(connectStr))
            {
                string query = @"
            SELECT MaKH, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, CCCD
            FROM KHACHHANG
            WHERE MaKH = @MaKH";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH.Trim());

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new ProfileViewModel
                        {
                            MaKH = dr["MaKH"].ToString().Trim(),
                            HoTen = dr["HoTen"].ToString(),
                            NgaySinh = dr["NgaySinh"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"] == DBNull.Value ? null : dr["GioiTinh"].ToString(),
                            SDT = dr["SDT"] == DBNull.Value ? null : dr["SDT"].ToString(),
                            Email = dr["Email"] == DBNull.Value ? null : dr["Email"].ToString(),
                            DiaChi = dr["DiaChi"] == DBNull.Value ? null : dr["DiaChi"].ToString(),
                            CCCD = dr["CCCD"] == DBNull.Value ? null : dr["CCCD"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        // Lưu lại thông tin profile
        public void SaveProfile(string maKH, ProfileViewModel model)
        {
            if (string.IsNullOrWhiteSpace(maKH) || model == null)
                throw new ArgumentException("MaKH hoặc model không hợp lệ.");

            using (var conn = new SqlConnection(connectStr))
            {
                string query = @"
            UPDATE KHACHHANG SET
                HoTen   = @HoTen,
                NgaySinh = @NgaySinh,
                GioiTinh = @GioiTinh,
                SDT     = @SDT,
                Email   = @Email,
                DiaChi  = @DiaChi,
                CCCD    = @CCCD
            WHERE MaKH = @MaKH";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH.Trim());
                cmd.Parameters.AddWithValue("@HoTen", (object)model.HoTen ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgaySinh", (object)model.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", (object)model.GioiTinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SDT", (object)model.SDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)model.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiaChi", (object)model.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CCCD", (object)model.CCCD ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        // Đổi mật khẩu cho khách hàng đang đăng nhập
        public bool ChangePasswordForKhachHang(string maKH, string currentPassword, string newPassword, out string errorMessage)
        {
            errorMessage = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                string queryGet = @"
            SELECT tk.MaTK, tk.PasswordHash
            FROM KHACHHANG kh
            JOIN TAIKHOAN tk ON kh.MaTK = tk.MaTK
            WHERE kh.MaKH = @MaKH";

                SqlCommand cmdGet = new SqlCommand(queryGet, conn);
                cmdGet.Parameters.AddWithValue("@MaKH", maKH);

                int maTK = 0;
                string currentPasswordInDb = null;

                using (SqlDataReader dr = cmdGet.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        errorMessage = "Không tìm thấy tài khoản.";
                        return false;
                    }

                    maTK = Convert.ToInt32(dr["MaTK"]);
                    currentPasswordInDb = dr["PasswordHash"]?.ToString();
                }

                if (!string.Equals(currentPasswordInDb, currentPassword ?? ""))
                {
                    errorMessage = "Mật khẩu hiện tại không đúng.";
                    return false;
                }

                string queryUpdate = "UPDATE TAIKHOAN SET PasswordHash = @NewPassword WHERE MaTK = @MaTK";
                SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn);
                cmdUpdate.Parameters.AddWithValue("@NewPassword", newPassword);
                cmdUpdate.Parameters.AddWithValue("@MaTK", maTK);

                int rows = cmdUpdate.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "Không thể cập nhật mật khẩu.";
                    return false;
                }

                return true;
            }
        }
        public List<NguoiTiemLichSuViewModel> GetNguoiTiemCuaKhachHang(string maKH)
        {
            var result = new List<NguoiTiemLichSuViewModel>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1. Kiểm tra KH này có từng LẬP phiếu đăng ký nào không
                string checkSql = "SELECT COUNT(*) FROM PHIEUDANGKY WHERE MaKHDK = @MaKH";
                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@MaKH", maKH);
                    bool isOwner = (int)checkCmd.ExecuteScalar() > 0;

                    string sql;

                    if (isOwner)
                    {
                        // 👉 Nếu là người lập phiếu:
                        //    - Lấy tất cả người trong các phiếu họ lập
                        //    - UNION thêm chính họ (Bản thân) để chắc chắn luôn có
                        sql = @"
                    SELECT DISTINCT
                        kh.MaKH,
                        CASE 
                            WHEN kh.MaKH = @MaKH THEN kh.HoTen + N' (Bản thân)'
                            ELSE kh.HoTen
                        END AS HoTenHienThi
                    FROM PHIEUDANGKY pdk
                    JOIN NGUOI_TIEM_DK ndk ON ndk.MaPhieuDK = pdk.MaPhieuDK
                    JOIN KHACHHANG kh      ON kh.MaKH = ndk.MaKH
                    WHERE pdk.MaKHDK = @MaKH

                    UNION

                    SELECT 
                        kh.MaKH,
                        kh.HoTen + N' (Bản thân)' AS HoTenHienThi
                    FROM KHACHHANG kh
                    WHERE kh.MaKH = @MaKH

                    ORDER BY HoTenHienThi";
                    }
                    else
                    {
                        // 👉 Nếu không lập phiếu: chỉ cho xem chính mình
                        sql = @"
                    SELECT 
                        kh.MaKH,
                        kh.HoTen + N' (Bản thân)' AS HoTenHienThi
                    FROM KHACHHANG kh
                    WHERE kh.MaKH = @MaKH
                    ORDER BY HoTenHienThi";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", maKH);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                result.Add(new NguoiTiemLichSuViewModel
                                {
                                    MaKH = dr["MaKH"].ToString(),
                                    HoTenHienThi = dr["HoTenHienThi"].ToString()
                                });
                            }
                        }
                    }
                }
            }

            return result;
        }
        public List<LichSuTiemItemViewModel> GetLichSuTiemByMaKH(string maKHTiem)
        {
            var list = new List<LichSuTiemItemViewModel>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                string sql = @"
            SELECT 
                v.TenVacXin,
                ct.NgayTiem AS NgayTiem,
                ct.MuiThuMay,
                cs.TenCoSo + N', ' + ISNULL(cs.TinhThanhPho, cs.DiaChi) AS DiaDiem
            FROM PHIEUTIEM pt
            JOIN NGUOI_TIEM_DK ndk        ON pt.MaNguoiDK = ndk.MaNguoiDK
            JOIN KHACHHANG kh             ON ndk.MaKH = kh.MaKH
            JOIN CHI_TIET_PHIEU_TIEM ct   ON ct.MaPhieu = pt.MaPhieu
            JOIN LO_VACCINE lo            ON lo.MaLo = ct.MaLo
            JOIN VACCINE v                ON v.MaVaccine = lo.MaVaccine
            JOIN COSOTIEM cs              ON cs.MaCoSo = pt.MaCoSo
            WHERE ndk.MaKH = @MaKH
              AND ct.NgayTiem IS NOT NULL
              AND pt.TrangThai = N'Hoàn thành'
            ORDER BY ct.NgayTiem DESC, v.TenVacXin";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKHTiem);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LichSuTiemItemViewModel
                        {
                            TenVaccine = dr["TenVacXin"].ToString(),
                            NgayTiem = Convert.ToDateTime(dr["NgayTiem"]),
                            MuiThu = dr["MuiThuMay"] == DBNull.Value ? "" : dr["MuiThuMay"].ToString(),
                            DiaDiemTiem = dr["DiaDiem"].ToString()
                        });
                    }
                }
            }

            return list;
        }
        //=======================Lịch hẹn tiếp theo==========================
        public List<LichHenSapToiViewModel> GetLichHenSapToiByMaKH(string maKHTiem)
        {
            var list = new List<LichHenSapToiViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                // Câu query thông minh: Tự check bảng HOADON (nếu Lẻ) hoặc PHIEUDK_GOI (nếu Gói)
                string sql = @"
            SELECT 
                pt.MaPhieu,
                pt.Loai, -- Lấy thêm loại để check
                pt.MaPhieuDKGoi, -- Lấy thêm mã gói
                v.TenVacXin,
                ct.NgayHen,
                cs.TenCoSo + N', ' + ISNULL(cs.TinhThanhPho, cs.DiaChi) AS CoSoTiem,
                ct.MuiThuMay,
                
                -- KIỂM TRA THANH TOÁN (Subquery)
                CASE 
                    WHEN pt.Loai = N'Lẻ' THEN 
                        (SELECT COUNT(*) FROM HOADON h WHERE h.MaPhieuTiem = pt.MaPhieu AND h.TrangThaiThanhToan = N'Đã thanh toán')
                    ELSE 
                        (SELECT COUNT(*) FROM PHIEUDK_GOI pg WHERE pg.MaPhieuDKGoi = pt.MaPhieuDKGoi AND pg.TrangThaiThanhToan = N'Đã thanh toán')
                END AS IsPaid

            FROM PHIEUTIEM pt
            JOIN NGUOI_TIEM_DK ndk         ON pt.MaNguoiDK = ndk.MaNguoiDK
            JOIN CHI_TIET_PHIEU_TIEM ct    ON ct.MaPhieu    = pt.MaPhieu
            JOIN LO_VACCINE lo             ON lo.MaLo       = ct.MaLo
            JOIN VACCINE v                 ON v.MaVaccine   = lo.MaVaccine
            JOIN COSOTIEM cs               ON cs.MaCoSo     = pt.MaCoSo
            WHERE ndk.MaKH = @MaKH
              AND ct.NgayHen >= CAST(GETDATE() AS DATE)
              AND ct.NgayTiem IS NULL
              AND pt.TrangThai = N'Đang thực hiện'
              AND pt.TrangThai != N'Đã hủy'
            ORDER BY ct.NgayHen ASC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKHTiem);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LichHenSapToiViewModel
                        {
                            MaPhieu = Convert.ToInt32(dr["MaPhieu"]),
                            TenVaccine = dr["TenVacXin"].ToString(),
                            NgayHen = Convert.ToDateTime(dr["NgayHen"]),
                            CoSoTiem = dr["CoSoTiem"].ToString(),
                            MuiThuMay = dr["MuiThuMay"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MuiThuMay"]),

                            // Gán giá trị thanh toán (1 = True, 0 = False)
                            DaThanhToan = Convert.ToInt32(dr["IsPaid"]) > 0
                        });
                    }
                }
            }
            return list;
        }
        // Lấy HỒ SƠ TIÊM theo MaKH, có đủ MaPhieu, MaVaccine, MaLo,...
        public List<HoSoTiem> GetHoSoTiemByMaKH(string maKH)
        {
            var list = new List<HoSoTiem>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                string sql = @"
    SELECT 
        pt.MaPhieu,
        ISNULL(ct.NgayTiem, ct.NgayHen) AS NgayTiem,
        ct.NgayHen AS NgayHen,
        v.MaVaccine,
        v.TenVacXin,
        lo.MaLo,
        ct.MuiThuMay,
        ct.HinhThucTiem,
        cs.TenCoSo,
        (cs.TenCoSo + N', ' + ISNULL(cs.TinhThanhPho, cs.DiaChi)) AS CoSoTiem,
        NULL AS TinhTrangSauTiem
    FROM PHIEUTIEM pt
    JOIN NGUOI_TIEM_DK ndk      ON pt.MaNguoiDK = ndk.MaNguoiDK
    JOIN CHI_TIET_PHIEU_TIEM ct ON ct.MaPhieu  = pt.MaPhieu
    JOIN LO_VACCINE lo          ON lo.MaLo     = ct.MaLo
    JOIN VACCINE v              ON v.MaVaccine = lo.MaVaccine
    JOIN COSOTIEM cs            ON cs.MaCoSo   = pt.MaCoSo
    WHERE ndk.MaKH = @MaKH
      AND pt.TrangThai = N'Hoàn thành'
    ORDER BY ISNULL(ct.NgayTiem, ct.NgayHen) DESC, ct.MuiThuMay ASC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new HoSoTiem
                        {
                            MaPhieu = Convert.ToInt32(reader["MaPhieu"]),
                            NgayTiem = Convert.ToDateTime(reader["NgayTiem"]),
                            NgayHen = reader["NgayHen"] == DBNull.Value
                                      ? (DateTime?)null
                                      : Convert.ToDateTime(reader["NgayHen"]),
                            MaVaccine = reader["MaVaccine"].ToString(),
                            TenVacXin = reader["TenVacXin"].ToString(),
                            MaLo = reader["MaLo"].ToString(),
                            MuiThuMay = reader["MuiThuMay"] == DBNull.Value
                                        ? (int?)null
                                        : Convert.ToInt32(reader["MuiThuMay"]),
                            HinhThucTiem = reader["HinhThucTiem"].ToString(),
                            TenCoSo = reader["TenCoSo"].ToString(),
                            CoSoTiem = reader["CoSoTiem"].ToString(),
                            TinhTrangSauTiem = null
                        });
                    }
                }
            }
            return list;
        }


        // Trong file: DBContext/KhachHangDB.cs

        // === HÀM KIỂM TRA QUYỀN SỞ HỮU PHIẾU TIÊM ===
        public bool CheckPhieuTiemBelongsToCustomer(int maPhieuTiem, string maKH_LoggedIn)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // Logic:
                // 1. Từ PHIEUTIEM -> tìm NGUOI_TIEM_DK
                // 2. Từ NGUOI_TIEM_DK -> tìm PHIEUDANGKY
                // 3. Kiểm tra xem MaKHDK của phiếu đăng ký có trùng với MaKH đang đăng nhập không?
                // (Tức là: Tôi là người đăng ký phiếu này -> Tôi có quyền sửa)

                // Hoặc: Kiểm tra xem người được tiêm có phải là chính tôi không?
                // Ở đây ta kiểm tra quyền của "Người Đăng Ký" (Chủ hộ) là mạnh nhất.

                string query = @"
            SELECT COUNT(*)
            FROM PHIEUTIEM PT
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            JOIN PHIEUDANGKY PDK ON NTDK.MaPhieuDK = PDK.MaPhieuDK
            WHERE PT.MaPhieu = @MaPhieuTiem 
              AND PDK.MaKHDK = @MaKH";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);
                cmd.Parameters.AddWithValue("@MaKH", maKH_LoggedIn);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();

                return count > 0; // Nếu tìm thấy > 0 dòng -> Đúng chủ sở hữu
            }
        }
	// Kiểm tra CCCD đã tồn tại trong bảng KHACHHANG hay chưa
	// excludeMaKH: truyền MaKH hiện tại khi sửa để bỏ qua chính nó
public bool CustomerCccdExists(string cccd, string excludeMaKH = null)
{
    if (string.IsNullOrWhiteSpace(cccd)) return false;

    using (SqlConnection conn = new SqlConnection(connectStr))
    {
        string query = "SELECT COUNT(1) FROM KHACHHANG WHERE CCCD = @CCCD";
        if (!string.IsNullOrEmpty(excludeMaKH))
        {
            query += " AND MaKH <> @MaKH";
        }

        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@CCCD", cccd.Trim());
        if (!string.IsNullOrEmpty(excludeMaKH))
        {
            cmd.Parameters.AddWithValue("@MaKH", excludeMaKH.Trim());
        }

        conn.Open();
        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }
}

// Kiểm tra Email đã tồn tại trong bảng KHACHHANG hay chưa
public bool CustomerEmailExists(string email, string excludeMaKH = null)
{
    if (string.IsNullOrWhiteSpace(email)) return false;

    using (SqlConnection conn = new SqlConnection(connectStr))
    {
        string query = "SELECT COUNT(1) FROM KHACHHANG WHERE Email = @Email";
        if (!string.IsNullOrEmpty(excludeMaKH))
        {
            query += " AND MaKH <> @MaKH";
        }

        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Email", email.Trim());
        if (!string.IsNullOrEmpty(excludeMaKH))
        {
            cmd.Parameters.AddWithValue("@MaKH", excludeMaKH.Trim());
        }

        conn.Open();
        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }
}

// Kiểm tra SĐT đã tồn tại trong bảng KHACHHANG hay chưa
public bool CustomerPhoneExists(string sdt, string excludeMaKH = null)
{
    if (string.IsNullOrWhiteSpace(sdt)) return false;

    using (SqlConnection conn = new SqlConnection(connectStr))
    {
        string query = "SELECT COUNT(1) FROM KHACHHANG WHERE SDT = @SDT";
        if (!string.IsNullOrEmpty(excludeMaKH))
        {
            query += " AND MaKH <> @MaKH";
        }

        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@SDT", sdt.Trim());
        if (!string.IsNullOrEmpty(excludeMaKH))
        {
            cmd.Parameters.AddWithValue("@MaKH", excludeMaKH.Trim());
        }

        conn.Open();
        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }
}
    }
}