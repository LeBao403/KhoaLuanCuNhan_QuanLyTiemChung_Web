using QLTiemChung_Web.Models;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;

namespace QLTiemChung_Web.DBContext
{
    public class TaiKhoanDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        // ====================================================================
        // AUTHENTICATION LOGIC
        // ====================================================================

        public object AuthenticateUser(string username, string password)
        {
            object userInfo = null;

            // Mật khẩu (Giả sử bạn đang lưu password text,
            // nhưng nên đổi sang PasswordHash trong CSDL thật)
            // string hashedPassword = HashPassword(password); 

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // Query 1: Kiểm tra Nhân viên
                string queryNV = @"
                SELECT 
                    NV.MaNV, NV.HoTen, NV.MaCoSo, NV.MaChucVu, 
                    NV.MaPhong 
                FROM TAIKHOAN TK
                JOIN NHANVIEN NV ON TK.MaTK = NV.MaTK
                WHERE TK.Username = @Username 
                  AND TK.PasswordHash = @Password 
                  AND TK.IsActive = 1
                  AND NV.TrangThai = 1"; // Đảm bảo nhân viên đang hoạt động

                SqlCommand cmdNV = new SqlCommand(queryNV, conn);
                cmdNV.Parameters.AddWithValue("@Username", username);
                cmdNV.Parameters.AddWithValue("@Password", password); // (Nên là hashedPassword)

                using (SqlDataReader dr = cmdNV.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        userInfo = new NhanVienAuthInfo
                        {
                            MaNV = dr["MaNV"].ToString(),
                            HoTen = dr["HoTen"].ToString(),
                            MaCoSo = dr["MaCoSo"] != DBNull.Value ? (int?)dr["MaCoSo"] : null,
                            MaChucVu = dr["MaChucVu"] != DBNull.Value ? (int?)dr["MaChucVu"] : null,

                            MaPhong = dr["MaPhong"] != DBNull.Value ? (int?)dr["MaPhong"] : null
                        };
                        dr.Close(); // Đóng ngay khi tìm thấy
                        return userInfo;
                    }
                }

                // Query 2: Kiểm tra Khách hàng (Giữ nguyên)
                string queryKH = @"
                SELECT KH.MaKH, KH.HoTen 
                FROM TAIKHOAN TK
                JOIN KHACHHANG KH ON TK.MaTK = KH.MaTK
                WHERE TK.Username = @Username 
                  AND TK.PasswordHash = @Password 
                  AND TK.IsActive = 1";

                SqlCommand cmdKH = new SqlCommand(queryKH, conn);
                cmdKH.Parameters.AddWithValue("@Username", username);
                cmdKH.Parameters.AddWithValue("@Password", password);

