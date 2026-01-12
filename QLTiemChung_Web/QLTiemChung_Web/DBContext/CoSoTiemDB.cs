using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace QLTiemChung_Web.DBContext
{
    public class CoSoTiemDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        // Lấy danh sách tất cả cơ sở tiêm
        public List<CoSoTiem> GetAll()
        {
            var list = new List<CoSoTiem>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM COSOTIEM";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new CoSoTiem
                    {
                        MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                        TenCoSo = dr["TenCoSo"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        TrangThai = Convert.ToBoolean(dr["TrangThai"]),
                        ViDo = dr["ViDo"] != DBNull.Value ? Convert.ToDecimal(dr["ViDo"]) : (decimal?)null,
                        KinhDo = dr["KinhDo"] != DBNull.Value ? Convert.ToDecimal(dr["KinhDo"]) : (decimal?)null,
                        TinhThanhPho = dr["TinhThanhPho"]?.ToString()
                    });
                }
            }

            return list;
        }

        // Lấy thông tin 1 cơ sở theo mã
        public CoSoTiem GetById(int maCoSo)
        {
            CoSoTiem cs = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM COSOTIEM WHERE MaCoSo = @MaCoSo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cs = new CoSoTiem
                    {
                        MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                        TenCoSo = dr["TenCoSo"].ToString(),
                        DiaChi = dr["DiaChi"].ToString(),
                        SDT = dr["SDT"].ToString(),
                        Email = dr["Email"].ToString(),
                        TrangThai = Convert.ToBoolean(dr["TrangThai"])
                    };
                }
            }

            return cs;
        }

        // --- Lấy tổng số cơ sở tiêm để phân trang ---
        public int GetCount()
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM COSOTIEM", conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public List<NhanVienViewModel> GetNhanVienByCoSo(int maCoSo)
        {
            List<NhanVienViewModel> list = new List<NhanVienViewModel>();
            // Lấy chuỗi kết nối (bạn tự thay "dbcs" nếu tên của bạn khác)
            string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // Lấy nhân viên ĐANG LÀM VIỆC (TrangThai = 1) tại cơ sở
                string query = @"
            SELECT nv.MaNV, nv.HoTen, nv.SDT, cv.TenChucVu
            FROM NHANVIEN nv
            LEFT JOIN CHUCVU cv ON nv.MaChucVu = cv.MaChucVu
            WHERE nv.MaCoSo = @MaCoSo AND nv.TrangThai = 1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    NhanVienViewModel nv = new NhanVienViewModel
                    {
                        MaNV = dr["MaNV"].ToString(),
                        HoTen = dr["HoTen"].ToString(),
                        SDT = dr["SDT"] != DBNull.Value ? dr["SDT"].ToString() : "(Chưa có)",
                        TenChucVu = dr["TenChucVu"] != DBNull.Value ? dr["TenChucVu"].ToString() : "Chưa phân"
                    };
                    list.Add(nv);
                }
            }
            return list;
        }

        public List<NhanVienViewModel> GetAvailableNhanVienViewModels()
        {
            List<NhanVienViewModel> list = new List<NhanVienViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // Lấy nhân viên chưa có cơ sở VÀ JOIN để lấy Tên Chức Vụ
                string query = @"SELECT nv.MaNV, nv.HoTen, nv.SDT, cv.TenChucVu
                         FROM NHANVIEN nv
                         LEFT JOIN CHUCVU cv ON nv.MaChucVu = cv.MaChucVu
                         WHERE nv.MaCoSo IS NULL AND nv.TrangThai = 1"; // Chỉ lấy NV đang làm và chưa có cơ sở

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new NhanVienViewModel
                    {
                        MaNV = reader["MaNV"].ToString(),
                        HoTen = reader["HoTen"].ToString(),
                        SDT = reader["SDT"] != DBNull.Value ? reader["SDT"].ToString() : "N/A",
                        TenChucVu = reader["TenChucVu"] != DBNull.Value ? reader["TenChucVu"].ToString() : "Chưa rõ"
                    });
                }
            }
            return list;
        }

        // 2. Hàm mới thay thế hàm Insert(CoSoTiem cs) cũ, để xử lý TRỌN GÓI
        public bool CreateCoSoAndAssignNhanVien(CoSoTiem cs, List<string> nhanVienIds)
        {
            // Sử dụng transaction để đảm bảo cả 2 bước cùng thành công hoặc thất bại
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                SqlCommand cmd = conn.CreateCommand();
                cmd.Transaction = transaction;

                try
                {
                    // === BƯỚC 1: Thêm cơ sở tiêm và lấy MaCoSo mới ===
                    string queryInsertCoSo = @"INSERT INTO COSOTIEM (TenCoSo, DiaChi, SDT, Email, TrangThai)
                                       VALUES (@TenCoSo, @DiaChi, @SDT, @Email, @TrangThai);
                                       SELECT CAST(SCOPE_IDENTITY() AS INT);"; // Lấy ID vừa insert
                    cmd.CommandText = queryInsertCoSo;
                    cmd.Parameters.AddWithValue("@TenCoSo", cs.TenCoSo);
                    cmd.Parameters.AddWithValue("@DiaChi", cs.DiaChi);
                    cmd.Parameters.AddWithValue("@SDT", cs.SDT);
                    cmd.Parameters.AddWithValue("@Email", cs.Email);
                    cmd.Parameters.AddWithValue("@TrangThai", cs.TrangThai);

                    // Dùng ExecuteScalar để lấy MaCoSo vừa tạo
                    int newMaCoSo = (int)cmd.ExecuteScalar();

                    if (newMaCoSo <= 0)
                    {
                        // Nếu không tạo được cơ sở, hủy transaction
                        throw new Exception("Không thể tạo cơ sở mới.");
                    }

                    // === BƯỚC 2: Cập nhật MaCoSo cho các nhân viên đã chọn ===
                    if (nhanVienIds != null && nhanVienIds.Any())
                    {
                        // Xóa các param cũ (trừ param của transaction)
                        cmd.Parameters.Clear();

                        string queryUpdateNV = "UPDATE NHANVIEN SET MaCoSo = @MaCoSo WHERE MaNV = @MaNV";
                        cmd.CommandText = queryUpdateNV;

                        // Thêm param MaCoSo (dùng chung cho tất cả)
                        cmd.Parameters.AddWithValue("@MaCoSo", newMaCoSo);
                        // Thêm param MaNV (sẽ thay đổi trong vòng lặp)
                        SqlParameter maNvParam = cmd.Parameters.Add("@MaNV", SqlDbType.Char, 10);

                        foreach (string maNV in nhanVienIds)
                        {
                            maNvParam.Value = maNV;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Nếu mọi thứ thành công, commit transaction
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    // Nếu có lỗi, rollback tất cả thay đổi
                    transaction.Rollback();
                    // (Bạn có thể log lỗi 'ex' ở đây)
                    return false;
                }
            }
        }

        // Cập nhật thông tin cơ sở
        public bool Update(CoSoTiem cs)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"UPDATE COSOTIEM 
                                 SET TenCoSo = @TenCoSo, DiaChi = @DiaChi, SDT = @SDT, Email = @Email, TrangThai = @TrangThai
                                 WHERE MaCoSo = @MaCoSo";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@TenCoSo", cs.TenCoSo);
                cmd.Parameters.AddWithValue("@DiaChi", cs.DiaChi);
                cmd.Parameters.AddWithValue("@SDT", cs.SDT);
                cmd.Parameters.AddWithValue("@Email", cs.Email);
                cmd.Parameters.AddWithValue("@TrangThai", cs.TrangThai);
                cmd.Parameters.AddWithValue("@MaCoSo", cs.MaCoSo);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Xóa cơ sở
        public bool Delete(int maCoSo)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "DELETE FROM COSOTIEM WHERE MaCoSo = @MaCoSo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Lấy danh sách tồn kho theo cơ sở
        public List<TonKhoCoSo> GetTonKhoByCoSo(int maCoSo)
        {
            var list = new List<TonKhoCoSo>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM TONKHO_COSO WHERE MaCoSo = @MaCoSo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new TonKhoCoSo
                    {
                        MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                        MaLo = dr["MaLo"].ToString(),
                        SoLuongHienTai = Convert.ToInt32(dr["SoLuongHienTai"]),
                        NgayCapNhat = Convert.ToDateTime(dr["NgayCapNhat"])
                    });
                }
            }

            return list;
        }

        // Cập nhật số lượng tồn kho
        public bool UpdateTonKho(TonKhoCoSo tk)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"UPDATE TONKHO_COSO 
                                 SET SoLuongHienTai = @SoLuongHienTai, NgayCapNhat = @NgayCapNhat
                                 WHERE MaCoSo = @MaCoSo AND MaLo = @MaLo";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@MaCoSo", tk.MaCoSo);
                cmd.Parameters.AddWithValue("@MaLo", tk.MaLo);
                cmd.Parameters.AddWithValue("@SoLuongHienTai", tk.SoLuongHienTai);
                cmd.Parameters.AddWithValue("@NgayCapNhat", tk.NgayCapNhat);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<CoSoTiem> Search(string searchTerm)
        {
            var list = new List<CoSoTiem>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
                    SELECT * FROM COSOTIEM
                    WHERE ISNULL(TenCoSo, '') LIKE @SearchPattern
                       OR ISNULL(DiaChi, '') LIKE @SearchPattern
                       OR CAST(MaCoSo AS NVARCHAR(20)) LIKE @SearchPattern";

                SqlCommand cmd = new SqlCommand(query, conn);

                string searchPattern = "%" + (searchTerm ?? "") + "%";
                cmd.Parameters.AddWithValue("@SearchPattern", searchPattern);

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new CoSoTiem
                        {
                            MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                            TenCoSo = dr["TenCoSo"]?.ToString(),
                            DiaChi = dr["DiaChi"] != DBNull.Value ? dr["DiaChi"].ToString() : null,
                            SDT = dr["SDT"] != DBNull.Value ? dr["SDT"].ToString() : null,
                            Email = dr["Email"] != DBNull.Value ? dr["Email"].ToString() : null,
                            TrangThai = Convert.ToBoolean(dr["TrangThai"])
                        });
                    }
                }
            }

            return list;
        }

        // === HÀM MỚI: Lấy nhân viên ĐÃ CÓ trong cơ sở ===
        public List<NhanVienViewModel> GetAssignedNhanVienViewModels(int maCoSo)
        {
            List<NhanVienViewModel> list = new List<NhanVienViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"SELECT nv.MaNV, nv.HoTen, nv.SDT, cv.TenChucVu
                                 FROM NHANVIEN nv
                                 LEFT JOIN CHUCVU cv ON nv.MaChucVu = cv.MaChucVu
                                 WHERE nv.MaCoSo = @MaCoSo AND nv.TrangThai = 1"; // Lấy NV trong cơ sở này

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new NhanVienViewModel
                    {
                        MaNV = reader["MaNV"].ToString(),
                        HoTen = reader["HoTen"].ToString(),
                        SDT = reader["SDT"] != DBNull.Value ? reader["SDT"].ToString() : "N/A",
                        TenChucVu = reader["TenChucVu"] != DBNull.Value ? reader["TenChucVu"].ToString() : "Chưa rõ"
                    });
                }
            }
            return list;
        }

        // === HÀM CẬP NHẬT MỚI (Thay thế hàm Update(CoSoTiem cs) cũ) ===
        public bool UpdateCoSoAndAssignNhanVien(CoSoTiem cs, List<string> finalNhanVienIds)
        {
            if (finalNhanVienIds == null)
            {
                finalNhanVienIds = new List<string>(); // Đảm bảo list không bị null
            }

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                SqlCommand cmd = conn.CreateCommand();
                cmd.Transaction = transaction;

                try
                {
                    // === BƯỚC 1: Cập nhật thông tin cơ sở ===
                    string queryUpdateCoSo = @"UPDATE COSOTIEM 
                                               SET TenCoSo = @TenCoSo, DiaChi = @DiaChi, SDT = @SDT, 
                                                   Email = @Email, TrangThai = @TrangThai
                                               WHERE MaCoSo = @MaCoSo";
                    cmd.CommandText = queryUpdateCoSo;
                    cmd.Parameters.AddWithValue("@TenCoSo", cs.TenCoSo);
                    cmd.Parameters.AddWithValue("@DiaChi", cs.DiaChi);
                    cmd.Parameters.AddWithValue("@SDT", cs.SDT);
                    cmd.Parameters.AddWithValue("@Email", cs.Email);
                    cmd.Parameters.AddWithValue("@TrangThai", cs.TrangThai);
                    cmd.Parameters.AddWithValue("@MaCoSo", cs.MaCoSo);

                    cmd.ExecuteNonQuery();

                    // === BƯỚC 2: Gỡ bỏ TẤT CẢ nhân viên cũ khỏi cơ sở này ===
                    cmd.Parameters.Clear();
                    cmd.CommandText = "UPDATE NHANVIEN SET MaCoSo = NULL WHERE MaCoSo = @MaCoSo";
                    cmd.Parameters.AddWithValue("@MaCoSo", cs.MaCoSo);

                    cmd.ExecuteNonQuery();

                    // === BƯỚC 3: Gán TẤT CẢ nhân viên trong danh sách MỚI vào cơ sở ===
                    if (finalNhanVienIds.Any())
                    {
                        cmd.CommandText = "UPDATE NHANVIEN SET MaCoSo = @MaCoSo WHERE MaNV = @MaNV";
                        SqlParameter maNvParam = cmd.Parameters.Add("@MaNV", SqlDbType.Char, 10);

                        foreach (string maNV in finalNhanVienIds)
                        {
                            maNvParam.Value = maNV;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Nếu mọi thứ thành công, commit
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    // Lỗi thì rollback
                    transaction.Rollback();
                    // (Bạn có thể log lỗi 'ex' ở đây)
                    return false;
                }
            }
        }

        public List<CoSoTiem> SearchCoSoTiem(string keyword, string tinhThanhPho)
        {
            var list = new List<CoSoTiem>();
            // Đảm bảo C# TRIM tham số trước khi dùng
            string searchKeyword = keyword?.Trim() ?? "";
            string filterProvince = tinhThanhPho?.Trim() ?? "";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                StringBuilder queryBuilder = new StringBuilder(@"
            SELECT MaCoSo, TenCoSo, DiaChi, ViDo, KinhDo, SDT, Email, TrangThai, TinhThanhPho
            FROM COSOTIEM 
            WHERE TrangThai = 1 AND ViDo IS NOT NULL 
        ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                // 1. Lọc theo Tên/Địa chỉ (SEARCH TEXT)
                if (!string.IsNullOrEmpty(searchKeyword))
                {
                    // [FIX]: Sử dụng mệnh đề riêng biệt cho keyword.
                    queryBuilder.Append(@" 
                AND (TenCoSo COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword 
                OR DiaChi COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword) ");
                    cmd.Parameters.AddWithValue("@Keyword", "%" + searchKeyword + "%");
                }

                // 2. Lọc theo Tỉnh/Thành phố (DROPDOWN)
                if (!string.IsNullOrEmpty(filterProvince))
                {
                    // FIX: Sử dụng so sánh chính xác (=) sau khi TRIM cột DB. 
                    // Nếu cả hai đều được TRIM, đây là cách so sánh nhanh và chính xác nhất.
                    queryBuilder.Append(" AND TRIM(TinhThanhPho) = @TinhThanhPhoFilter ");
                    cmd.Parameters.AddWithValue("@TinhThanhPhoFilter", filterProvince);
                }

                queryBuilder.Append(" ORDER BY TinhThanhPho, TenCoSo");
                cmd.CommandText = queryBuilder.ToString();
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new CoSoTiem
                        {
                            MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                            TenCoSo = dr["TenCoSo"].ToString(),
                            DiaChi = dr["DiaChi"].ToString(),
                            SDT = dr["SDT"].ToString(),
                            Email = dr["Email"].ToString(),
                            TrangThai = Convert.ToBoolean(dr["TrangThai"]),
                            ViDo = dr["ViDo"] != DBNull.Value ? (decimal?)dr["ViDo"] : (decimal?)null,
                            KinhDo = dr["KinhDo"] != DBNull.Value ? (decimal?)dr["KinhDo"] : (decimal?)null,
                            TinhThanhPho = dr["TinhThanhPho"]?.ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<string> GetAllUniqueTinhThanhPho()
        {
            var list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT DISTINCT TinhThanhPho FROM COSOTIEM WHERE TinhThanhPho IS NOT NULL ORDER BY TinhThanhPho";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(dr["TinhThanhPho"].ToString());
                    }
                }
            }
            return list;
        }
        public LoVaccineViewModel GetChiTietLoVaccine(string maLo)
        {
            LoVaccineViewModel lo = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
            SELECT lo.MaLo, lo.MaVaccine, v.TenVacXin, lo.TinhTrang, lo.HanSuDung,
                   lo.SoLuongNhap, lo.DaSuDung, lo.DonGia
            FROM LO_VACCINE lo
            JOIN VACCINE v ON v.MaVaccine = lo.MaVaccine
            WHERE lo.MaLo = @MaLo";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLo", maLo);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lo = new LoVaccineViewModel
                    {
                        MaLo = dr["MaLo"].ToString(),
                        MaVaccine = dr["MaVaccine"].ToString(),
                        TenVaccine = dr["TenVacXin"].ToString(),
                        TinhTrang = dr["TinhTrang"].ToString(),
                        HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                        SoLuongNhap = Convert.ToInt32(dr["SoLuongNhap"]),
                        DaSuDung = Convert.ToInt32(dr["DaSuDung"]),
                        DonGia = Convert.ToDecimal(dr["DonGia"])
                    };
                }
            }

            return lo;
        }
    }
}