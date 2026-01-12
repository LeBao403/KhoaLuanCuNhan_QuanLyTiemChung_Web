using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace QLTiemChung_Web.DBContext
{
    public class VaccineDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        // Lấy danh sách gói vaccine 
        public List<GoiVaccine> GetDanhSachGoiTiem()
        {
            List<GoiVaccine> dsGoi = new List<GoiVaccine>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"SELECT MaGoi, TenGoi, MoTa, Gia FROM GOI_VACCINE";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        GoiVaccine goi = new GoiVaccine
                        {
                            MaGoi = dr["MaGoi"] != DBNull.Value ? Convert.ToInt32(dr["MaGoi"]) : 0,
                            TenGoi = dr["TenGoi"]?.ToString(),
                            MoTa = dr["MoTa"]?.ToString(),
                            Gia = dr["Gia"] != DBNull.Value ? Convert.ToDecimal(dr["Gia"]) : 0m,
                        };
                        dsGoi.Add(goi);
                    }
                }
            }

            foreach (var goi in dsGoi)
            {
                goi.VaccineList = GetChiTietGoiTiem(goi.MaGoi);
            }

            return dsGoi;
        }

        // Lấy các vaccine thuộc một gói 
        public List<ChiTietGoiVaccineItem> GetChiTietGoiTiem(int maGoi)
        {
            List<ChiTietGoiVaccineItem> dsItems = new List<ChiTietGoiVaccineItem>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
                SELECT 
                    V.MaVaccine, V.TenVacXin,
                    L.TenLoaiVaccine,
                    N.TenNSX, N.QuocGia,
                    CT.SoLuong
                FROM CHITIET_GOIVACCINE CT
                INNER JOIN VACCINE V ON CT.MaVaccine = V.MaVaccine
                LEFT JOIN LOAI_VACCINE L ON V.MaLoaiVaccine = L.MaLoaiVaccine
                LEFT JOIN NHASANXUAT N ON V.MaNSX = N.MaNSX
                WHERE CT.MaGoi = @MaGoi";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGoi", maGoi);

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Vaccine vaccine = new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"]?.ToString(),
                            TenVacXin = dr["TenVacXin"]?.ToString(),
                            LoaiVaccine = new LoaiVaccine
                            {
                                TenLoaiVaccine = dr["TenLoaiVaccine"]?.ToString()
                            },
                            NhaSanXuat = new NhaSanXuat
                            {
                                TenNSX = dr["TenNSX"]?.ToString(),
                                QuocGia = dr["QuocGia"]?.ToString()
                            }
                        };

                        ChiTietGoiVaccineItem item = new ChiTietGoiVaccineItem
                        {
                            VaccineInfo = vaccine,
                            SoLuong = dr["SoLuong"] != DBNull.Value ? Convert.ToInt32(dr["SoLuong"]) : 1
                        };

                        dsItems.Add(item);
                    }
                }
            }
            return dsItems;
        }

        // Tạo gói vaccine (Dùng GoiVaccineManageModel)
        public bool CreateGoiVaccine(GoiVaccineManageModel model)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    string queryGoi = @"
                        INSERT INTO GOI_VACCINE (TenGoi, MoTa, Gia)
                        VALUES (@TenGoi, @MoTa, @Gia);
                        SELECT SCOPE_IDENTITY();";

                    var cmdGoi = new SqlCommand(queryGoi, conn, transaction);
                    cmdGoi.Parameters.AddWithValue("@TenGoi", model.TenGoi);
                    cmdGoi.Parameters.AddWithValue("@MoTa", (object)model.MoTa ?? DBNull.Value);
                    cmdGoi.Parameters.AddWithValue("@Gia", model.Gia);

                    int newMaGoi = Convert.ToInt32(cmdGoi.ExecuteScalar());

                    if (newMaGoi <= 0)
                    {
                        throw new Exception("Không thể tạo gói vaccine.");
                    }

                    var vaccineGroups = model.SelectedVaccineIds
                        .GroupBy(maVaccine => maVaccine)
                        .Select(group => new
                        {
                            MaVaccine = group.Key,
                            SoLuong = group.Count()
                        });

                    if (vaccineGroups.Any())
                    {
                        string queryChiTiet = @"
                            INSERT INTO CHITIET_GOIVACCINE (MaGoi, MaVaccine, SoLuong)
                            VALUES (@MaGoi, @MaVaccine, @SoLuong)";

                        foreach (var vc in vaccineGroups)
                        {
                            var cmdChiTiet = new SqlCommand(queryChiTiet, conn, transaction);
                            cmdChiTiet.Parameters.AddWithValue("@MaGoi", newMaGoi);
                            cmdChiTiet.Parameters.AddWithValue("@MaVaccine", vc.MaVaccine);
                            cmdChiTiet.Parameters.AddWithValue("@SoLuong", vc.SoLuong);
                            cmdChiTiet.ExecuteNonQuery();
                        }
                    }
                    if (model.PhacDoGoi != null && model.PhacDoGoi.Any())
                    {
                        string queryPhacDo = @"
        INSERT INTO PHACDO_GOI (MaGoi, MaVaccine, ThuTuMui, KhoangCachNgay, GhiChu)
        VALUES (@MaGoi, @MaVaccine, @ThuTuMui, @KhoangCachNgay, @GhiChu)";

                        foreach (var pd in model.PhacDoGoi)
                        {
                            var cmdPd = new SqlCommand(queryPhacDo, conn, transaction);
                            cmdPd.Parameters.AddWithValue("@MaGoi", newMaGoi);
                            cmdPd.Parameters.AddWithValue("@MaVaccine", pd.MaVaccine);
                            cmdPd.Parameters.AddWithValue("@ThuTuMui", pd.ThuTuMui);
                            cmdPd.Parameters.AddWithValue("@KhoangCachNgay", pd.KhoangCachNgay);
                            cmdPd.Parameters.AddWithValue("@GhiChu", (object)pd.GhiChu ?? DBNull.Value);
                            cmdPd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // === SỬA HÀM NÀY (ĐỂ FIX LỖI CS1061) ===
        // Lấy thông tin gói để đổ lên form Edit
        public GoiVaccineManageModel GetGoiVaccineForEdit(int maGoi)
        {
            GoiVaccineManageModel model = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                string query = "SELECT MaGoi, TenGoi, MoTa, Gia FROM GOI_VACCINE WHERE MaGoi = @MaGoi";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGoi", maGoi);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        model = new GoiVaccineManageModel
                        {
                            MaGoi = maGoi,
                            TenGoi = dr["TenGoi"]?.ToString(),
                            MoTa = dr["MoTa"]?.ToString(),
                            Gia = dr["Gia"] != DBNull.Value ? Convert.ToDecimal(dr["Gia"]) : 0m,
                            SelectedVaccineIds = new List<string>()
                        };
                    }
                }

                if (model == null) return null;

                // Lấy chi tiết gói để fill SelectedVaccineIds
                var chiTiet = GetChiTietGoiTiem(maGoi); // List<ChiTietGoiVaccineItem>

                foreach (var item in chiTiet)
                {
                    // lặp theo số lượng để add đúng số lần
                    for (int i = 0; i < item.SoLuong; i++)
                    {
                        model.SelectedVaccineIds.Add(item.VaccineInfo.MaVaccine);
                    }
                }

                // 🔴 BỔ SUNG THÊM ĐOẠN NÀY CHO PHÁC ĐỒ GÓI
                model.PhacDoGoi = GetPhacDoGoiByMaGoi(maGoi);

                return model;
            }
        }

        // Cập nhật gói vaccine (Dùng GoiVaccineManageModel)
        public bool UpdateGoiVaccine(GoiVaccineManageModel model)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    // Bước 1: Cập nhật thông tin chính
                    string queryUpdate = @"
                UPDATE GOI_VACCINE
                SET TenGoi = @TenGoi, MoTa = @MoTa, Gia = @Gia
                WHERE MaGoi = @MaGoi";
                    var cmdUpdate = new SqlCommand(queryUpdate, conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@TenGoi", model.TenGoi);
                    cmdUpdate.Parameters.AddWithValue("@MoTa", (object)model.MoTa ?? DBNull.Value);
                    cmdUpdate.Parameters.AddWithValue("@Gia", model.Gia);
                    cmdUpdate.Parameters.AddWithValue("@MaGoi", model.MaGoi);
                    cmdUpdate.ExecuteNonQuery();

                    // Bước 2a: XÓA PHÁC ĐỒ GÓI CŨ
                    string queryDeletePhacDo = "DELETE FROM PHACDO_GOI WHERE MaGoi = @MaGoi";
                    var cmdDelPd = new SqlCommand(queryDeletePhacDo, conn, transaction);
                    cmdDelPd.Parameters.AddWithValue("@MaGoi", model.MaGoi);
                    cmdDelPd.ExecuteNonQuery();

                    // Bước 2b: XÓA CHI TIẾT GÓI CŨ
                    string queryDeleteChiTiet = "DELETE FROM CHITIET_GOIVACCINE WHERE MaGoi = @MaGoi";
                    var cmdDelCt = new SqlCommand(queryDeleteChiTiet, conn, transaction);
                    cmdDelCt.Parameters.AddWithValue("@MaGoi", model.MaGoi);
                    cmdDelCt.ExecuteNonQuery();

                    // Thêm phác đồ gói mới
                    if (model.PhacDoGoi != null && model.PhacDoGoi.Any())
                    {
                        string queryPhacDo = @"
                    INSERT INTO PHACDO_GOI (MaGoi, MaVaccine, ThuTuMui, KhoangCachNgay, GhiChu)
                    VALUES (@MaGoi, @MaVaccine, @ThuTuMui, @KhoangCachNgay, @GhiChu)";

                        foreach (var pd in model.PhacDoGoi)
                        {
                            var cmdPd = new SqlCommand(queryPhacDo, conn, transaction);
                            cmdPd.Parameters.AddWithValue("@MaGoi", model.MaGoi);
                            cmdPd.Parameters.AddWithValue("@MaVaccine", pd.MaVaccine);
                            cmdPd.Parameters.AddWithValue("@ThuTuMui", pd.ThuTuMui);
                            cmdPd.Parameters.AddWithValue("@KhoangCachNgay", pd.KhoangCachNgay);
                            cmdPd.Parameters.AddWithValue("@GhiChu", (object)pd.GhiChu ?? DBNull.Value);
                            cmdPd.ExecuteNonQuery();
                        }
                    }

                    // Bước 3: THÊM LẠI CHI TIẾT GÓI MỚI
                    var vaccineGroups = model.SelectedVaccineIds
                        .GroupBy(maVaccine => maVaccine)
                        .Select(group => new
                        {
                            MaVaccine = group.Key,
                            SoLuong = group.Count()
                        });

                    if (vaccineGroups.Any())
                    {
                        string queryChiTiet = @"
                    INSERT INTO CHITIET_GOIVACCINE (MaGoi, MaVaccine, SoLuong)
                    VALUES (@MaGoi, @MaVaccine, @SoLuong)";

                        foreach (var vc in vaccineGroups)
                        {
                            var cmdChiTiet = new SqlCommand(queryChiTiet, conn, transaction);
                            cmdChiTiet.Parameters.AddWithValue("@MaGoi", model.MaGoi);
                            cmdChiTiet.Parameters.AddWithValue("@MaVaccine", vc.MaVaccine);
                            cmdChiTiet.Parameters.AddWithValue("@SoLuong", vc.SoLuong);
                            cmdChiTiet.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
        // Xóa gói vaccine
        public bool DeleteGoiVaccine(int maGoi)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                var tx = conn.BeginTransaction();

                try
                {
                    // 0) Không cho xóa nếu đã có đăng ký gói
                    var cmdCheck = new SqlCommand("SELECT COUNT(*) FROM PHIEUDK_GOI WHERE MaGoi = @MaGoi", conn, tx);
                    cmdCheck.Parameters.AddWithValue("@MaGoi", maGoi);
                    int refCount = (int)cmdCheck.ExecuteScalar();
                    if (refCount > 0)
                    {
                        tx.Rollback();
                        return false; // hoặc ném Exception để Controller hiển thị thông báo cụ thể
                    }

                    // 1) XÓA PHÁC ĐỒ GÓI (FK → GOI_VACCINE)
                    var cmdPd = new SqlCommand("DELETE FROM PHACDO_GOI WHERE MaGoi = @MaGoi", conn, tx);
                    cmdPd.Parameters.AddWithValue("@MaGoi", maGoi);
                    cmdPd.ExecuteNonQuery();

                    // 2) XÓA CHI TIẾT GÓI
                    var cmdCt = new SqlCommand("DELETE FROM CHITIET_GOIVACCINE WHERE MaGoi = @MaGoi", conn, tx);
                    cmdCt.Parameters.AddWithValue("@MaGoi", maGoi);
                    cmdCt.ExecuteNonQuery();

                    // 3) XÓA GÓI
                    var cmdGoi = new SqlCommand("DELETE FROM GOI_VACCINE WHERE MaGoi = @MaGoi", conn, tx);
                    cmdGoi.Parameters.AddWithValue("@MaGoi", maGoi);
                    int rows = cmdGoi.ExecuteNonQuery();

                    tx.Commit();
                    return rows > 0;
                }
                catch
                {
                    tx.Rollback();
                    return false;
                }
            }
        }
        // --- CÁC HÀM TIỆN ÍCH KHÁC ---

        public List<VaccineSearchViewModel> SearchVaccine(string searchTerm)
        {
            var results = new List<VaccineSearchViewModel>();
            string query = @"
                SELECT TOP 10 V.MaVaccine, V.TenVacXin, N.TenNSX
                FROM VACCINE V
                LEFT JOIN NHASANXUAT N ON V.MaNSX = N.MaNSX
                WHERE V.TenVacXin LIKE @SearchPattern OR V.MaVaccine LIKE @SearchPattern
                ORDER BY V.TenVacXin";

            using (var conn = new SqlConnection(connectStr))
            {
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchPattern", "%" + searchTerm + "%");

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        results.Add(new VaccineSearchViewModel
                        {
                            MaVaccine = dr["MaVaccine"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString(),
                            TenNSX = dr["TenNSX"]?.ToString() ?? "Không rõ"
                        });
                    }
                }
            }
            return results;
        }

        // === SỬA HÀM NÀY: THÊM THAM SỐ LỌC & MAPPING ĐẦY ĐỦ ===
        public List<Vaccine> SearchAllVaccines(string searchTerm, int? maLoai = null, int? maNSX = null)
        {
            List<Vaccine> dsVaccine = new List<Vaccine>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                StringBuilder queryBuilder = new StringBuilder(@"
                SELECT
                    V.MaVaccine, V.TenVacXin, V.SoMuiKhuyenNghi, V.MoTa, V.Gia,
                    N.MaNSX, N.TenNSX, N.QuocGia,
                    L.MaLoaiVaccine, L.TenLoaiVaccine
                FROM VACCINE V
                LEFT JOIN NHASANXUAT N ON V.MaNSX = N.MaNSX
                LEFT JOIN LOAI_VACCINE L ON V.MaLoaiVaccine = L.MaLoaiVaccine
                WHERE 1=1 ");

                SqlCommand cmd = new SqlCommand();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    // === THÊM ĐIỀU KIỆN TÌM MÔ TẢ VÀO ĐÂY ===
                    queryBuilder.Append(@" AND (V.TenVacXin LIKE @SearchPattern
                                             OR V.MaVaccine LIKE @SearchPattern
                                             OR ISNULL(N.TenNSX, '') LIKE @SearchPattern
                                             OR ISNULL(L.TenLoaiVaccine, '') LIKE @SearchPattern
                                             OR ISNULL(V.MoTa, '') LIKE @SearchPattern) "); // Thêm dòng này
                    cmd.Parameters.AddWithValue("@SearchPattern", "%" + searchTerm + "%");
                }

                if (maLoai.HasValue && maLoai > 0)
                {
                    queryBuilder.Append(" AND V.MaLoaiVaccine = @MaLoaiVaccine ");
                    cmd.Parameters.AddWithValue("@MaLoaiVaccine", maLoai.Value);
                }
                if (maNSX.HasValue && maNSX > 0)
                {
                    queryBuilder.Append(" AND V.MaNSX = @MaNSX ");
                    cmd.Parameters.AddWithValue("@MaNSX", maNSX.Value);
                }

                queryBuilder.Append(" ORDER BY V.TenVacXin");

                cmd.CommandText = queryBuilder.ToString();
                cmd.Connection = conn;

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        // (Mapping dữ liệu giữ nguyên)
                        Vaccine vc = new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"]?.ToString(),
                            TenVacXin = dr["TenVacXin"]?.ToString(),
                            SoMuiKhuyenNghi = dr["SoMuiKhuyenNghi"] != DBNull.Value
                            ? Convert.ToInt32(dr["SoMuiKhuyenNghi"]) : (int?)null,
                            MoTa = dr["MoTa"]?.ToString(),
                            Gia = dr["Gia"] != DBNull.Value
                            ? Convert.ToDecimal(dr["Gia"]) : 0m,      // <-- THÊM DÒNG NÀY
                            NhaSanXuat = new NhaSanXuat
                            {
                                MaNSX = dr["MaNSX"] != DBNull.Value ? Convert.ToInt32(dr["MaNSX"]) : 0,
                                TenNSX = dr["TenNSX"]?.ToString(),
                                QuocGia = dr["QuocGia"]?.ToString()
                            },
                            LoaiVaccine = new LoaiVaccine
                            {
                                MaLoaiVaccine = dr["MaLoaiVaccine"] != DBNull.Value ? Convert.ToInt32(dr["MaLoaiVaccine"]) : 0,
                                TenLoaiVaccine = dr["TenLoaiVaccine"]?.ToString()
                            }
                        };
                        dsVaccine.Add(vc);
                    }
                }
            }
            return dsVaccine;
        }
        public List<Vaccine> SearchVaccines(VaccineFilterModel filter)
        {
            List<Vaccine> dsVaccine = new List<Vaccine>();
            string keyword = filter.Keyword?.Trim() ?? "";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // Xây dựng Query JOIN
                StringBuilder queryBuilder = new StringBuilder(@"
        SELECT
            V.MaVaccine, V.TenVacXin, V.SoMuiKhuyenNghi, V.MoTa, V.Gia,
            N.MaNSX, N.TenNSX, N.QuocGia,
            L.MaLoaiVaccine, L.TenLoaiVaccine
        FROM VACCINE V
        LEFT JOIN NHASANXUAT N ON V.MaNSX = N.MaNSX
        LEFT JOIN LOAI_VACCINE L ON V.MaLoaiVaccine = L.MaLoaiVaccine
        WHERE 1=1 ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                // 1. TÌM KIẾM THEO KEYWORD (Tên, Mô tả - Không dấu)
                if (!string.IsNullOrEmpty(keyword))
                {
                    string searchPattern = "%" + keyword + "%";
                    queryBuilder.Append(@" AND (V.TenVacXin COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword 
                                     OR V.MoTa COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword) ");
                    cmd.Parameters.AddWithValue("@Keyword", searchPattern);
                }

                // 2. LỌC THEO LOẠI
                if (filter.MaLoai.HasValue && filter.MaLoai > 0)
                {
                    queryBuilder.Append(" AND V.MaLoaiVaccine = @MaLoai ");
                    cmd.Parameters.AddWithValue("@MaLoai", filter.MaLoai.Value);
                }

                // 3. LỌC THEO NHÀ SẢN XUẤT
                if (filter.MaNSX.HasValue && filter.MaNSX > 0)
                {
                    queryBuilder.Append(" AND V.MaNSX = @MaNSX ");
                    cmd.Parameters.AddWithValue("@MaNSX", filter.MaNSX.Value);
                }

                // 4. LỌC THEO GIÁ (Chỉ áp dụng cho trang Khách hàng)
                if (filter.GiaTu.HasValue && filter.GiaTu >= 0)
                {
                    queryBuilder.Append(" AND V.Gia >= @GiaTu ");
                    cmd.Parameters.AddWithValue("@GiaTu", filter.GiaTu.Value);
                }
                if (filter.GiaDen.HasValue && filter.GiaDen > 0)
                {
                    queryBuilder.Append(" AND V.Gia <= @GiaDen ");
                    cmd.Parameters.AddWithValue("@GiaDen", filter.GiaDen.Value);
                }

                queryBuilder.Append(" ORDER BY V.TenVacXin");

                cmd.CommandText = queryBuilder.ToString();
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Vaccine vc = new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"]?.ToString().Trim(),
                            TenVacXin = dr["TenVacXin"]?.ToString(),
                            MoTa = dr["MoTa"]?.ToString(),
                            SoMuiKhuyenNghi = dr["SoMuiKhuyenNghi"] != DBNull.Value ? Convert.ToInt32(dr["SoMuiKhuyenNghi"]) : (int?)null,
                            Gia = dr["Gia"] != DBNull.Value ? Convert.ToDecimal(dr["Gia"]) : 0m,
                            NhaSanXuat = new NhaSanXuat { TenNSX = dr["TenNSX"]?.ToString(), QuocGia = dr["QuocGia"]?.ToString() },
                            LoaiVaccine = new LoaiVaccine { TenLoaiVaccine = dr["TenLoaiVaccine"]?.ToString() }
                        };
                        dsVaccine.Add(vc);
                    }
                }
            }
            return dsVaccine;
        }

        public List<TopSellingVaccineViewModel> GetTopSellingVaccines()
        {
            List<TopSellingVaccineViewModel> topVaccines = new List<TopSellingVaccineViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // === SỬA QUERY: Lấy Giá từ bảng VACCINE ===
                string query = @"
            SELECT TOP 3
                V.MaVaccine, V.TenVacXin, V.MoTa, V.Gia AS DonGia, 
                COUNT(V.MaVaccine) AS SoLuotTiem
            FROM CHI_TIET_PHIEU_TIEM CTPT
            INNER JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
            INNER JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
            WHERE CTPT.HinhThucTiem = N'Lẻ'
            GROUP BY
                V.MaVaccine, V.TenVacXin, V.MoTa, V.Gia 
            ORDER BY SoLuotTiem DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        TopSellingVaccineViewModel vaccine = new TopSellingVaccineViewModel
                        {
                            MaVaccine = dr["MaVaccine"]?.ToString(),
                            TenVacXin = dr["TenVacXin"]?.ToString(),
                            MoTa = dr["MoTa"]?.ToString(),
                            Price = dr["DonGia"] != DBNull.Value ? Convert.ToDecimal(dr["DonGia"]) : 0m // Lấy từ cột DonGia (V.Gia)
                        };
                        topVaccines.Add(vaccine);
                    }
                }
            }
            return topVaccines;
        }

        public List<GoiVaccineTrangChuViewModel> GetGoiVaccineDacBiet(List<int> danhSachMaGoi)
        {
            var dsGoiDictionary = new Dictionary<int, GoiVaccineTrangChuViewModel>();

            var parameters = new List<string>();
            var cmd = new SqlCommand();
            for (int i = 0; i < danhSachMaGoi.Count; i++)
            {
                var paramName = "@MaGoi" + i;
                parameters.Add(paramName);
                cmd.Parameters.AddWithValue(paramName, danhSachMaGoi[i]);
            }

            string inClause = string.Join(", ", parameters);

            string query = $@"
            SELECT
                GV.MaGoi,
                GV.TenGoi,
                GV.Gia,
                L.TenLoaiVaccine
            FROM 
                GOI_VACCINE AS GV
            INNER JOIN 
                CHITIET_GOIVACCINE AS CT ON GV.MaGoi = CT.MaGoi
            INNER JOIN 
                VACCINE AS V ON CT.MaVaccine = V.MaVaccine
            LEFT JOIN 
                LOAI_VACCINE AS L ON V.MaLoaiVaccine = L.MaLoaiVaccine
            WHERE 
                GV.MaGoi IN ({inClause})
            ORDER BY
                GV.MaGoi";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                cmd.CommandText = query;
                cmd.Connection = conn;

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int maGoi = Convert.ToInt32(dr["MaGoi"]);
                        string tenLoaiVaccine = dr["TenLoaiVaccine"]?.ToString();

                        if (!dsGoiDictionary.ContainsKey(maGoi))
                        {
                            var goi = new GoiVaccineTrangChuViewModel
                            {
                                MaGoi = maGoi,
                                TenGoi = dr["TenGoi"]?.ToString(),
                                Gia = Convert.ToDecimal(dr["Gia"])
                            };
                            dsGoiDictionary.Add(maGoi, goi);
                        }

                        if (!string.IsNullOrEmpty(tenLoaiVaccine))
                        {
                            dsGoiDictionary[maGoi].TenLoaiVaccineList.Add(tenLoaiVaccine);
                        }
                    }
                }
            }

            return dsGoiDictionary.Values.ToList();
        }

        // Trong DBContext/VaccineDB.cs

        public List<GoiVaccine> SearchDanhSachGoiTiem(string searchTerm, decimal? giaTu = null, decimal? giaDen = null)
        {
            List<GoiVaccine> dsGoi = new List<GoiVaccine>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                StringBuilder queryBuilder = new StringBuilder(@"
            SELECT MaGoi, TenGoi, MoTa, Gia FROM GOI_VACCINE
            WHERE 1=1");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                // 1. Điều kiện TÌM KIẾM (Tên Gói HOẶC Mô tả)
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    string searchPattern = "%" + searchTerm.Trim() + "%";
                    queryBuilder.Append(@" AND (ISNULL(TenGoi, '') COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @SearchPattern
                                 OR ISNULL(MoTa, '') COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @SearchPattern)");
                    cmd.Parameters.AddWithValue("@SearchPattern", searchPattern);
                }

                // 2. LỌC THEO GIÁ TỪ
                if (giaTu.HasValue && giaTu >= 0)
                {
                    queryBuilder.Append(" AND Gia >= @GiaTu ");
                    cmd.Parameters.AddWithValue("@GiaTu", giaTu.Value);
                }

                // 3. LỌC THEO GIÁ ĐẾN
                if (giaDen.HasValue && giaDen > 0)
                {
                    queryBuilder.Append(" AND Gia <= @GiaDen ");
                    cmd.Parameters.AddWithValue("@GiaDen", giaDen.Value);
                }

                queryBuilder.Append(" ORDER BY TenGoi");
                cmd.CommandText = queryBuilder.ToString();
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        GoiVaccine goi = new GoiVaccine
                        {
                            MaGoi = dr["MaGoi"] != DBNull.Value ? Convert.ToInt32(dr["MaGoi"]) : 0,
                            TenGoi = dr["TenGoi"]?.ToString(),
                            MoTa = dr["MoTa"]?.ToString(),
                            Gia = dr["Gia"] != DBNull.Value ? Convert.ToDecimal(dr["Gia"]) : 0m
                        };
                        dsGoi.Add(goi);
                    }
                }
            }

            // Gán chi tiết vaccine cho từng gói tìm thấy (Logic cần thiết cho Partial View)
            foreach (var goi in dsGoi)
            {
                // Giả định GetChiTietGoiTiem(int maGoi) tồn tại
                goi.VaccineList = GetChiTietGoiTiem(goi.MaGoi);
            }

            return dsGoi;
        }

        // === THÊM HÀM MỚI: LẤY TẤT CẢ LOẠI VACCINE ===
        public List<LoaiVaccine> GetAllLoaiVaccine()
        {
            List<LoaiVaccine> list = new List<LoaiVaccine>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT MaLoaiVaccine, TenLoaiVaccine FROM LOAI_VACCINE ORDER BY TenLoaiVaccine";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoaiVaccine
                        {
                            MaLoaiVaccine = Convert.ToInt32(dr["MaLoaiVaccine"]),
                            TenLoaiVaccine = dr["TenLoaiVaccine"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // === THÊM HÀM MỚI: LẤY TẤT CẢ NHÀ SẢN XUẤT ===
        public List<NhaSanXuat> GetAllNhaSanXuat()
        {
            List<NhaSanXuat> list = new List<NhaSanXuat>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT MaNSX, TenNSX, QuocGia FROM NHASANXUAT ORDER BY TenNSX";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new NhaSanXuat
                        {
                            MaNSX = Convert.ToInt32(dr["MaNSX"]),
                            TenNSX = dr["TenNSX"].ToString(),
                            QuocGia = dr["QuocGia"]?.ToString()
                        });
                    }
                }
            }
            return list;
        }


        public List<Vaccine> GetAllVaccines(int? maLoai = null, int? maNSX = null)
        {
            List<Vaccine> dsVaccine = new List<Vaccine>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                StringBuilder queryBuilder = new StringBuilder(@"
                SELECT
                    V.MaVaccine, V.TenVacXin, V.SoMuiKhuyenNghi, V.MoTa,
                    N.MaNSX, N.TenNSX, N.QuocGia,
                    L.MaLoaiVaccine, L.TenLoaiVaccine
                FROM VACCINE V
                LEFT JOIN NHASANXUAT N ON V.MaNSX = N.MaNSX
                LEFT JOIN LOAI_VACCINE L ON V.MaLoaiVaccine = L.MaLoaiVaccine
                WHERE 1=1 ");

                SqlCommand cmd = new SqlCommand();

                if (maLoai.HasValue && maLoai > 0)
                {
                    queryBuilder.Append(" AND V.MaLoaiVaccine = @MaLoaiVaccine ");
                    cmd.Parameters.AddWithValue("@MaLoaiVaccine", maLoai.Value);
                }
                if (maNSX.HasValue && maNSX > 0)
                {
                    queryBuilder.Append(" AND V.MaNSX = @MaNSX ");
                    cmd.Parameters.AddWithValue("@MaNSX", maNSX.Value);
                }

                queryBuilder.Append(" ORDER BY V.TenVacXin");

                cmd.CommandText = queryBuilder.ToString();
                cmd.Connection = conn;

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        // === MAPPING ĐẦY ĐỦ ===
                        Vaccine vc = new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"]?.ToString(),
                            TenVacXin = dr["TenVacXin"]?.ToString(),
                            SoMuiKhuyenNghi = dr["SoMuiKhuyenNghi"] != DBNull.Value ? Convert.ToInt32(dr["SoMuiKhuyenNghi"]) : (int?)null,
                            MoTa = dr["MoTa"]?.ToString(),
                            NhaSanXuat = new NhaSanXuat
                            {
                                MaNSX = dr["MaNSX"] != DBNull.Value ? Convert.ToInt32(dr["MaNSX"]) : 0,
                                TenNSX = dr["TenNSX"]?.ToString(),
                                QuocGia = dr["QuocGia"]?.ToString()
                            },
                            LoaiVaccine = new LoaiVaccine
                            {
                                MaLoaiVaccine = dr["MaLoaiVaccine"] != DBNull.Value ? Convert.ToInt32(dr["MaLoaiVaccine"]) : 0,
                                TenLoaiVaccine = dr["TenLoaiVaccine"]?.ToString()
                            }
                        };
                        dsVaccine.Add(vc);
                        // === KẾT THÚC MAPPING ===
                    }
                }
            }
            return dsVaccine;
        }



        public Vaccine GetVaccineById(string maVaccine)
        {
            Vaccine vaccine = null;
            maVaccine = maVaccine?.Trim();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // === QUERY ĐÃ SỬA: BỔ SUNG V.Gia ===
                string queryVaccine = @"
                SELECT
                    V.MaVaccine, V.TenVacXin, V.SoMuiKhuyenNghi, V.MoTa, V.Gia,
                    N.MaNSX, N.TenNSX, N.QuocGia,
                    L.MaLoaiVaccine, L.TenLoaiVaccine
                FROM VACCINE V
                LEFT JOIN NHASANXUAT N ON V.MaNSX = N.MaNSX
                LEFT JOIN LOAI_VACCINE L ON V.MaLoaiVaccine = L.MaLoaiVaccine
                WHERE V.MaVaccine = @MaVaccine";

                SqlCommand cmdVaccine = new SqlCommand(queryVaccine, conn);
                cmdVaccine.Parameters.AddWithValue("@MaVaccine", maVaccine);

                conn.Open();

                using (SqlDataReader dr = cmdVaccine.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        vaccine = new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"]?.ToString().Trim(),
                            TenVacXin = dr["TenVacXin"]?.ToString(),
                            SoMuiKhuyenNghi = dr["SoMuiKhuyenNghi"] != DBNull.Value ? Convert.ToInt32(dr["SoMuiKhuyenNghi"]) : (int?)null,
                            MoTa = dr["MoTa"]?.ToString(),
                            Gia = dr["Gia"] != DBNull.Value ? Convert.ToDecimal(dr["Gia"]) : 0m,
                            NhaSanXuat = new NhaSanXuat
                            {
                                MaNSX = dr["MaNSX"] != DBNull.Value ? Convert.ToInt32(dr["MaNSX"]) : 0,
                                TenNSX = dr["TenNSX"]?.ToString(),
                                QuocGia = dr["QuocGia"]?.ToString()
                            },
                            LoaiVaccine = new LoaiVaccine
                            {
                                MaLoaiVaccine = dr["MaLoaiVaccine"] != DBNull.Value ? Convert.ToInt32(dr["MaLoaiVaccine"]) : 0,
                                TenLoaiVaccine = dr["TenLoaiVaccine"]?.ToString()
                            },
                            PhacDo = new List<PhacDoTiem>() // Khởi tạo List Phác đồ (quan trọng cho Admin)
                        };
                    }
                }

                // === LOGIC TÁI SỬ DỤNG CHO PHÁC ĐỒ TIÊM (GIỮ NGUYÊN) ===
                if (vaccine != null)
                {
                    string queryPhacDo = @"
                        SELECT MaPhacDo, MuiThu, KhoangCachNgay, GhiChu
                        FROM PHACDO_TIEM
                        WHERE MaVaccine = @MaVaccine
                        ORDER BY MuiThu";

                    SqlCommand cmdPhacDo = new SqlCommand(queryPhacDo, conn);
                    cmdPhacDo.Parameters.AddWithValue("@MaVaccine", maVaccine);

                    using (SqlDataReader drPhacDo = cmdPhacDo.ExecuteReader())
                    {
                        while (drPhacDo.Read())
                        {
                            vaccine.PhacDo.Add(new PhacDoTiem
                            {
                                MaPhacDo = Convert.ToInt32(drPhacDo["MaPhacDo"]),
                                MaVaccine = maVaccine,
                                MuiThu = Convert.ToInt32(drPhacDo["MuiThu"]),
                                KhoangCachNgay = Convert.ToInt32(drPhacDo["KhoangCachNgay"]),
                                GhiChu = drPhacDo["GhiChu"]?.ToString()
                            });
                        }
                    }
                }
            }
            return vaccine;
        }


        // Trong DBContext/VaccineDB.cs
        public bool CreateVaccine(VaccineManageModel model)
        {
            // Cần TRIM MaVaccine ngay lúc đầu để đảm bảo tính nhất quán
            model.MaVaccine = model.MaVaccine?.Trim();

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    // Bỏ kiểm tra MaVaccine ở đây để tránh lỗi mất trạng thái Transaction.
                    // Nếu MaVaccine đã tồn tại, lỗi UNIQUE sẽ ném ra exception, và ta sẽ rollback.
                    // Tuy nhiên, vì mã được tạo tự động nên ta chỉ cần đảm bảo mã đó KHÔNG được insert hai lần.

                    // 1. Insert vào VACCINE table
                    string queryVaccine = @"
                    INSERT INTO VACCINE (MaVaccine, TenVacXin, MaNSX, MoTa, MaLoaiVaccine, SoMuiKhuyenNghi, Gia)
                    VALUES (@MaVaccine, @TenVacXin, @MaNSX, @MoTa, @MaLoaiVaccine, @SoMuiKhuyenNghi, @Gia)";


                    int soMuiKhuyenNghi = (model.PhacDo != null && model.PhacDo.Any()) ? (model.PhacDo.Count + 1) : 1;

                    SqlCommand cmdVaccine = new SqlCommand(queryVaccine, conn, transaction);
                    cmdVaccine.Parameters.AddWithValue("@MaVaccine", model.MaVaccine);
                    cmdVaccine.Parameters.AddWithValue("@TenVacXin", model.TenVacXin);
                    cmdVaccine.Parameters.AddWithValue("@MaNSX", (object)model.MaNSX ?? DBNull.Value);
                    cmdVaccine.Parameters.AddWithValue("@MoTa", (object)model.MoTa ?? DBNull.Value);
                    cmdVaccine.Parameters.AddWithValue("@MaLoaiVaccine", (object)model.MaLoaiVaccine ?? DBNull.Value);
                    cmdVaccine.Parameters.AddWithValue("@SoMuiKhuyenNghi", soMuiKhuyenNghi > 0 ? (object)soMuiKhuyenNghi : DBNull.Value);
                    cmdVaccine.Parameters.AddWithValue("@Gia", (object)model.Gia ?? DBNull.Value);

                    cmdVaccine.ExecuteNonQuery();

                    // 2. Insert vào PHACDO_TIEM table
                    if (model.PhacDo != null && model.PhacDo.Any())
                    {
                        string queryPhacDo = @"
                    INSERT INTO PHACDO_TIEM (MaVaccine, MuiThu, KhoangCachNgay, GhiChu)
                    VALUES (@MaVaccine, @MuiThu, @KhoangCachNgay, @GhiChu)";

                        int muiThuCounter = 1;
                        foreach (var pd in model.PhacDo)
                        {
                            SqlCommand cmdPhacDo = new SqlCommand(queryPhacDo, conn, transaction); // QUAN TRỌNG: Phải truyền transaction
                            cmdPhacDo.Parameters.AddWithValue("@MaVaccine", model.MaVaccine); // Dùng mã vừa Insert
                            cmdPhacDo.Parameters.AddWithValue("@MuiThu", muiThuCounter++);
                            cmdPhacDo.Parameters.AddWithValue("@KhoangCachNgay", pd.KhoangCachNgay);
                            cmdPhacDo.Parameters.AddWithValue("@GhiChu", (object)pd.GhiChu ?? DBNull.Value);

                            cmdPhacDo.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627) // Lỗi 2627: Primary Key Violation (Mã bị trùng)
                {
                    // Bắt lỗi trùng mã nếu có race condition xảy ra
                    transaction.Rollback();
                    return false;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    // Ném lỗi để Controller ghi log hoặc hiển thị thông báo chung
                    throw new Exception("Lỗi khi lưu chi tiết phác đồ. Vui lòng kiểm tra lại Phác đồ.", ex);
                }
            }
        }

        // Trong DBContext/VaccineDB.cs

        public string GetNextMaVaccine()
        {
            string nextMaVaccine = "VAC001";

            using (var conn = new SqlConnection(connectStr))
            {
                string queryLastId = @"
        SELECT TOP 1 MaVaccine
        FROM VACCINE
        WHERE MaVaccine LIKE 'VAC[0-9][0-9][0-9]%' 
        ORDER BY CAST(SUBSTRING(MaVaccine, 4, 3) AS INT) DESC";

                SqlCommand cmdLastId = new SqlCommand(queryLastId, conn);

                conn.Open();

                object result = cmdLastId.ExecuteScalar();

                string lastIdWithSpaces = result != null && result != DBNull.Value ? result.ToString() : null;
                string lastId = lastIdWithSpaces?.Trim(); // QUAN TRỌNG: TRIM

                if (!string.IsNullOrEmpty(lastId) && lastId.StartsWith("VAC") && lastId.Length == 6)
                {
                    if (int.TryParse(lastId.Substring(3), out int currentNum))
                    {
                        int nextNum = currentNum + 1;
                        nextMaVaccine = $"VAC{nextNum:D3}";
                    }
                }
            }
            return nextMaVaccine;
        }


        // Trong DBContext/VaccineDB.cs

        public VaccineManageModel GetVaccineForEdit(string maVaccine)
        {
            // 1. Tái sử dụng hàm GetVaccineById để lấy đầy đủ dữ liệu (Domain Model)
            // Hàm này đã bao gồm việc lấy PhacDoTiem.
            Vaccine fullVaccine = GetVaccineById(maVaccine);

            if (fullVaccine == null)
            {
                return null; // Không tìm thấy vaccine
            }

            // 2. Chuyển đổi (Mapping) từ Domain Model sang Form Model
            VaccineManageModel model = new VaccineManageModel
            {
                MaVaccine = fullVaccine.MaVaccine?.Trim(),
                TenVacXin = fullVaccine.TenVacXin,
                MoTa = fullVaccine.MoTa,
                Gia = fullVaccine.Gia,   // <-- THÊM DÒNG NÀY
                MaNSX = fullVaccine.NhaSanXuat?.MaNSX,
                MaLoaiVaccine = fullVaccine.LoaiVaccine?.MaLoaiVaccine,
                PhacDo = fullVaccine.PhacDo ?? new List<PhacDoTiem>()
            };

            return model;
        }


        // === THÊM HÀM MỚI: CẬP NHẬT VACCINE ===
        public bool UpdateVaccine(VaccineManageModel model)
        {
            model.MaVaccine = model.MaVaccine?.Trim();

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    // 1. TÍNH TOÁN LẠI Số Mũi Khuyến Nghị
                    // Số mũi khuyến nghị = Số mũi nhắc lại (PhacDo.Count) + 1 (mũi cơ sở)
                    int soMuiKhuyenNghi = (model.PhacDo != null && model.PhacDo.Any())
                                        ? (model.PhacDo.Count + 1)
                                        : 1;

                    // 2. Cập nhật thông tin chính của VACCINE (UPDATE)
                    string queryUpdate = @"
                UPDATE VACCINE
                SET TenVacXin = @TenVacXin, MaNSX = @MaNSX, MoTa = @MoTa, 
                    MaLoaiVaccine = @MaLoaiVaccine, SoMuiKhuyenNghi = @SoMuiKhuyenNghi,
                    Gia = @Gia
                WHERE MaVaccine = @MaVaccine";

                    SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@MaVaccine", model.MaVaccine);
                    cmdUpdate.Parameters.AddWithValue("@TenVacXin", model.TenVacXin);
                    cmdUpdate.Parameters.AddWithValue("@MaNSX", (object)model.MaNSX ?? DBNull.Value);
                    cmdUpdate.Parameters.AddWithValue("@MoTa", (object)model.MoTa ?? DBNull.Value);
                    cmdUpdate.Parameters.AddWithValue("@MaLoaiVaccine", (object)model.MaLoaiVaccine ?? DBNull.Value);
                    cmdUpdate.Parameters.AddWithValue("@Gia", (object)model.Gia ?? DBNull.Value);
                    // === GÁN GIÁ TRỊ ĐÃ TÍNH TOÁN LẠI ===
                    cmdUpdate.Parameters.AddWithValue("@SoMuiKhuyenNghi", soMuiKhuyenNghi);

                    cmdUpdate.ExecuteNonQuery();

                    // 3. XÓA TẤT CẢ PHÁC ĐỒ CŨ
                    string queryDeletePhacDo = "DELETE FROM PHACDO_TIEM WHERE MaVaccine = @MaVaccine";
                    SqlCommand cmdDeletePhacDo = new SqlCommand(queryDeletePhacDo, conn, transaction);
                    cmdDeletePhacDo.Parameters.AddWithValue("@MaVaccine", model.MaVaccine);
                    cmdDeletePhacDo.ExecuteNonQuery();

                    // 4. THÊM LẠI PHÁC ĐỒ MỚI
                    if (model.PhacDo != null && model.PhacDo.Any())
                    {
                        string queryPhacDo = @"
                    INSERT INTO PHACDO_TIEM (MaVaccine, MuiThu, KhoangCachNgay, GhiChu)
                    VALUES (@MaVaccine, @MuiThu, @KhoangCachNgay, @GhiChu)";

                        int muiThuCounter = 1;
                        foreach (var pd in model.PhacDo)
                        {
                            SqlCommand cmdPhacDo = new SqlCommand(queryPhacDo, conn, transaction);
                            cmdPhacDo.Parameters.AddWithValue("@MaVaccine", model.MaVaccine);
                            cmdPhacDo.Parameters.AddWithValue("@MuiThu", muiThuCounter++);
                            cmdPhacDo.Parameters.AddWithValue("@KhoangCachNgay", pd.KhoangCachNgay);
                            cmdPhacDo.Parameters.AddWithValue("@GhiChu", (object)pd.GhiChu ?? DBNull.Value);

                            cmdPhacDo.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
        // Trong DBContext/VaccineDB.cs

        public bool DeleteVaccine(string maVaccine)
        {
            // Đảm bảo MaVaccine không có khoảng trắng thừa
            maVaccine = maVaccine?.Trim();

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                var transaction = conn.BeginTransaction(); // Bắt đầu giao dịch

                try
                {
                    // 1. XÓA PHÁC ĐỒ TIÊM CỦA VACCINE LIÊN QUAN
                    // Phải xóa các bảng có khóa ngoại trỏ đến VACCINE trước
                    string queryDeletePhacDo = "DELETE FROM PHACDO_TIEM WHERE MaVaccine = @MaVaccine";
                    SqlCommand cmdDeletePhacDo = new SqlCommand(queryDeletePhacDo, conn, transaction);
                    cmdDeletePhacDo.Parameters.AddWithValue("@MaVaccine", maVaccine);
                    cmdDeletePhacDo.ExecuteNonQuery();

                    // 2. XÓA VACCINE
                    string queryDeleteVaccine = "DELETE FROM VACCINE WHERE MaVaccine = @MaVaccine";
                    SqlCommand cmdDeleteVaccine = new SqlCommand(queryDeleteVaccine, conn, transaction);
                    cmdDeleteVaccine.Parameters.AddWithValue("@MaVaccine", maVaccine);
                    cmdDeleteVaccine.ExecuteNonQuery();

                    transaction.Commit(); // Hoàn tất giao dịch
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback(); // Hoàn tác nếu có lỗi
                    return false;
                }
            }
        }

        public List<VaccineGoiSearchResult> SearchVaccineOrGoi(string keyword, int maCoSo)
        {
            var list = new List<VaccineGoiSearchResult>();
            string searchPattern = "%" + (keyword?.Trim() ?? "") + "%";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // =================================================================================
                // TRUY VẤN 1: LẤY VẮC XIN LẺ (GIỮ NGUYÊN)
                // =================================================================================
                string queryVC = @"
        SELECT 
            MIN(LV.MaLo) AS Id, 
            V.TenVacXin AS TenHienThi,
            'Lẻ' AS Loai, 
            V.Gia 
        FROM LO_VACCINE LV
        JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
        JOIN TONKHO_COSO TKCS ON LV.MaLo = TKCS.MaLo
        WHERE (V.TenVacXin COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword 
               OR V.MoTa COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword)
          AND LV.HanSuDung > GETDATE()
          AND TKCS.MaCoSo = @MaCoSo
          AND TKCS.SoLuongHienTai > 0
        GROUP BY 
            V.MaVaccine, V.TenVacXin, V.Gia";

                // =================================================================================
                // TRUY VẤN 2: LẤY GÓI VẮC XIN (ĐÃ SỬA LOGIC DISTINCT)
                // =================================================================================
                // Logic: 
                // Gói được hiển thị KHI VÀ CHỈ KHI:
                // Tổng số LOẠI vắc xin (Unique) cấu thành nên gói
                // BẰNG
                // Tổng số LOẠI vắc xin thuộc gói đó mà ĐANG CÓ HÀNG (tại cơ sở này, còn hạn, tồn > 0)
                string queryGoi = @"
        SELECT 
            'GOI' + CAST(G.MaGoi AS VARCHAR(10)) AS Id, 
            G.TenGoi AS TenHienThi, 
            'Gói' AS Loai, 
            G.Gia
        FROM GOI_VACCINE G
        WHERE 
            (G.TenGoi COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword 
             OR G.MoTa COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Keyword)
        AND 
            -- VẾ TRÁI: Đếm xem gói này được cấu tạo từ bao nhiêu loại vắc xin khác nhau
            (SELECT COUNT(DISTINCT CT.MaVaccine) 
             FROM CHITIET_GOIVACCINE CT 
             WHERE CT.MaGoi = G.MaGoi) 
            = 
            -- VẾ PHẢI: Đếm xem có bao nhiêu loại vắc xin trong gói này đang CÓ HÀNG KHẢ DỤNG
            (SELECT COUNT(DISTINCT CT.MaVaccine)
             FROM CHITIET_GOIVACCINE CT
             -- Join sang bảng Lô và Tồn kho để kiểm tra tình trạng hàng
             JOIN LO_VACCINE LV ON CT.MaVaccine = LV.MaVaccine
             JOIN TONKHO_COSO TKCS ON LV.MaLo = TKCS.MaLo
             WHERE CT.MaGoi = G.MaGoi       -- Chỉ xét các vắc xin thuộc gói này
               AND LV.HanSuDung > GETDATE() -- Lô phải còn hạn
               AND TKCS.MaCoSo = @MaCoSo    -- Phải ở đúng cơ sở của nhân viên
               AND TKCS.SoLuongHienTai > 0  -- Phải còn tồn kho thực tế
            )";

                // GỘP 2 KẾT QUẢ
                string finalQuery = queryVC + " UNION ALL " + queryGoi + " ORDER BY Loai, TenHienThi";

                SqlCommand cmd = new SqlCommand(finalQuery, conn);
                cmd.Parameters.AddWithValue("@Keyword", searchPattern);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new VaccineGoiSearchResult
                        {
                            Id = dr["Id"].ToString().Trim(),
                            TenHienThi = dr["TenHienThi"].ToString(),
                            Loai = dr["Loai"].ToString(),
                            Gia = Convert.ToDecimal(dr["Gia"])
                        });
                    }
                }
            }
            return list;
        }


        // === (MỚI) BẠN CÓ THỂ ĐÃ BỎ SÓT HÀM NÀY ===
        // HÀM KIỂM TRA TỒN KHO CHO TRANG ĐẶT LỊCH
        public Select2ResultItem GetVaccineOrGoiDetailsIfAvailable(string id, int maCoSo)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                if (id.StartsWith("GOI"))
                {
                    // --- XỬ LÝ GÓI VẮC XIN ---
                    int maGoi = Convert.ToInt32(id.Replace("GOI", "").Trim());
                    string query = "SELECT MaGoi, TenGoi, Gia FROM GOI_VACCINE WHERE MaGoi = @MaGoi";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaGoi", maGoi);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Select2ResultItem
                            {
                                Id = id,
                                TenHienThi = dr["TenGoi"].ToString(),
                                Gia = Convert.ToDecimal(dr["Gia"]),
                                Loai = "Gói"
                            };
                        }
                    }
                }
                else
                {
                    // --- XỬ LÝ VẮC XIN LẺ (THEO MaVaccine) ---
                    string maVaccine = id;
                    string query = @"
                SELECT TOP 1
                    LV.MaLo, V.TenVacXin, LV.HanSuDung, V.Gia
                FROM VACCINE V
                JOIN LO_VACCINE LV ON V.MaVaccine = LV.MaVaccine
                JOIN TONKHO_COSO TK ON LV.MaLo = TK.MaLo
                WHERE 
                    V.MaVaccine = @MaVaccine 
                    AND TK.MaCoSo = @MaCoSo
                    AND TK.SoLuongHienTai > 0
                    AND LV.HanSuDung > GETDATE()
                ORDER BY
                    LV.HanSuDung DESC"; // Lấy Lô có HSD xa nhất

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaVaccine", maVaccine);
                    cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string maLoTimDuoc = dr["MaLo"].ToString();
                            string tenHienThi = $"{dr["TenVacXin"]}";
                            //string tenHienThi = $"{dr["TenVacXin"]} (Lô: {maLoTimDuoc}, HSD: {Convert.ToDateTime(dr["HanSuDung"]).ToString("dd/MM/yyyy")})";
                            return new Select2ResultItem
                            {
                                Id = maLoTimDuoc, // Trả về MaLo
                                TenHienThi = tenHienThi,
                                Gia = Convert.ToDecimal(dr["Gia"]),
                                Loai = "Lẻ"
                            };
                        }
                    }
                }
            }
            return null; // Không tìm thấy hoặc không có sẵn
        }
        public List<PhacDoGoiItem> GetPhacDoGoiByMaGoi(int maGoi)
        {
            var list = new List<PhacDoGoiItem>();

            using (var conn = new SqlConnection(connectStr))
            {
                string query = @"
            SELECT PD.MaPhacDoGoi, PD.MaGoi, PD.MaVaccine,
                   PD.ThuTuMui, PD.KhoangCachNgay, PD.GhiChu,
                   V.TenVacXin
            FROM PHACDO_GOI PD
            JOIN VACCINE V ON PD.MaVaccine = V.MaVaccine
            WHERE PD.MaGoi = @MaGoi
            ORDER BY PD.ThuTuMui";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGoi", maGoi);

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new PhacDoGoiItem
                        {
                            MaPhacDoGoi = Convert.ToInt32(dr["MaPhacDoGoi"]),
                            MaGoi = maGoi,
                            MaVaccine = dr["MaVaccine"].ToString(),
                            ThuTuMui = Convert.ToInt32(dr["ThuTuMui"]),
                            KhoangCachNgay = Convert.ToInt32(dr["KhoangCachNgay"]),
                            GhiChu = dr["GhiChu"]?.ToString(),
                            TenVaccine = dr["TenVacXin"]?.ToString()
                        });
                    }
                }
            }

            return list;
        }
        public GoiVaccine GetGoiVaccineById(int maGoi)
        {
            GoiVaccine goi = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1) Lấy gói
                string queryGoi = "SELECT MaGoi, TenGoi, MoTa, Gia FROM GOI_VACCINE WHERE MaGoi = @MaGoi";
                SqlCommand cmdGoi = new SqlCommand(queryGoi, conn);
                cmdGoi.Parameters.AddWithValue("@MaGoi", maGoi);

                using (SqlDataReader dr = cmdGoi.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        goi = new GoiVaccine
                        {
                            MaGoi = maGoi,
                            TenGoi = dr["TenGoi"]?.ToString(),
                            MoTa = dr["MoTa"]?.ToString(),
                            Gia = dr["Gia"] != DBNull.Value ? Convert.ToDecimal(dr["Gia"]) : 0m,
                            VaccineList = new List<ChiTietGoiVaccineItem>(),
                            PhacDoGoi = new List<PhacDoGoiItem>()
                        };
                    }
                }

                if (goi == null) return null;

                // 2) Lấy danh sách vaccine trong gói
                goi.VaccineList = GetChiTietGoiTiem(maGoi);

                // 3) Lấy phác đồ gói
                goi.PhacDoGoi = GetPhacDoGoiByMaGoi(maGoi);

                return goi;
            }
        }
    }
}