using QLTiemChung_Web.Models;
using QLTiemChung_Web.Services;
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
    public class HoaDonDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        private HoaDon ReadHoaDon(SqlDataReader dr)
        {
            return new HoaDon
            {
                MaHD = Convert.ToInt32(dr["MaHD"]),
                MaKH = dr["MaKH"].ToString(),
                MaPhieuTiem = dr["MaPhieuTiem"] != DBNull.Value ? (int?)dr["MaPhieuTiem"] : null,
                NgayThanhToan = dr["NgayThanhToan"] != DBNull.Value ? (DateTime?)dr["NgayThanhToan"] : null,
                TongTien = dr["TongTien"] != DBNull.Value ? (decimal?)dr["TongTien"] : 0,
                TrangThaiThanhToan = dr["TrangThaiThanhToan"].ToString(),
                HinhThucThanhToan = dr["HinhThucThanhToan"].ToString()
            };
        }

        private PhieuDKGoi ReadPhieuDKGoi(SqlDataReader dr)
        {
            return new PhieuDKGoi
            {
                MaPhieuDKGoi = Convert.ToInt32(dr["MaPhieuDKGoi"]),
                MaGoi = Convert.ToInt32(dr["MaGoi"]),
                MaKH = dr["MaKH"].ToString(),
                SoMuiDaTiem = Convert.ToInt32(dr["SoMuiDaTiem"]),
                DonGia = Convert.ToDecimal(dr["DonGia"]),
                ThanhTien = Convert.ToDecimal(dr["ThanhTien"]),
                NgayThanhToan = dr["NgayThanhToan"] != DBNull.Value ? (DateTime?)dr["NgayThanhToan"] : null,
                TrangThaiThanhToan = dr["TrangThaiThanhToan"].ToString(),
                HinhThucThanhToan = dr["HinhThucThanhToan"].ToString()
            };
        }
        public List<HoaDon> GetAllHoaDon()
        {
            var list = new List<HoaDon>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM HOADON";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(ReadHoaDon(dr));
            }
            return list;
        }

        public List<PhieuDKGoi> GetAllPhieuDKGoi()
        {
            var list = new List<PhieuDKGoi>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM PHIEUDK_GOI";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(ReadPhieuDKGoi(dr));
            }
            return list;
        }

        public HoaDon GetHoaDonById(int maHD)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM HOADON WHERE MaHD=@MaHD";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                conn.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read()) return ReadHoaDon(dr);
            }
            return null;
        }

        public PhieuDKGoi GetPhieuDKGoiById(int maPhieu)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM PHIEUDK_GOI WHERE MaPhieuDKGoi=@MaPhieuDKGoi";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuDKGoi", maPhieu);
                conn.Open();
                var dr = cmd.ExecuteReader();
                if (dr.Read()) return ReadPhieuDKGoi(dr);
            }
            return null;
        }

        public void CreateHoaDon(HoaDon hd)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"INSERT INTO HOADON (MaKH, MaPhieuTiem, NgayThanhToan, TongTien, TrangThaiThanhToan, HinhThucThanhToan)
                                 VALUES (@MaKH, @MaPhieuTiem, @NgayThanhToan, @TongTien, @TrangThaiThanhToan, @HinhThucThanhToan)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", hd.MaKH);
                cmd.Parameters.AddWithValue("@MaPhieuTiem", (object)hd.MaPhieuTiem ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgayThanhToan", (object)hd.NgayThanhToan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TongTien", (object)hd.TongTien ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThaiThanhToan", hd.TrangThaiThanhToan);
                cmd.Parameters.AddWithValue("@HinhThucThanhToan", hd.HinhThucThanhToan);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CreatePhieuDKGoi(PhieuDKGoi pdkg)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"INSERT INTO PHIEUDK_GOI (MaGoi, MaKH, SoMuiDaTiem, DonGia, ThanhTien, TinhTrang)
                                 VALUES (@MaGoi, @MaKH, @SoMuiDaTiem, @DonGia, @ThanhTien, @TinhTrang)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGoi", pdkg.MaGoi);
                cmd.Parameters.AddWithValue("@MaKH", pdkg.MaKH);
                cmd.Parameters.AddWithValue("@SoMuiDaTiem", pdkg.SoMuiDaTiem);
                cmd.Parameters.AddWithValue("@DonGia", pdkg.DonGia);
                cmd.Parameters.AddWithValue("@ThanhTien", pdkg.ThanhTien);
                cmd.Parameters.AddWithValue("@TinhTrang", pdkg.TinhTrang);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateHoaDon(HoaDon hd)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"UPDATE HOADON
                                 SET MaKH=@MaKH, MaPhieuTiem=@MaPhieuTiem, NgayThanhToan=@NgayThanhToan,
                                     TongTien=@TongTien, TrangThaiThanhToan=@TrangThaiThanhToan, HinhThucThanhToan=@HinhThucThanhToan
                                 WHERE MaHD=@MaHD";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
                cmd.Parameters.AddWithValue("@MaKH", hd.MaKH);
                cmd.Parameters.AddWithValue("@MaPhieuTiem", (object)hd.MaPhieuTiem ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgayThanhToan", (object)hd.NgayThanhToan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TongTien", (object)hd.TongTien ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThaiThanhToan", hd.TrangThaiThanhToan);
                cmd.Parameters.AddWithValue("@HinhThucThanhToan", hd.HinhThucThanhToan);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePhieuDKGoi(PhieuDKGoi pdkg)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"UPDATE PHIEUDK_GOI
                                 SET MaGoi=@MaGoi, MaKH=@MaKH, SoMuiDaTiem=@SoMuiDaTiem,
                                     DonGia=@DonGia, ThanhTien=@ThanhTien, TinhTrang=@TinhTrang
                                 WHERE MaPhieuDKGoi=@MaPhieuDKGoi";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuDKGoi", pdkg.MaPhieuDKGoi);
                cmd.Parameters.AddWithValue("@MaGoi", pdkg.MaGoi);
                cmd.Parameters.AddWithValue("@MaKH", pdkg.MaKH);
                cmd.Parameters.AddWithValue("@SoMuiDaTiem", pdkg.SoMuiDaTiem);
                cmd.Parameters.AddWithValue("@DonGia", pdkg.DonGia);
                cmd.Parameters.AddWithValue("@ThanhTien", pdkg.ThanhTien);
                cmd.Parameters.AddWithValue("@TinhTrang", pdkg.TinhTrang);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteHoaDon(int maHD)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "DELETE FROM HOADON WHERE MaHD=@MaHD";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePhieuDKGoi(int maPhieu)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "DELETE FROM PHIEUDK_GOI WHERE MaPhieuDKGoi=@MaPhieuDKGoi";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuDKGoi", maPhieu);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<HoaDon> GetHoaDonByDateRange(DateTime from, DateTime to, int maCoSo = 0)
        {
            var list = new List<HoaDon>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
                    SELECT H.* FROM HOADON H
                    JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
                    WHERE CAST(H.NgayThanhToan AS DATE) BETWEEN @From AND @To
                      AND H.TrangThaiThanhToan = N'Đã thanh toán'
                      AND (@MaCoSo = 0 OR PT.MaCoSo = @MaCoSo)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@From", from);
                cmd.Parameters.AddWithValue("@To", to);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) list.Add(ReadHoaDon(dr));
                }
            }
            return list;
        }

        public List<PhieuDKGoi> GetPhieuDKGoiByDateRange(DateTime from, DateTime to, int maCoSo = 0)
        {
            var list = new List<PhieuDKGoi>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
                    SELECT DISTINCT P.* FROM PHIEUDK_GOI P
                    JOIN PHIEUTIEM PT ON P.MaPhieuDKGoi = PT.MaPhieuDKGoi
                    WHERE CAST(P.NgayThanhToan AS DATE) BETWEEN @From AND @To
                      AND P.TrangThaiThanhToan = N'Đã thanh toán'
                      AND (@MaCoSo = 0 OR PT.MaCoSo = @MaCoSo)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@From", from);
                cmd.Parameters.AddWithValue("@To", to);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) list.Add(ReadPhieuDKGoi(dr));
                }
            }
            return list;
        }

        // --- HÀM 1: TÌM KIẾM PHIẾU ĐĂNG KÝ CẦN THANH TOÁN (ĐÃ SỬA LỖI) ---

        public List<HoaDonIndexViewModel> SearchHoaDonChoThanhToan(HoaDonFilterModel filter)
        {
            var list = new List<HoaDonIndexViewModel>();

            if (filter.TrangThaiThanhToan == null) filter.TrangThaiThanhToan = "Chưa thanh toán";
            string searchSDT = filter.SDT?.Trim() ?? "";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                StringBuilder queryBuilder = new StringBuilder(@"
            SELECT 
                PDK.MaPhieuDK, 
                KH.HoTen AS TenNguoiDK, 
                KH.SDT AS SDTNguoiDK,
                PDK.NgayDangKy, 
                PDK.HinhThucDangKy, 
                PDK.TrangThai AS TrangThaiPDK,

                -- 1. TÍNH TỔNG TIỀN PHẢI THU (Chỉ tính phiếu CHƯA HỦY)
                (
                    -- A. Tiền Vắc xin Lẻ
                    ISNULL((
                        SELECT SUM(H.TongTien) 
                        FROM HOADON H 
                        JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
                        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                        WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK 
                          AND H.TrangThaiThanhToan = N'Chưa thanh toán'
                          AND PT.TrangThai != N'Đã hủy' -- <== BỎ QUA PHIẾU HỦY
                    ), 0)
                    +
                    -- B. Tiền Gói
                    ISNULL((
                        SELECT SUM(DISTINCT PDG.ThanhTien)
                        FROM PHIEUDK_GOI PDG
                        JOIN PHIEUTIEM PT ON PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi
                        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                        WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK
                          AND PDG.TrangThaiThanhToan = N'Chưa thanh toán'
                          AND PT.TrangThai != N'Đã hủy' -- <== BỎ QUA PHIẾU HỦY
                    ), 0)
                ) AS TongTienPhaiThu,

                -- 2. XÁC ĐỊNH TRẠNG THÁI THANH TOÁN (Chỉ xét phiếu CHƯA HỦY)
                CASE 
                    WHEN EXISTS (
                        SELECT 1 FROM HOADON H 
                        JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
                        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                        WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK 
                          AND H.TrangThaiThanhToan = N'Chưa thanh toán'
                          AND PT.TrangThai != N'Đã hủy' -- <== QUAN TRỌNG
                    ) OR EXISTS (
                        SELECT 1 FROM PHIEUDK_GOI PDG 
                        JOIN PHIEUTIEM PT ON PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi
                        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                        WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK 
                          AND PDG.TrangThaiThanhToan = N'Chưa thanh toán'
                          AND PT.TrangThai != N'Đã hủy' -- <== QUAN TRỌNG
                    ) THEN N'Chưa thanh toán'
                    ELSE N'Đã thanh toán'
                END AS TrangThaiTT

            FROM PHIEUDANGKY PDK
            JOIN KHACHHANG KH ON PDK.MaKHDK = KH.MaKH
            WHERE 1=1 
            
            -- 3. ĐIỀU KIỆN LỌC CHÍNH:
            -- Chỉ hiện Phiếu ĐK nếu nó có ít nhất 1 phiếu tiêm CON chưa bị hủy
            AND EXISTS (
                SELECT 1 
                FROM NGUOI_TIEM_DK NTDK 
                JOIN PHIEUTIEM PT ON NTDK.MaNguoiDK = PT.MaNguoiDK
                WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK 
                  AND PT.TrangThai != N'Đã hủy' -- <== QUAN TRỌNG
            )
        ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                // --- CÁC BỘ LỌC (Giữ nguyên) ---
                if (filter.NgayDangKy.HasValue)
                {
                    queryBuilder.Append(" AND CAST(PDK.NgayDangKy AS DATE) >= @NgayBatDau ");
                    cmd.Parameters.AddWithValue("@NgayBatDau", filter.NgayDangKy.Value.Date);
                }
                if (filter.NgayKetThuc.HasValue)
                {
                    queryBuilder.Append(" AND CAST(PDK.NgayDangKy AS DATE) <= @NgayKetThuc ");
                    cmd.Parameters.AddWithValue("@NgayKetThuc", filter.NgayKetThuc.Value.Date);
                }
                if (!string.IsNullOrEmpty(searchSDT))
                {
                    queryBuilder.Append(" AND (KH.SDT LIKE @SDT OR KH.HoTen LIKE @SDT) ");
                    cmd.Parameters.AddWithValue("@SDT", "%" + searchSDT + "%");
                }
                if (filter.MaPhieuDK.HasValue && filter.MaPhieuDK > 0)
                {
                    queryBuilder.Append(" AND PDK.MaPhieuDK = @MaPhieuDK ");
                    cmd.Parameters.AddWithValue("@MaPhieuDK", filter.MaPhieuDK.Value);
                }

                // --- LỌC THEO TRẠNG THÁI TÍNH TOÁN ---
                queryBuilder.Append(@"
            GROUP BY PDK.MaPhieuDK, KH.HoTen, KH.SDT, PDK.NgayDangKy, PDK.HinhThucDangKy, PDK.TrangThai
            HAVING 
            (
                CASE 
                    WHEN EXISTS (
                        SELECT 1 FROM HOADON H 
                        JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
                        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                        WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK 
                          AND H.TrangThaiThanhToan = N'Chưa thanh toán'
                          AND PT.TrangThai != N'Đã hủy'
                    ) OR EXISTS (
                        SELECT 1 FROM PHIEUDK_GOI PDG 
                        JOIN PHIEUTIEM PT ON PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi
                        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                        WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK 
                          AND PDG.TrangThaiThanhToan = N'Chưa thanh toán'
                          AND PT.TrangThai != N'Đã hủy'
                    ) THEN N'Chưa thanh toán'
                    ELSE N'Đã thanh toán'
                END
            ) = @FilterTrangThaiTT

            ORDER BY PDK.NgayDangKy DESC
        ");

                cmd.Parameters.AddWithValue("@FilterTrangThaiTT", filter.TrangThaiThanhToan);
                cmd.CommandText = queryBuilder.ToString();

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new HoaDonIndexViewModel
                        {
                            MaPhieuDK = Convert.ToInt32(dr["MaPhieuDK"]),
                            TenNguoiDangKy = dr["TenNguoiDK"].ToString(),
                            SDTNguoiDangKy = dr["SDTNguoiDK"].ToString(),
                            NgayDangKy = Convert.ToDateTime(dr["NgayDangKy"]),
                            HinhThucDangKy = dr["HinhThucDangKy"].ToString(),
                            TrangThaiPhieuDK = dr["TrangThaiPDK"].ToString(),

                            // Không map TrangThaiKhamSangLoc nữa
                            TrangThaiThanhToan = dr["TrangThaiTT"].ToString(),
                            TongTienPhaiThu = Convert.ToDecimal(dr["TongTienPhaiThu"])
                        });
                    }
                }
            }
            return list;
        }

        public decimal GetTongTienDaThanhToanCuaPDK(int maPhieuDK)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                string query = @"
            DECLARE @TongTienLe DECIMAL(18,2) = 0;
            DECLARE @TongTienGoi DECIMAL(18,2) = 0;

            -- 1. Tính tổng tiền Lẻ ĐÃ THANH TOÁN
            -- (Mỗi hóa đơn lẻ chỉ ứng với 1 phiếu tiêm, nên SUM bình thường là đúng)
            SELECT @TongTienLe = ISNULL(SUM(H.TongTien), 0)
            FROM HOADON H
            JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            WHERE NTDK.MaPhieuDK = @MaPhieuDK 
              AND H.TrangThaiThanhToan = N'Đã thanh toán';

            -- 2. Tính tổng tiền Gói ĐÃ THANH TOÁN (SỬA LẠI)
            -- (Dùng Subquery + DISTINCT để chỉ lấy mỗi Mã Phiếu Gói 1 lần duy nhất)
            SELECT @TongTienGoi = ISNULL(SUM(T.ThanhTien), 0)
            FROM (
                SELECT DISTINCT PDG.MaPhieuDKGoi, PDG.ThanhTien
                FROM PHIEUDK_GOI PDG
                JOIN PHIEUTIEM PT ON PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi
                JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                WHERE NTDK.MaPhieuDK = @MaPhieuDK 
                  AND PDG.TrangThaiThanhToan = N'Đã thanh toán' -- Dùng Trạng thái cho chuẩn
            ) AS T;

            SELECT @TongTienLe + @TongTienGoi;
        ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

                return (decimal)cmd.ExecuteScalar();
            }
        }


        // --- HÀM 2: CẬP NHẬT TRẠNG THÁI THANH TOÁN (DÙNG TRANSACTION) ---

        public bool XacNhanThanhToanVaTruKho_PhieuDK(int maPhieuDK, string hinhThucTT)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    DateTime ngayTT = DateTime.Now;
                    int rowsAffected = 0;

                    // --- BƯỚC 1: CẬP NHẬT TRẠNG THÁI THANH TOÁN (HOADON & PHIEUDK_GOI) ---
                    // (Giữ nguyên code cũ)
                    string updateHD = @"UPDATE H SET H.TrangThaiThanhToan = N'Đã thanh toán', H.NgayThanhToan = @NgayTT, H.HinhThucThanhToan = @HinhThucTT
                                FROM HOADON H JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                                WHERE NTDK.MaPhieuDK = @MaPhieuDK AND H.TrangThaiThanhToan = N'Chưa thanh toán' AND PT.Loai = N'Lẻ';";
                    using (SqlCommand cmd = new SqlCommand(updateHD, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK); cmd.Parameters.AddWithValue("@NgayTT", ngayTT); cmd.Parameters.AddWithValue("@HinhThucTT", hinhThucTT);
                        rowsAffected += cmd.ExecuteNonQuery();
                    }

                    string updatePDG = @"UPDATE PDG SET PDG.TrangThaiThanhToan = N'Đã thanh toán', PDG.NgayThanhToan = @NgayTT, PDG.HinhThucThanhToan = @HinhThucTT
                                 FROM PHIEUDK_GOI PDG JOIN PHIEUTIEM PT ON PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                                 WHERE NTDK.MaPhieuDK = @MaPhieuDK AND PDG.TrangThaiThanhToan = N'Chưa thanh toán' AND PT.Loai = N'Gói';";
                    using (SqlCommand cmd = new SqlCommand(updatePDG, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK); cmd.Parameters.AddWithValue("@NgayTT", ngayTT); cmd.Parameters.AddWithValue("@HinhThucTT", hinhThucTT);
                        rowsAffected += cmd.ExecuteNonQuery();
                    }

                    // (Tùy chọn) Nếu rowsAffected == 0 -> Có thể return false hoặc tiếp tục (để xử lý trường hợp đã thanh toán nhưng chưa check-in)

                    // --- BƯỚC 2: LẤY DANH SÁCH PHIẾU TIÊM ---
                    string queryGetPhieuTiem = @"
                SELECT 
                    PT.MaPhieu, PT.MaCoSo, 
                    (SELECT TOP 1 NgayHen FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = PT.MaPhieu) AS NgayHen
                FROM PHIEUTIEM PT
                JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                WHERE NTDK.MaPhieuDK = @MaPhieuDK";

                    SqlCommand cmdGetPT = new SqlCommand(queryGetPhieuTiem, conn, transaction);
                    cmdGetPT.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

                    var phieuTiemList = new List<PhieuTiemShortInfo>();
                    using (SqlDataReader dr = cmdGetPT.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            phieuTiemList.Add(new PhieuTiemShortInfo
                            {
                                MaPhieu = Convert.ToInt32(dr["MaPhieu"]),
                                MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                                NgayHen = dr["NgayHen"] != DBNull.Value ? Convert.ToDateTime(dr["NgayHen"]) : DateTime.MinValue
                            });
                        }
                    }

                    foreach (var pt in phieuTiemList)
                    {
                        // --- BƯỚC 3: TRỪ KHO (Giữ nguyên) ---
                        string queryGetMaLo = "SELECT MaLo FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = @MaPhieu";
                        SqlCommand cmdGetMaLo = new SqlCommand(queryGetMaLo, conn, transaction);
                        cmdGetMaLo.Parameters.AddWithValue("@MaPhieu", pt.MaPhieu);
                        var maLoList = new List<string>();
                        using (SqlDataReader drLo = cmdGetMaLo.ExecuteReader()) { while (drLo.Read()) { maLoList.Add(drLo["MaLo"].ToString()); } }

                        foreach (var maLo in maLoList)
                        {
                            string queryUpdateKho = "UPDATE TONKHO_COSO SET SoLuongHienTai = SoLuongHienTai - 1 WHERE MaCoSo = @MaCoSo AND MaLo = @MaLo AND SoLuongHienTai > 0";
                            SqlCommand cmdUpdateKho = new SqlCommand(queryUpdateKho, conn, transaction);
                            cmdUpdateKho.Parameters.AddWithValue("@MaCoSo", pt.MaCoSo);
                            cmdUpdateKho.Parameters.AddWithValue("@MaLo", maLo);
                            cmdUpdateKho.ExecuteNonQuery();
                        }

                        // --- BƯỚC 4: ĐIỀU PHỐI TỰ ĐỘNG (LOGIC MỚI) ---
                        if (pt.NgayHen.Date == DateTime.Today)
                        {
                            // Kiểm tra xem đã Khám Sàng Lọc chưa?
                            string queryCheckKSL = "SELECT KetLuan FROM PHIEUKHAMSANGLOC WHERE MaPhieu = @MaPhieu";
                            SqlCommand cmdCheckKSL = new SqlCommand(queryCheckKSL, conn, transaction);
                            cmdCheckKSL.Parameters.AddWithValue("@MaPhieu", pt.MaPhieu);

                            object resultKSL = cmdCheckKSL.ExecuteScalar();
                            string ketLuan = resultKSL?.ToString();

                            if (ketLuan == "Đủ điều kiện")
                            {
                                // A. Đã khám & Đạt -> Cấp số vào PHÒNG TIÊM
                                GanPhongTiem_Internal(pt.MaPhieu, pt.MaCoSo, pt.NgayHen, conn, transaction);
                            }
                            else
                            {
                                //// B. Chưa khám (NULL) hoặc Không đạt -> Cấp số vào PHÒNG KHÁM
                                //CheckIn_Internal(pt.MaPhieu, pt.MaCoSo, pt.NgayHen, conn, transaction);
                            }
                        }

                        // --- BƯỚC 5: HANGFIRE ---
                        DateTime ngayHenGoc = pt.NgayHen.Date;
                        if (ngayHenGoc > DateTime.Today)
                        {
                            DateTime thoiDiemGui = ngayHenGoc.AddDays(-7).AddHours(9);
                            if (thoiDiemGui < DateTime.Now) thoiDiemGui = ngayHenGoc.AddDays(-1).AddHours(9);
                            if (thoiDiemGui < DateTime.Now) thoiDiemGui = DateTime.Now.AddMinutes(2);

                            Hangfire.BackgroundJob.Schedule(
                               () => new PhieuDangKyDB().NhacLichTiemTask(pt.MaPhieu),
                               thoiDiemGui
                           );
                        }
                    }

                    transaction.Commit();
                    try
                    {
                        // 1. Lấy thông tin đầy đủ của phiếu đăng ký
                        var emailData = GetThongTinEmailXacNhan(maPhieuDK);

                        if (emailData != null)
                        {
                            // 2. Gọi EmailService để gửi
                            EmailService emailService = new EmailService();
                            emailService.SendPaymentConfirmation(emailData);
                        }
                    }
                    catch (Exception exEmail)
                    {
                        // Chỉ log lỗi (ví dụ in ra Output), không làm ảnh hưởng đến giao dịch đã thành công
                        System.Diagnostics.Debug.WriteLine("Lỗi gửi email thanh toán: " + exEmail.Message);
                    }
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // === HÀM HELPER (PRIVATE): CHECK-IN TRONG TRANSACTION ===
        // (Hàm này được tách ra từ hàm cũ để tái sử dụng)
        private void CheckIn_Internal(int maPhieuTiem, int maCoSo, DateTime ngayHen, SqlConnection conn, SqlTransaction transaction)
        {
            // 1. Kiểm tra xem đã có phiếu khám chưa (tránh trùng)
            string queryCheck = "SELECT count(*) FROM PHIEUKHAMSANGLOC WHERE MaPhieu = @MaPhieu";
            SqlCommand cmdCheck = new SqlCommand(queryCheck, conn, transaction);
            cmdCheck.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
            if ((int)cmdCheck.ExecuteScalar() > 0) return; // Đã có rồi thì thôi

            // 2. Tìm phòng KSL vắng nhất
            int maPhongDuocChon = 0;
            string queryFindRoom = @"
        SELECT TOP 1 P.MaPhong, COUNT(KSL.MaPhieu) AS SoLuong
        FROM PHONG P
        LEFT JOIN PHIEUKHAMSANGLOC KSL ON P.MaPhong = KSL.MaPhong AND CAST(KSL.NgayKham AS DATE) = @NgayHen
        WHERE P.MaCoSo = @MaCoSo AND P.LoaiPhong = N'Khám sàng lọc' AND P.TrangThai = 1
        GROUP BY P.MaPhong ORDER BY SoLuong ASC, P.MaPhong ASC";

            SqlCommand cmdFindRoom = new SqlCommand(queryFindRoom, conn, transaction);
            cmdFindRoom.Parameters.AddWithValue("@MaCoSo", maCoSo);
            cmdFindRoom.Parameters.Add("@NgayHen", SqlDbType.Date).Value = ngayHen.Date;

            object resRoom = cmdFindRoom.ExecuteScalar();
            if (resRoom != null) maPhongDuocChon = (int)resRoom;

            if (maPhongDuocChon == 0) return; // Không tìm thấy phòng

            // 3. Lấy STT mới
            int newSTT = 1;
            string queryMaxSTT = @"
        SELECT ISNULL(MAX(STT), 0) FROM PHIEUKHAMSANGLOC 
        WHERE MaPhong = @MaPhong AND CAST(NgayKham AS DATE) = @NgayHen";
            SqlCommand cmdMax = new SqlCommand(queryMaxSTT, conn, transaction);
            cmdMax.Parameters.AddWithValue("@MaPhong", maPhongDuocChon);
            cmdMax.Parameters.Add("@NgayHen", SqlDbType.Date).Value = ngayHen.Date;
            newSTT = (int)cmdMax.ExecuteScalar() + 1;

            // 4. Tìm Bác sĩ
            string maBacSi = null;
            string queryBS = @"
        SELECT TOP 1 NV.MaNV FROM NHANVIEN NV JOIN CHUCVU CV ON NV.MaChucVu = CV.MaChucVu 
        WHERE NV.MaPhong = @MaPhong AND NV.TrangThai = 1 AND CV.TenChucVu = N'Bác sĩ khám sàng lọc'";
            SqlCommand cmdBS = new SqlCommand(queryBS, conn, transaction);
            cmdBS.Parameters.AddWithValue("@MaPhong", maPhongDuocChon);
            object resBS = cmdBS.ExecuteScalar();
            if (resBS != null) maBacSi = resBS.ToString();

            // 5. INSERT vào PHIEUKHAMSANGLOC
            string insertKSL = @"INSERT INTO PHIEUKHAMSANGLOC (MaPhieu, NgayKham, MaPhong, STT, MaBacSiKham) VALUES (@MaPhieu, @Ngay, @MaPhong, @STT, @MaBS)";
            SqlCommand cmdInsert = new SqlCommand(insertKSL, conn, transaction);
            cmdInsert.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
            cmdInsert.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngayHen.Date;
            cmdInsert.Parameters.AddWithValue("@MaPhong", maPhongDuocChon);
            cmdInsert.Parameters.AddWithValue("@STT", newSTT);
            cmdInsert.Parameters.AddWithValue("@MaBS", (object)maBacSi ?? DBNull.Value);
            cmdInsert.ExecuteNonQuery();

            // 6. UPDATE PHIEUTIEM
            string updatePT = "UPDATE PHIEUTIEM SET STT = @STT, MaPhong = @MaPhong WHERE MaPhieu = @MaPhieu";
            SqlCommand cmdUpdate = new SqlCommand(updatePT, conn, transaction);
            cmdUpdate.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
            cmdUpdate.Parameters.AddWithValue("@STT", newSTT);
            cmdUpdate.Parameters.AddWithValue("@MaPhong", maPhongDuocChon);
            cmdUpdate.ExecuteNonQuery();
        }

        private void GanPhongTiem_Internal(int maPhieuTiem, int maCoSo, DateTime ngayHen, SqlConnection conn, SqlTransaction transaction)
        {
            // 1. Tìm phòng Tiêm chủng vắng nhất (Cân bằng tải)
            // (SỬA SQL: Lấy NgayHen từ CTPT để join chính xác)
            string queryFindRoom = @"
        SELECT TOP 1 P.MaPhong, COUNT(PT.MaPhieu) AS SoLuongBenhNhan
        FROM PHONG P
        LEFT JOIN PHIEUTIEM PT ON P.MaPhong = PT.MaPhong 
        LEFT JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu
             AND CAST(CTPT.NgayHen AS DATE) = @NgayHen
        WHERE P.MaCoSo = @MaCoSo
          AND P.LoaiPhong = N'Tiêm chủng' 
          AND P.TrangThai = 1
        GROUP BY P.MaPhong ORDER BY SoLuongBenhNhan ASC, P.MaPhong ASC";

            SqlCommand cmdFindRoom = new SqlCommand(queryFindRoom, conn, transaction);
            cmdFindRoom.Parameters.AddWithValue("@MaCoSo", maCoSo);
            cmdFindRoom.Parameters.Add("@NgayHen", SqlDbType.Date).Value = ngayHen.Date;

            int maPhongTiemDuocChon = 0;
            object result = cmdFindRoom.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                maPhongTiemDuocChon = Convert.ToInt32(result);
            }

            if (maPhongTiemDuocChon == 0) return; // Không tìm thấy phòng thì thôi

            // 2. LẤY STT MỚI CHO PHÒNG TIÊM NÀY
            string queryMaxSTT = @"
        SELECT ISNULL(MAX(PT.STT), 0) 
        FROM PHIEUTIEM PT
        JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu
        WHERE PT.MaCoSo = @MaCoSo 
          AND CAST(CTPT.NgayHen AS DATE) = @NgayHen
          AND PT.MaPhong = @MaPhongTiemDuocChon";

            SqlCommand cmdMaxSTT = new SqlCommand(queryMaxSTT, conn, transaction);
            cmdMaxSTT.Parameters.AddWithValue("@MaCoSo", maCoSo);
            cmdMaxSTT.Parameters.Add("@NgayHen", SqlDbType.Date).Value = ngayHen.Date;
            cmdMaxSTT.Parameters.AddWithValue("@MaPhongTiemDuocChon", maPhongTiemDuocChon);

            int newSTT_Tiem = (int)cmdMaxSTT.ExecuteScalar() + 1;

            // 3. GÁN CẢ PHÒNG TIÊM VÀ STT MỚI
            string queryUpdate = @"UPDATE PHIEUTIEM SET MaPhong = @MaPhong, STT = @NewSTT_Tiem WHERE MaPhieu = @MaPhieu";
            SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn, transaction);
            cmdUpdate.Parameters.AddWithValue("@MaPhong", maPhongTiemDuocChon);
            cmdUpdate.Parameters.AddWithValue("@NewSTT_Tiem", newSTT_Tiem);
            cmdUpdate.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
            cmdUpdate.ExecuteNonQuery();
        }


        public ChiTietThanhToanViewModel GetChiTietThanhToanByMaPDK(int maPhieuDK)
        {
            var model = new ChiTietThanhToanViewModel();
            var items = new List<KhoanThanhToanItem>();

            // TRUY VẤN SỬA ĐỔI: Dùng DISTINCT cho phần Gói
            string query = @"
    WITH ChiTietPDK AS (
        SELECT 
            PDK.MaPhieuDK, KHDK.HoTen AS TenNguoiDK, KHDK.SDT AS SDTNguoiDK,
            NTDK.QuanHe, KHT.HoTen AS TenNguoiTiem,
            PT.MaPhieu, PT.Loai, PT.MaPhieuDKGoi -- (QUAN TRỌNG: Lấy thêm MaPhieuDKGoi)
        FROM PHIEUDANGKY PDK
        JOIN KHACHHANG KHDK ON PDK.MaKHDK = KHDK.MaKH 
        JOIN NGUOI_TIEM_DK NTDK ON PDK.MaPhieuDK = NTDK.MaPhieuDK
        JOIN KHACHHANG KHT ON NTDK.MaKH = KHT.MaKH 
        JOIN PHIEUTIEM PT ON NTDK.MaNguoiDK = PT.MaNguoiDK
        WHERE PDK.MaPhieuDK = @MaPhieuDK
    )
    -- 1. KHOẢN THU VACCINE LẺ (Giữ nguyên)
    SELECT 
        P.MaPhieuDK, P.TenNguoiDK, P.SDTNguoiDK,
        P.TenNguoiTiem, P.QuanHe,
        N'Vaccine Lẻ' AS LoaiDichVu,
        H.MaHD AS MaChungTu,
        H.TongTien, H.TrangThaiThanhToan AS TrangThaiTT, 
        H.HinhThucThanhToan AS HinhThucTT, H.NgayThanhToan AS NgayTT
    FROM ChiTietPDK P
    JOIN HOADON H ON P.MaPhieu = H.MaPhieuTiem AND P.Loai = N'Lẻ'

    UNION ALL

    -- 2. KHOẢN THU GÓI VACCINE (SỬA: Dùng DISTINCT)
    SELECT DISTINCT 
        P.MaPhieuDK, P.TenNguoiDK, P.SDTNguoiDK,
        P.TenNguoiTiem, P.QuanHe,
        N'Gói Vaccine: ' + G.TenGoi AS LoaiDichVu, -- (Hiện tên gói cho rõ)
        PDG.MaPhieuDKGoi AS MaChungTu,
        PDG.ThanhTien AS TongTien, PDG.TrangThaiThanhToan AS TrangThaiTT, 
        PDG.HinhThucThanhToan AS HinhThucTT, PDG.NgayThanhToan AS NgayTT
    FROM ChiTietPDK P
    JOIN PHIEUDK_GOI PDG ON P.MaPhieuDKGoi = PDG.MaPhieuDKGoi AND P.Loai = N'Gói'
    JOIN GOI_VACCINE G ON PDG.MaGoi = G.MaGoi
    WHERE PDG.TrangThaiThanhToan IS NOT NULL
    
    ORDER BY LoaiDichVu DESC, NgayTT ASC;
    ";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        if (model.MaPhieuDK == 0)
                        {
                            model.MaPhieuDK = Convert.ToInt32(dr["MaPhieuDK"]);
                            model.TenNguoiDK = dr["TenNguoiDK"].ToString();
                            model.SDTNguoiDK = dr["SDTNguoiDK"].ToString();
                        }

                        items.Add(new KhoanThanhToanItem
                        {
                            TenNguoiTiem = dr["TenNguoiTiem"].ToString(),
                            QuanHe = dr["QuanHe"].ToString(),
                            LoaiDichVu = dr["LoaiDichVu"].ToString(),
                            MaChungTu = Convert.ToInt32(dr["MaChungTu"]),
                            TongTien = Convert.ToDecimal(dr["TongTien"]),
                            TrangThaiTT = dr["TrangThaiTT"].ToString(),
                            HinhThucTT = dr["HinhThucTT"] == DBNull.Value ? null : dr["HinhThucTT"].ToString(),
                            NgayTT = dr["NgayTT"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["NgayTT"])
                        });
                    }
                }
            }

            if (model.MaPhieuDK == 0) return null;

            // Tính tổng tiền thủ công trong C# cho chính xác
            decimal totalDebt = 0;
            bool hasUnpaid = false;
            foreach (var item in items)
            {
                if (item.TrangThaiTT == "Chưa thanh toán")
                {
                    totalDebt += item.TongTien;
                    hasUnpaid = true;
                }
            }
            model.TongTienPhaiThu = totalDebt;
            model.TrangThaiThanhToanChung = hasUnpaid ? "Chưa thanh toán" : "Đã thanh toán";
            model.Items = items;

            return model;
        }

        // File: DBContext/HoaDonDB.cs

        public HoaDonPrintViewModel GetHoaDonForPrint(int maPhieuDK)
        {
            // 1. Khởi tạo Model
            var model = new HoaDonPrintViewModel { MaPhieuDK = maPhieuDK };
            decimal tongTien = 0;
            bool daLayThongTinChung = false; // Cờ để kiểm tra đã lấy ngày/hình thức thanh toán chưa

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // =================================================================================
                // QUERY 1: LẤY THÔNG TIN KHÁCH HÀNG & CƠ SỞ TIÊM
                // (Join với các bảng liên quan để tìm ra Phiếu ĐK này thuộc Cơ sở nào)
                // =================================================================================
                string queryInfo = @"
            SELECT TOP 1 
                KH.HoTen, KH.SDT,
                CS.TenCoSo, CS.DiaChi
            FROM PHIEUDANGKY PDK
            JOIN KHACHHANG KH ON PDK.MaKHDK = KH.MaKH
            -- Join tiếp để lấy thông tin cơ sở từ phiếu tiêm
            LEFT JOIN NGUOI_TIEM_DK NTDK ON PDK.MaPhieuDK = NTDK.MaPhieuDK
            LEFT JOIN PHIEUTIEM PT ON NTDK.MaNguoiDK = PT.MaNguoiDK
            LEFT JOIN COSOTIEM CS ON PT.MaCoSo = CS.MaCoSo
            WHERE PDK.MaPhieuDK = @MaPhieuDK";

                using (SqlCommand cmdInfo = new SqlCommand(queryInfo, conn))
                {
                    cmdInfo.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                    using (SqlDataReader dr = cmdInfo.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            model.TenKhachHang = dr["HoTen"].ToString();
                            model.SDTKhachHang = dr["SDT"].ToString();

                            // Xử lý trường hợp null (phòng khi dữ liệu cũ chưa có MaCoSo)
                            model.TenCoSo = dr["TenCoSo"] != DBNull.Value ? dr["TenCoSo"].ToString() : "Hệ thống Tiêm chủng VNVC";
                            model.DiaChiCoSo = dr["DiaChi"] != DBNull.Value ? dr["DiaChi"].ToString() : "Trụ sở chính";
                        }
                        else
                        {
                            return null; // Không tìm thấy phiếu đăng ký
                        }
                    }
                }

                // =================================================================================
                // QUERY 2: LẤY CHI TIẾT VẮC XIN LẺ (Đã thanh toán)
                // =================================================================================
                string queryLe = @"
            SELECT 
                H.NgayThanhToan, H.HinhThucThanhToan,
                CTHD.DonGia, V.TenVacXin, CTPT.MaLo,
                KH_Tiem.HoTen AS TenNguoiTiem
            FROM PHIEUDANGKY PDK
            JOIN NGUOI_TIEM_DK NTDK ON PDK.MaPhieuDK = NTDK.MaPhieuDK
            JOIN PHIEUTIEM PT ON NTDK.MaNguoiDK = PT.MaNguoiDK
            JOIN HOADON H ON PT.MaPhieu = H.MaPhieuTiem
            JOIN CT_HOADON CTHD ON H.MaHD = CTHD.MaHD
            JOIN CHI_TIET_PHIEU_TIEM CTPT ON CTHD.MaChiTietPhieuTiem = CTPT.MaChiTietPhieuTiem
            JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
            JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
            JOIN KHACHHANG KH_Tiem ON NTDK.MaKH = KH_Tiem.MaKH
            WHERE PDK.MaPhieuDK = @MaPhieuDK AND H.TrangThaiThanhToan = N'Đã thanh toán'";

                using (SqlCommand cmdLe = new SqlCommand(queryLe, conn))
                {
                    cmdLe.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                    using (SqlDataReader dr = cmdLe.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Lấy thông tin chung từ dòng đầu tiên tìm thấy
                            if (!daLayThongTinChung)
                            {
                                model.NgayThanhToan = Convert.ToDateTime(dr["NgayThanhToan"]);
                                model.HinhThucThanhToan = dr["HinhThucThanhToan"].ToString();
                                daLayThongTinChung = true;
                            }

                            decimal donGia = Convert.ToDecimal(dr["DonGia"]);

                            model.ChiTietLe.Add(new ChiTietLePrintItem
                            {
                                TenVaccine = dr["TenVacXin"].ToString(),
                                MaLo = dr["MaLo"].ToString(),
                                DonGia = donGia,
                                TenNguoiTiem = dr["TenNguoiTiem"].ToString()
                            });

                            tongTien += donGia;
                        }
                    }
                }

                // =================================================================================
                // QUERY 3: LẤY CHI TIẾT GÓI VẮC XIN (Đã thanh toán)
                // (Dùng DISTINCT để tránh cộng tiền trùng lặp do join nhiều bảng)
                // =================================================================================
                string queryGoi = @"
            SELECT DISTINCT 
                PDG.MaPhieuDKGoi,      -- ID Gói đã mua
                PDG.NgayThanhToan, 
                PDG.HinhThucThanhToan, 
                PDG.ThanhTien,
                G.TenGoi, 
                KH_Tiem.HoTen AS TenNguoiTiem
            FROM PHIEUDANGKY PDK
            JOIN NGUOI_TIEM_DK NTDK ON PDK.MaPhieuDK = NTDK.MaPhieuDK
            JOIN PHIEUTIEM PT ON NTDK.MaNguoiDK = PT.MaNguoiDK
            JOIN PHIEUDK_GOI PDG ON PT.MaPhieuDKGoi = PDG.MaPhieuDKGoi
            JOIN GOI_VACCINE G ON PDG.MaGoi = G.MaGoi
            JOIN KHACHHANG KH_Tiem ON NTDK.MaKH = KH_Tiem.MaKH
            WHERE PDK.MaPhieuDK = @MaPhieuDK 
              AND PDG.TrangThaiThanhToan = N'Đã thanh toán'";

                using (SqlCommand cmdGoi = new SqlCommand(queryGoi, conn))
                {
                    cmdGoi.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                    using (SqlDataReader dr = cmdGoi.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            if (!daLayThongTinChung)
                            {
                                model.NgayThanhToan = Convert.ToDateTime(dr["NgayThanhToan"]);
                                model.HinhThucThanhToan = dr["HinhThucThanhToan"].ToString();
                                daLayThongTinChung = true;
                            }

                            decimal donGia = Convert.ToDecimal(dr["ThanhTien"]);

                            model.ChiTietGoi.Add(new ChiTietGoiPrintItem
                            {
                                TenGoiVaccine = dr["TenGoi"].ToString(),
                                DonGia = donGia,
                                TenNguoiTiem = dr["TenNguoiTiem"].ToString()
                            });

                            tongTien += donGia;
                        }
                    }
                }
            }

            // Gán tổng tiền cuối cùng
            model.TongTien = tongTien;

            // Nếu không lấy được thông tin thanh toán nào (nghĩa là chưa thanh toán hoặc lỗi)
            if (!daLayThongTinChung && tongTien == 0)
            {
                // Có thể return null hoặc trả về model rỗng tùy logic của bạn
                // Ở đây return null để Controller báo lỗi "Không tìm thấy hóa đơn"
                return null;
            }

            return model;
        }

        // === (MỚI) HÀM HELPER: LẤY DỮ LIỆU ĐẦY ĐỦ ĐỂ GỬI MAIL XÁC NHẬN THANH TOÁN ===
        public EmailXacNhanDangKyViewModel GetThongTinEmailXacNhan(int maPhieuDK)
        {
            EmailXacNhanDangKyViewModel model = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1. Lấy thông tin Người Đăng Ký
                string queryInfo = @"
            SELECT PDK.MaPhieuDK, PDK.NgayDangKy, KH.HoTen, KH.Email
            FROM PHIEUDANGKY PDK
            JOIN KHACHHANG KH ON PDK.MaKHDK = KH.MaKH
            WHERE PDK.MaPhieuDK = @MaPhieuDK";

                SqlCommand cmd = new SqlCommand(queryInfo, conn);
                cmd.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        model = new EmailXacNhanDangKyViewModel
                        {
                            MaPhieuDK = Convert.ToInt32(dr["MaPhieuDK"]),
                            NgayDangKy = Convert.ToDateTime(dr["NgayDangKy"]),
                            TenNguoiDangKy = dr["HoTen"].ToString(),
                            EmailNguoiDangKy = dr["Email"].ToString(),
                            LichHenList = new List<EmailLichHenViewModel>()
                        };
                    }
                }

                if (model == null) return null;

                // 2. Lấy chi tiết các lịch hẹn (SỬA LỖI: Lấy NgayHen từ bảng CHI TIẾT)
                string queryList = @"
            SELECT 
                PT.MaPhieu,
                KHT.HoTen AS TenNguoiTiem,
                -- (SỬA) Lấy NgayHen từ bảng chi tiết
                (SELECT TOP 1 NgayHen FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = PT.MaPhieu) AS NgayHen,
                CS.TenCoSo
            FROM NGUOI_TIEM_DK NTDK
            JOIN PHIEUTIEM PT ON NTDK.MaNguoiDK = PT.MaNguoiDK
            JOIN KHACHHANG KHT ON NTDK.MaKH = KHT.MaKH
            JOIN COSOTIEM CS ON PT.MaCoSo = CS.MaCoSo
            WHERE NTDK.MaPhieuDK = @MaPhieuDK";

                SqlCommand cmdList = new SqlCommand(queryList, conn);
                cmdList.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

                var tempList = new List<(int MaPhieu, EmailLichHenViewModel Item)>();

                using (SqlDataReader dr = cmdList.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        DateTime ngayHen = dr["NgayHen"] != DBNull.Value
                                           ? Convert.ToDateTime(dr["NgayHen"])
                                           : DateTime.MinValue;

                        var item = new EmailLichHenViewModel
                        {
                            TenKhachHang = dr["TenNguoiTiem"].ToString(),
                            NgayHen = ngayHen,
                            TenCoSo = dr["TenCoSo"].ToString(),
                            VaccineList = new List<string>()
                        };
                        tempList.Add((Convert.ToInt32(dr["MaPhieu"]), item));
                    }
                }

                // 3. Lấy tên Vắc xin/Gói cho từng lịch hẹn (Giữ nguyên)
                foreach (var t in tempList)
                {
                    // Vắc xin lẻ
                    string qLe = @"
                SELECT V.TenVacXin 
                FROM CHI_TIET_PHIEU_TIEM CTPT
                JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
                JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
                WHERE CTPT.MaPhieu = @MaPhieu";
                    SqlCommand cmdLe = new SqlCommand(qLe, conn);
                    cmdLe.Parameters.AddWithValue("@MaPhieu", t.MaPhieu);
                    using (var dr = cmdLe.ExecuteReader()) { while (dr.Read()) t.Item.VaccineList.Add(dr["TenVacXin"].ToString()); }

                    // Gói
                    string qGoi = @"
                SELECT G.TenGoi 
                FROM PHIEUTIEM PT
                JOIN PHIEUDK_GOI PDG ON PT.MaPhieuDKGoi = PDG.MaPhieuDKGoi
                JOIN GOI_VACCINE G ON PDG.MaGoi = G.MaGoi
                WHERE PT.MaPhieu = @MaPhieu";
                    SqlCommand cmdGoi = new SqlCommand(qGoi, conn);
                    cmdGoi.Parameters.AddWithValue("@MaPhieu", t.MaPhieu);
                    using (var dr = cmdGoi.ExecuteReader()) { while (dr.Read()) t.Item.VaccineList.Add("Gói: " + dr["TenGoi"].ToString()); }

                    model.LichHenList.Add(t.Item);
                }
            }

            // 4. Tính tổng tiền đã thanh toán
            model.TongTienDaThanhToan = GetTongTienDaThanhToanCuaPDK(maPhieuDK);

            return model;
        }
        // Trong file: DBContext/HoaDonDB.cs

        public bool UpdateTrangThaiHoaDon(int maPhieuDK, string trangThai, string hinhThucTT = "Chuyển khoản")
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. CẬP NHẬT TRẠNG THÁI VÀ HÌNH THỨC THANH TOÁN CHO CÁC HÓA ĐƠN LẺ
                    // (Tìm các hóa đơn thuộc về Phiếu Đăng Ký này)
                    string updateLe = @"
                UPDATE HOADON
                SET TrangThaiThanhToan = @TrangThai,
                    HinhThucThanhToan = @HinhThuc,
                    NgayThanhToan = GETDATE()
                WHERE MaPhieuTiem IN (
                    SELECT PT.MaPhieu 
                    FROM PHIEUTIEM PT
                    JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                    WHERE NTDK.MaPhieuDK = @MaPhieuDK
                ) AND TrangThaiThanhToan != @TrangThai"; // Chỉ update nếu chưa thanh toán

                    SqlCommand cmdLe = new SqlCommand(updateLe, conn, transaction);
                    cmdLe.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmdLe.Parameters.AddWithValue("@HinhThuc", hinhThucTT);
                    cmdLe.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                    cmdLe.ExecuteNonQuery();

                    // 2. CẬP NHẬT TRẠNG THÁI CHO GÓI VẮC XIN (Nếu có)
                    string updateGoi = @"
                UPDATE PHIEUDK_GOI
                SET TrangThaiThanhToan = @TrangThai,
                    HinhThucThanhToan = @HinhThuc,
                    NgayThanhToan = GETDATE()
                WHERE MaPhieuDKGoi IN (
                    SELECT PT.MaPhieuDKGoi
                    FROM PHIEUTIEM PT
                    JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                    WHERE NTDK.MaPhieuDK = @MaPhieuDK AND PT.MaPhieuDKGoi IS NOT NULL
                ) AND TrangThaiThanhToan != @TrangThai";

                    SqlCommand cmdGoi = new SqlCommand(updateGoi, conn, transaction);
                    cmdGoi.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmdGoi.Parameters.AddWithValue("@HinhThuc", hinhThucTT);
                    cmdGoi.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                    cmdGoi.ExecuteNonQuery();

                    // 3. TRỪ TỒN KHO (QUAN TRỌNG)
                    // Lấy tất cả các lô thuốc đã được gán (MaLo) trong Phiếu Đăng Ký này
                    // mà chưa được trừ kho (hoặc logic ở đây là cứ thanh toán là trừ)
                    // Lưu ý: Chỉ trừ những mũi có MaLo (đã chọn thuốc)

                    string getStockQuery = @"
                SELECT CTPT.MaLo, PT.MaCoSo
                FROM CHI_TIET_PHIEU_TIEM CTPT
                JOIN PHIEUTIEM PT ON CTPT.MaPhieu = PT.MaPhieu
                JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                WHERE NTDK.MaPhieuDK = @MaPhieuDK 
                  AND CTPT.MaLo IS NOT NULL
                  -- Điều kiện: Chỉ trừ nếu phiếu chưa hoàn thành/hủy (đang active)
                  AND PT.TrangThai = N'Đang thực hiện'";

                    SqlCommand cmdGetStock = new SqlCommand(getStockQuery, conn, transaction);
                    cmdGetStock.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

                    var listToDeduct = new List<(string MaLo, int MaCoSo)>();
                    using (var dr = cmdGetStock.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listToDeduct.Add((dr["MaLo"].ToString(), Convert.ToInt32(dr["MaCoSo"])));
                        }
                    }

                    // Thực hiện trừ kho từng lô
                    foreach (var item in listToDeduct)
                    {
                        // Kiểm tra tồn kho trước khi trừ (cho chắc chắn)
                        string checkStock = "SELECT SoLuongHienTai FROM TONKHO_COSO WHERE MaLo = @MaLo AND MaCoSo = @MaCoSo";
                        SqlCommand cmdCheck = new SqlCommand(checkStock, conn, transaction);
                        cmdCheck.Parameters.AddWithValue("@MaLo", item.MaLo);
                        cmdCheck.Parameters.AddWithValue("@MaCoSo", item.MaCoSo);

                        int currentStock = (int?)cmdCheck.ExecuteScalar() ?? 0;
                        if (currentStock > 0)
                        {
                            string deductSql = "UPDATE TONKHO_COSO SET SoLuongHienTai = SoLuongHienTai - 1 WHERE MaLo = @MaLo AND MaCoSo = @MaCoSo";
                            SqlCommand cmdDeduct = new SqlCommand(deductSql, conn, transaction);
                            cmdDeduct.Parameters.AddWithValue("@MaLo", item.MaLo);
                            cmdDeduct.Parameters.AddWithValue("@MaCoSo", item.MaCoSo);
                            cmdDeduct.ExecuteNonQuery();
                        }
                        else
                        {
                            // Tùy chọn: Nếu hết hàng thì có thể rollback báo lỗi, hoặc cứ cho qua (nợ hàng)
                            // Ở đây ta cứ cho thanh toán thành công nhưng ghi log hoặc bỏ qua.
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Lỗi cập nhật thanh toán: " + ex.Message);
                }
            }
        }

        public DashboardViewModel GetDashboardStatistics(DateTime from, DateTime to, int maCoSo, string viewType)
        {
            var model = new DashboardViewModel();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // ==========================================================================
                // 1. STATS: INJECTIONS, IMPORT, EXPORT (Unchanged logic, just ensure queries are correct)
                // ==========================================================================

                // 1.1 Total Completed Injections
                string sqlMuiTiem = @"
            SELECT COUNT(*) 
            FROM PHIEUTIEM PT 
            JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu
            WHERE PT.TrangThai = N'Hoàn thành'
              AND CAST(ISNULL(CTPT.NgayTiem, CTPT.NgayHen) AS DATE) BETWEEN @From AND @To
              AND (@MaCoSo = 0 OR PT.MaCoSo = @MaCoSo)";
                using (SqlCommand cmd = new SqlCommand(sqlMuiTiem, conn))
                {
                    cmd.Parameters.AddWithValue("@From", from);
                    cmd.Parameters.AddWithValue("@To", to);
                    cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                    model.TongMuiTiem = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                }

                // 1.2 Import Slips
                string sqlNhap = @"
            SELECT COUNT(*) FROM PHIEU_NHAP PN
            JOIN NHANVIEN NV ON PN.MaNV = NV.MaNV
            WHERE CAST(PN.NgayNhap AS DATE) BETWEEN @From AND @To
              AND (@MaCoSo = 0 OR NV.MaCoSo = @MaCoSo)
              AND PN.TrangThai = N'Đã duyệt'";
                using (SqlCommand cmd = new SqlCommand(sqlNhap, conn))
                {
                    cmd.Parameters.AddWithValue("@From", from);
                    cmd.Parameters.AddWithValue("@To", to);
                    cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                    model.SoPhieuNhap = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                }

                // 1.3 Export Slips (Using NVARCHAR 'Đã duyệt' as confirmed)
                string sqlXuat = @"
            SELECT COUNT(*) FROM PHIEU_XUAT PX
            JOIN NHANVIEN NV ON PX.MaNV = NV.MaNV
            WHERE CAST(PX.NgayXuat AS DATE) BETWEEN @From AND @To
              AND (@MaCoSo = 0 OR NV.MaCoSo = @MaCoSo)
              AND PX.TrangThai = N'Đã duyệt'"; // Fixed type
                using (SqlCommand cmd = new SqlCommand(sqlXuat, conn))
                {
                    cmd.Parameters.AddWithValue("@From", from);
                    cmd.Parameters.AddWithValue("@To", to);
                    cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                    model.SoPhieuXuat = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                }


                // ==========================================================================
                // 2. REVENUE & SALES COUNT (The Core Fix)
                // ==========================================================================

                var listChartData = new List<(DateTime Ngay, decimal Tien)>();

                // 2.1 RETAIL REVENUE (Vaccine Lẻ)
                // Logic: Sum from HOADON where 'Đã thanh toán'
                string sqlLe = @"
            SELECT H.NgayThanhToan, H.TongTien 
            FROM HOADON H
            JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
            WHERE H.TrangThaiThanhToan = N'Đã thanh toán'
              AND CAST(H.NgayThanhToan AS DATE) BETWEEN @From AND @To
              AND (@MaCoSo = 0 OR PT.MaCoSo = @MaCoSo)";

                using (SqlCommand cmd = new SqlCommand(sqlLe, conn))
                {
                    cmd.Parameters.AddWithValue("@From", from);
                    cmd.Parameters.AddWithValue("@To", to);
                    cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            if (dr["NgayThanhToan"] != DBNull.Value && dr["TongTien"] != DBNull.Value)
                            {
                                decimal tien = Convert.ToDecimal(dr["TongTien"]);
                                DateTime ngay = Convert.ToDateTime(dr["NgayThanhToan"]);

                                model.DoanhThuLe += tien;
                                model.SoLuongLe++; // Count transactions
                                listChartData.Add((ngay, tien));
                            }
                        }
                    }
                }

                // 2.2 PACKAGE REVENUE (Gói) - FIXED
                // Logic: Sum from PHIEUDK_GOI where 'Đã thanh toán'.
                // We join with PHIEUTIEM to filter by MaCoSo. 
                // DISTINCT is vital because one package has many injection appointments.
                string sqlGoi = @"
            SELECT DISTINCT 
                PDG.MaPhieuDKGoi, 
                PDG.NgayThanhToan, 
                PDG.ThanhTien
            FROM PHIEUDK_GOI PDG
            JOIN PHIEUTIEM PT ON PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi
            WHERE PDG.TrangThaiThanhToan = N'Đã thanh toán'
              AND CAST(PDG.NgayThanhToan AS DATE) BETWEEN @From AND @To
              AND (@MaCoSo = 0 OR PT.MaCoSo = @MaCoSo)";

                using (SqlCommand cmd = new SqlCommand(sqlGoi, conn))
                {
                    cmd.Parameters.AddWithValue("@From", from);
                    cmd.Parameters.AddWithValue("@To", to);
                    cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            if (dr["NgayThanhToan"] != DBNull.Value && dr["ThanhTien"] != DBNull.Value)
                            {
                                decimal tien = Convert.ToDecimal(dr["ThanhTien"]);
                                DateTime ngay = Convert.ToDateTime(dr["NgayThanhToan"]);

                                model.DoanhThuGoi += tien;
                                model.SoLuongGoi++; // Count packages sold
                                listChartData.Add((ngay, tien));
                            }
                        }
                    }
                }

                model.TongDoanhThu = model.DoanhThuLe + model.DoanhThuGoi;

                // ==========================================================================
                // 3. CHART DATA PROCESSING
                // ==========================================================================
                if (viewType == "day")
                {
                    for (DateTime date = from.Date; date <= to.Date; date = date.AddDays(1))
                    {
                        decimal dailySum = listChartData.Where(x => x.Ngay.Date == date).Sum(x => x.Tien);
                        model.ChartLabels.Add(date.ToString("dd/MM"));
                        model.ChartValues.Add(dailySum);
                    }
                }
                else if (viewType == "month")
                {
                    var groups = listChartData.GroupBy(x => new { x.Ngay.Month, x.Ngay.Year })
                                              .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month);
                    foreach (var g in groups)
                    {
                        model.ChartLabels.Add($"{g.Key.Month}/{g.Key.Year}");
                        model.ChartValues.Add(g.Sum(x => x.Tien));
                    }
                }
                // (Week logic omitted for brevity, can adhere to same pattern)

                // Fallback for empty chart
                if (model.ChartValues.Count == 0)
                {
                    model.ChartLabels.Add("Không có dữ liệu");
                    model.ChartValues.Add(0);
                }
            }

            return model;
        }
        //===============================================
        //===========HÓA ĐƠN ADMIN=======================
        //===============================================
        public List<HoaDonAdminListItem> SearchHoaDonAdmin(
    DateTime? fromDate,
    DateTime? toDate,
    int? maCoSo,
    string trangThaiTT,
    string keyword)
        {
            var list = new List<HoaDonAdminListItem>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                var sql = @"
SELECT 
    hd.MaHD,
    hd.MaKH,
    kh.HoTen       AS TenKhachHang,
    kh.SDT,
    hd.MaPhieuTiem,
    cs.TenCoSo,
    hd.NgayThanhToan,
    hd.TongTien,
    hd.TrangThaiThanhToan,
    hd.HinhThucThanhToan
FROM HOADON hd
LEFT JOIN KHACHHANG kh ON kh.MaKH = hd.MaKH
LEFT JOIN PHIEUTIEM pt ON pt.MaPhieu = hd.MaPhieuTiem
LEFT JOIN COSOTIEM cs  ON cs.MaCoSo = pt.MaCoSo
WHERE 1 = 1
";

                var cmd = new SqlCommand();
                cmd.Connection = conn;

                // --- LỌC THEO CƠ SỞ ---
                if (maCoSo.HasValue)
                {
                    sql += " AND cs.MaCoSo = @MaCoSo";
                    cmd.Parameters.AddWithValue("@MaCoSo", maCoSo.Value);
                }

                // --- LỌC THEO TRẠNG THÁI THANH TOÁN (bỏ qua nếu null hoặc rỗng) ---
                if (!string.IsNullOrEmpty(trangThaiTT))
                {
                    sql += " AND hd.TrangThaiThanhToan = @TrangThaiTT";
                    cmd.Parameters.AddWithValue("@TrangThaiTT", trangThaiTT);
                }

                // --- LỌC THEO NGÀY (DÙNG NGÀY THANH TOÁN; CHỈ ÁP DỤNG CHO HÓA ĐƠN ĐÃ CÓ NGÀY) ---
                if (fromDate.HasValue)
                {
                    sql += " AND hd.NgayThanhToan IS NOT NULL AND hd.NgayThanhToan >= @FromDate";
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Value.Date);
                }
                if (toDate.HasValue)
                {
                    sql += " AND hd.NgayThanhToan IS NOT NULL AND hd.NgayThanhToan <= @ToDate";
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Value.Date);
                }

                // --- LỌC THEO KEYWORD (Mã HĐ / Mã KH / Tên KH / SĐT) ---
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += @"
 AND (
        CAST(hd.MaHD AS NVARCHAR(20)) LIKE @Kw
     OR hd.MaKH LIKE @Kw
     OR kh.HoTen LIKE @Kw
     OR kh.SDT LIKE @Kw
    )";
                    cmd.Parameters.AddWithValue("@Kw", "%" + keyword.Trim() + "%");
                }

                // Sắp xếp mới nhất lên trước
                sql += @"