                using (SqlDataReader dr = cmdKH.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        userInfo = new KhachHangAuthInfo
                        {
                            MaKH = dr["MaKH"].ToString(),
                            HoTen = dr["HoTen"].ToString()
                        };
                        dr.Close();
                        return userInfo;
                    }
                }
            }
            return userInfo; // Trả về null nếu không tìm thấy
        }

        private NhanVienAuthInfo GetNhanVienAuthInfo(int maTK)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // JOIN với CHUCVU để lấy TenChucVu
                string query = @"
                    SELECT NV.MaNV, NV.HoTen, NV.MaChucVu, NV.MaCoSo, CV.TenChucVu 
                    FROM NHANVIEN NV
                    LEFT JOIN CHUCVU CV ON NV.MaChucVu = CV.MaChucVu
                    WHERE NV.MaTK = @MaTK AND NV.TrangThai = 1"; // Chỉ cho phép NV đang làm việc

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTK", maTK);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new NhanVienAuthInfo
                        {
                            MaNV = dr["MaNV"].ToString().Trim(),
                            MaTK = maTK,
                            HoTen = dr["HoTen"].ToString(),
                            MaChucVu = dr["MaChucVu"] != DBNull.Value ? Convert.ToInt32(dr["MaChucVu"]) : (int?)null,
                            TenChucVu = dr["TenChucVu"]?.ToString(), // Lấy tên chức vụ
                            MaCoSo = dr["MaCoSo"] != DBNull.Value ? Convert.ToInt32(dr["MaCoSo"]) : (int?)null // Lấy mã cơ sở
                        };
                    }
                }
            }
            return null;
        }

        private KhachHangAuthInfo GetKhachHangAuthInfo(int maTK)
        {
            // (Hàm này giữ nguyên như code gốc của bạn)
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT MaKH, HoTen FROM KHACHHANG WHERE MaTK = @MaTK";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTK", maTK);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new KhachHangAuthInfo
                        {
                            MaKH = dr["MaKH"].ToString().Trim(),
                            MaTK = maTK,
                            HoTen = dr["HoTen"].ToString()
                        };
                    }
                }
            }
            return null;
        }


        // ====================================================================
        // REGISTER LOGIC
        // ====================================================================

        // Kiểm tra SĐT đã thuộc về Nhân viên chưa
        public bool IsEmployeePhone(string sdt)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT COUNT(*) FROM NHANVIEN WHERE SDT = @SDT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SDT", sdt.Trim());
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        // Lấy MaKH tiếp theo (Đã sửa lỗi CHAR/Trim)
        private string GetNextMaKH()
        {
            string nextMaKH = "KH001";
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string queryLastId = @"
                    SELECT TOP 1 MaKH
                    FROM KHACHHANG
                    WHERE MaKH LIKE 'KH[0-9][0-9][0-9]%' 
                    ORDER BY CAST(SUBSTRING(MaKH, 3, 3) AS INT) DESC";
                SqlCommand cmdLastId = new SqlCommand(queryLastId, conn);
                conn.Open();
                
                object result = cmdLastId.ExecuteScalar();
                string lastIdWithSpaces = result != null && result != DBNull.Value ? result.ToString() : null;
                string lastId = lastIdWithSpaces?.Trim();

                if (!string.IsNullOrEmpty(lastId) && lastId.StartsWith("KH") && lastId.Length >= 5)
                {
                    if (int.TryParse(lastId.Substring(2), out int currentNum))
                    {
                        int nextNum = currentNum + 1;
                        nextMaKH = $"KH{nextNum:D3}";
                    }
                }
            }
            return nextMaKH;
        }


        // Đăng ký Khách hàng
        public bool RegisterKhachHang(KhachHangRegisterModel viewModel)
        {
            string newMaKH = GetNextMaKH();

            string username = viewModel.SDT.Trim(); // Username = SDT
            string rawPassword = viewModel.Password.Trim();
            string sdt = viewModel.SDT.Trim();
            string hoTen = viewModel.HoTen.Trim();
            string email = viewModel.Email.Trim();

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    // 1. Thêm vào bảng TAIKHOAN
                    string queryTK = @"
                        INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive, CreatedAt)
                        VALUES (@User, @Hash, 1, SYSUTCDATETIME());
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdTK = new SqlCommand(queryTK, conn, transaction);
                    cmdTK.Parameters.AddWithValue("@User", username);
                    cmdTK.Parameters.AddWithValue("@Hash", rawPassword);

                    int newMaTK = Convert.ToInt32(cmdTK.ExecuteScalar());
                    if (newMaTK <= 0) throw new Exception("Không thể tạo tài khoản.");

                    // 2. Thêm vào bảng KHACHHANG
                    // (Schema của bạn NgaySinh DATE NOT NULL, nên tôi thêm giá trị mặc định)
                    string queryKH = @"
                        INSERT INTO KHACHHANG (MaKH, HoTen, SDT, Email, MaTK, NgaySinh, GioiTinh, DiaChi)
                        VALUES (@MaKH, @HoTen, @SDT, @Email, @MaTK, @NgaySinh, @GioiTinh, @DiaChi)";

                    SqlCommand cmdKH = new SqlCommand(queryKH, conn, transaction);
                    cmdKH.Parameters.AddWithValue("@MaKH", newMaKH);
                    cmdKH.Parameters.AddWithValue("@HoTen", hoTen);
                    cmdKH.Parameters.AddWithValue("@SDT", sdt);
                    cmdKH.Parameters.AddWithValue("@Email", email);
                    cmdKH.Parameters.AddWithValue("@MaTK", newMaTK);

                    // Gán giá trị mặc định cho các cột NOT NULL mà form không có
                    cmdKH.Parameters.AddWithValue("@NgaySinh", DateTime.Now);
                    cmdKH.Parameters.AddWithValue("@GioiTinh", "N/A");
                    cmdKH.Parameters.AddWithValue("@DiaChi", "Chưa cập nhật");

                    cmdKH.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch (SqlException sqlEx)
                {
                    transaction.Rollback();
                    if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    {
                        throw new Exception("SĐT, Email hoặc Tên đăng nhập đã tồn tại trong hệ thống.");
                    }
                    throw new Exception("Lỗi hệ thống khi đăng ký: " + sqlEx.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }
        public bool IsRegistrationInfoExists(string sdt, string email)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // 1. Kiểm tra SĐT có trùng trong KHACHHANG hoặc NHANVIEN không
                // 2. Kiểm tra Email có trùng trong KHACHHANG không
                // 3. Kiểm tra Username (SDT) có trùng trong TAIKHOAN không
                // CHÚ Ý: Query này yêu cầu bạn đã có UNIQUE Index/Constraint trên các cột này.

                string query = @"
            SELECT COUNT(*) FROM TAIKHOAN WHERE Username = @User
            UNION ALL
            SELECT COUNT(*) FROM KHACHHANG WHERE SDT = @SDT OR Email = @Email
            UNION ALL
            SELECT COUNT(*) FROM NHANVIEN WHERE SDT = @SDT";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@User", sdt.Trim()); // Username = SDT
                cmd.Parameters.AddWithValue("@SDT", sdt.Trim());
                cmd.Parameters.AddWithValue("@Email", email.Trim());
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int totalCount = 0;
                    while (dr.Read())
                    {
                        totalCount += dr.GetInt32(0);
                    }
                    // Nếu tổng số lượng > 0, nghĩa là có trùng lặp
                    return totalCount > 0;
                }
            }
        }

        public string ResetPasswordByEmail(string email, string newPasswordRaw)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1. Tìm tài khoản (Giữ nguyên)
                string queryFind = @"
            SELECT T.Username, T.MaTK 
            FROM TAIKHOAN T
            LEFT JOIN KHACHHANG K ON T.MaTK = K.MaTK
            LEFT JOIN NHANVIEN NV ON T.MaTK = NV.MaTK
            WHERE K.Email = @Email OR NV.Email = @Email";

                SqlCommand cmdFind = new SqlCommand(queryFind, conn);
                cmdFind.Parameters.AddWithValue("@Email", email);

                int maTK = 0;
                string username = null;

                using (SqlDataReader dr = cmdFind.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        maTK = Convert.ToInt32(dr["MaTK"]);
                        username = dr["Username"].ToString();
                    }
                }

                // 2. Nếu tìm thấy -> Cập nhật mật khẩu (SỬA ĐỔI Ở ĐÂY)
                if (maTK > 0)
                {
                    string queryUpdate = "UPDATE TAIKHOAN SET PasswordHash = @Pass WHERE MaTK = @MaTK";

                    SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn);

                    // Lưu ý: Truyền thẳng mật khẩu gốc vào DB
                    cmdUpdate.Parameters.AddWithValue("@Pass", newPasswordRaw);
                    cmdUpdate.Parameters.AddWithValue("@MaTK", maTK);

                    cmdUpdate.ExecuteNonQuery();

                    return username;
                }

                return null;
            }
        }

        
    }
}