ORDER BY 
    ISNULL(hd.NgayThanhToan, '1900-01-01') DESC,
    hd.MaHD DESC";

                cmd.CommandText = sql;

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var item = new HoaDonAdminListItem
                        {
                            MaHD = Convert.ToInt32(dr["MaHD"]),
                            MaKH = dr["MaKH"] == DBNull.Value ? null : dr["MaKH"].ToString(),
                            TenKhachHang = dr["TenKhachHang"] == DBNull.Value ? null : dr["TenKhachHang"].ToString(),
                            SDT = dr["SDT"] == DBNull.Value ? null : dr["SDT"].ToString(),
                            MaPhieuTiem = dr["MaPhieuTiem"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["MaPhieuTiem"]),
                            TenCoSo = dr["TenCoSo"] == DBNull.Value ? null : dr["TenCoSo"].ToString(),
                            NgayThanhToan = dr["NgayThanhToan"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["NgayThanhToan"]),
                            TongTien = dr["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TongTien"]),
                            TrangThaiThanhToan = dr["TrangThaiThanhToan"] == DBNull.Value ? null : dr["TrangThaiThanhToan"].ToString(),
                            HinhThucThanhToan = dr["HinhThucThanhToan"] == DBNull.Value ? null : dr["HinhThucThanhToan"].ToString()
                        };

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        // ================== ADMIN: CHI TIẾT HÓA ĐƠN ==================
        public HoaDonAdminDetailViewModel GetHoaDonAdminDetail(int maHD)
        {
            HoaDonAdminDetailViewModel result = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        HD.MaHD,
                        HD.MaKH,
                        KH.HoTen AS TenKhachHang,
                        KH.SDT AS SDTKhachHang,

                        HD.MaPhieuTiem,
                        PT.MaCoSo,
                        CS.TenCoSo,

                        HD.NgayThanhToan,
                        HD.TrangThaiThanhToan,
                        HD.HinhThucThanhToan,
                        HD.TongTien,

                        CTHD.MaCTHD,
                        CTHD.MaChiTietPhieuTiem,
                        CTHD.DonGia,
                        CTHD.ThanhTien,

                        KHTiem.HoTen AS TenNguoiTiem,
                        V.TenVacXin,
                        LO.MaLo,
                        CTPT.MuiThuMay,

                        -- Hai cột này lấy trực tiếp từ chi tiết phiếu tiêm
                        CTPT.NgayHen,
                        CTPT.NgayTiem
                    FROM HOADON HD
                    LEFT JOIN KHACHHANG KH           ON KH.MaKH = HD.MaKH               -- Người thanh toán
                    LEFT JOIN PHIEUTIEM PT           ON PT.MaPhieu = HD.MaPhieuTiem
                    LEFT JOIN COSOTIEM CS            ON CS.MaCoSo = PT.MaCoSo

                    LEFT JOIN CT_HOADON CTHD         ON CTHD.MaHD = HD.MaHD
                    LEFT JOIN CHI_TIET_PHIEU_TIEM CTPT 
                                                     ON CTPT.MaChiTietPhieuTiem = CTHD.MaChiTietPhieuTiem
                    LEFT JOIN LO_VACCINE LO          ON LO.MaLo = CTPT.MaLo
                    LEFT JOIN VACCINE V              ON V.MaVaccine = LO.MaVaccine

                    LEFT JOIN NGUOI_TIEM_DK NTDK     ON NTDK.MaNguoiDK = PT.MaNguoiDK
                    LEFT JOIN KHACHHANG KHTiem       ON KHTiem.MaKH = NTDK.MaKH

                    WHERE HD.MaHD = @MaHD
                    ORDER BY CTPT.MuiThuMay
                    ";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        if (result == null)
                        {
                            result = new HoaDonAdminDetailViewModel
                            {
                                MaHD = maHD,
                                MaKH = dr["MaKH"].ToString(),
                                TenKhachHang = dr["TenKhachHang"].ToString(),
                                SDTKhachHang = dr["SDTKhachHang"].ToString(),

                                MaPhieuTiem = dr["MaPhieuTiem"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["MaPhieuTiem"]),
                                MaCoSo = dr["MaCoSo"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["MaCoSo"]),
                                TenCoSo = dr["TenCoSo"] == DBNull.Value ? null : dr["TenCoSo"].ToString(),

                                NgayThanhToan = dr["NgayThanhToan"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["NgayThanhToan"]),
                                TrangThaiThanhToan = dr["TrangThaiThanhToan"].ToString(),
                                HinhThucThanhToan = dr["HinhThucThanhToan"].ToString(),
                                TongTien = dr["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TongTien"]),
                                ChiTiet = new List<HoaDonAdminDetailItem>()
                            };
                        }

                        if (dr["MaCTHD"] != DBNull.Value)
                        {
                            var ct = new HoaDonAdminDetailItem
                            {
                                MaCTHD = dr["MaCTHD"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MaCTHD"]),
                                MaChiTietPhieuTiem = dr["MaChiTietPhieuTiem"] == DBNull.Value
                                    ? 0
                                    : Convert.ToInt32(dr["MaChiTietPhieuTiem"]),
                                DonGia = dr["DonGia"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["DonGia"]),
                                ThanhTien = dr["ThanhTien"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["ThanhTien"]),

                                TenNguoiTiem = dr["TenNguoiTiem"] == DBNull.Value ? null : dr["TenNguoiTiem"].ToString(),
                                TenVaccine = dr["TenVacXin"] == DBNull.Value ? null : dr["TenVacXin"].ToString(),
                                MaLo = dr["MaLo"] == DBNull.Value ? null : dr["MaLo"].ToString(),
                                MuiThuMay = dr["MuiThuMay"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["MuiThuMay"]),

                                NgayHen = dr["NgayHen"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["NgayHen"]),
                                NgayTiem = dr["NgayTiem"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["NgayTiem"])
                            };

                            result.ChiTiet.Add(ct);
                        }
                    }
                }
            }

            return result;
        }
    }
}