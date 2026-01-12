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
    public class TiemChungDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;


        #region Tiêm Chủng
        // ===================================================================================
        // VÙNG 3: TIÊM CHỦNG
        // Bao gồm: Gán phòng tiêm, lấy danh sách chờ tiêm, thực hiện tiêm,
        // xem chi tiết, in chứng nhận.
        // ===================================================================================

        // === HÀM PUBLIC ===
        // Trong file: TiemChungDB.cs

        public List<DanhSachChoTiem_PhieuViewModel> GetDanhSachChoTiem_TheoPhieu(int maCoSo, DateTime ngayHen, int maPhong)
        {
            var list = new List<DanhSachChoTiem_PhieuViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
            SELECT 
                PT.MaPhieu AS MaPhieuTiem,
                PT.STT,
                KH.HoTen AS HoTenBenhNhan,
                KH.MaKH,
                PT.TrangThai AS TrangThaiPhieuTiem,
                
                -- 1. Tổng số mũi
                COUNT(CTPT.MaChiTietPhieuTiem) AS TongSoMui,

                -- 2. Chưa tiêm: NgayTiem NULL
                SUM(CASE WHEN CTPT.NgayTiem IS NULL THEN 1 ELSE 0 END) AS SoMuiChuaTiem,

                -- 3. Chờ theo dõi: Đã tiêm (NgayTiem NOT NULL) nhưng Chưa có Tình trạng
                SUM(CASE 
                    WHEN CTPT.NgayTiem IS NOT NULL 
                         AND (CTPT.TinhTrangSauTiem IS NULL OR CTPT.TinhTrangSauTiem = '') 
                    THEN 1 ELSE 0 
                END) AS SoMuiChoTheoDoi,

                -- 4. Hoàn thành: Đã tiêm và Đã có Tình trạng
                SUM(CASE 
                    WHEN CTPT.NgayTiem IS NOT NULL 
                         AND CTPT.TinhTrangSauTiem IS NOT NULL 
                         AND CTPT.TinhTrangSauTiem <> '' 
                    THEN 1 ELSE 0 
                END) AS SoMuiHoanThanh

            FROM PHIEUTIEM PT
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
            JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu
            JOIN PHIEUKHAMSANGLOC KSL ON PT.MaPhieu = KSL.MaPhieu
            WHERE
                PT.MaCoSo = @MaCoSo
                AND PT.MaPhong = @MaPhong
                
                -- Lọc theo ngày hẹn trong chi tiết (như đã sửa các bước trước)
                AND CAST(CTPT.NgayHen AS DATE) = @NgayHen
                
                AND PT.TrangThai IN (N'Đang thực hiện', N'Hoàn thành')
                AND KSL.KetLuan = N'Đủ điều kiện'
            GROUP BY
                PT.MaPhieu, PT.STT, KH.HoTen, KH.MaKH, PT.TrangThai
            ORDER BY
                PT.STT ASC, KH.HoTen ASC;
        ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                cmd.Parameters.AddWithValue("@NgayHen", ngayHen.Date);
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new DanhSachChoTiem_PhieuViewModel
                        {
                            MaPhieuTiem = Convert.ToInt32(dr["MaPhieuTiem"]),
                            STT = dr["STT"] != DBNull.Value ? Convert.ToInt32(dr["STT"]) : (int?)null,
                            HoTenBenhNhan = dr["HoTenBenhNhan"].ToString(),
                            MaKH = dr["MaKH"].ToString().Trim(),
                            TrangThaiPhieuTiem = dr["TrangThaiPhieuTiem"].ToString(),

                            // Các biến đếm mới
                            TongSoMui = Convert.ToInt32(dr["TongSoMui"]),
                            SoMuiChuaTiem = Convert.ToInt32(dr["SoMuiChuaTiem"]),
                            SoMuiChoTheoDoi = Convert.ToInt32(dr["SoMuiChoTheoDoi"]),
                            SoMuiHoanThanh = Convert.ToInt32(dr["SoMuiHoanThanh"])
                        });
                    }
                }
            }
            return list;
        }

        public ThucHienTiemViewModel GetChiTietTiem(int maChiTietPhieuTiem, string maBacSiTiem)
        {
            var model = new ThucHienTiemViewModel
            {
                MaChiTietPhieuTiem = maChiTietPhieuTiem,
                MaBacSiTiem = maBacSiTiem
            };

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1. Lấy thông tin Mũi tiêm, Bệnh nhân, Khám sàng lọc
                string query = @"
            SELECT 
                CTPT.MaPhieu, V.TenVacXin, CTPT.HinhThucTiem, LV.MaLo, LV.HanSuDung, NSX.TenNSX,
                NV_Tiem.HoTen AS TenBacSiTiem,
                KH.MaKH, KH.HoTen, KH.NgaySinh, KH.GioiTinh, KH.DiaChi, KH.SDT,
                KSL.KetLuan, KSL.GhiChu AS GhiChuKSL, NV_Kham.HoTen AS TenBacSiKham,
                KSL.ChieuCao, KSL.CanNang, KSL.Mach, KSL.HuyetAp, KSL.NhipTho
            FROM CHI_TIET_PHIEU_TIEM CTPT
            JOIN PHIEUTIEM PT ON CTPT.MaPhieu = PT.MaPhieu
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
            JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
            JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
            JOIN NHASANXUAT NSX ON V.MaNSX = NSX.MaNSX
            JOIN PHIEUKHAMSANGLOC KSL ON PT.MaPhieu = KSL.MaPhieu
            JOIN NHANVIEN NV_Kham ON KSL.MaBacSiKham = NV_Kham.MaNV
            LEFT JOIN NHANVIEN NV_Tiem ON CTPT.BacSiTiem = NV_Tiem.MaNV
            WHERE CTPT.MaChiTietPhieuTiem = @MaCTPT
        ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCTPT", maChiTietPhieuTiem);

                string maKH = "";
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        model.MaPhieuTiem = Convert.ToInt32(dr["MaPhieu"]);
                        maKH = dr["MaKH"].ToString().Trim();

                        model.MuiTiemInfo = new ThongTinMuiTiemInfo
                        {
                            TenVaccine = dr["TenVacXin"].ToString(),
                            LoaiTiem = dr["HinhThucTiem"].ToString(),
                            MaLo = dr["MaLo"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            TenNhaSanXuat = dr["TenNSX"].ToString(),
                            TenBacSiTiem = dr["TenBacSiTiem"]?.ToString()
                        };
                        model.BenhNhanInfo = new KhachHang
                        {
                            MaKH = maKH,
                            HoTen = dr["HoTen"].ToString(),
                            NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"].ToString(),
                            DiaChi = dr["DiaChi"]?.ToString(),
                            SDT = dr["SDT"]?.ToString()
                        };
                        model.KhamSangLocInfo = new KhamSangLocInfo
                        {
                            KetLuan = dr["KetLuan"].ToString(),
                            GhiChu = dr["GhiChuKSL"]?.ToString(),
                            TenBacSiKham = dr["TenBacSiKham"].ToString(),
                            ChieuCao = dr["ChieuCao"] != DBNull.Value ? Convert.ToDecimal(dr["ChieuCao"]) : (decimal?)null,
                            CanNang = dr["CanNang"] != DBNull.Value ? Convert.ToDecimal(dr["CanNang"]) : (decimal?)null,
                            Mach = dr["Mach"] != DBNull.Value ? Convert.ToInt32(dr["Mach"]) : (int?)null,
                            HuyetAp = dr["HuyetAp"]?.ToString(),
                            NhipTho = dr["NhipTho"] != DBNull.Value ? Convert.ToInt32(dr["NhipTho"]) : (int?)null
                        };
                    }
                    else
                    {
                        throw new Exception("Không tìm thấy chi tiết mũi tiêm.");
                    }
                }

                // 2. Lấy Tiền sử y tế của bệnh nhân
                model.TienSuBenhNhan = new List<string>();
                string queryTS = @"
            SELECT TSYT.TenTSYT 
            FROM TIENSU_YTE_BENHNHAN TSB
            JOIN DANHMUC_TIENSU_YTE TSYT ON TSB.MaTSYT = TSYT.MaTSYT
            WHERE TSB.MaKH = @MaKH";

                SqlCommand cmdTS = new SqlCommand(queryTS, conn);
                cmdTS.Parameters.AddWithValue("@MaKH", maKH);

                using (SqlDataReader drTS = cmdTS.ExecuteReader())
                {
                    while (drTS.Read())
                    {
                        model.TienSuBenhNhan.Add(drTS["TenTSYT"].ToString());
                    }
                }
            }
            return model;
        }

        public bool GanPhongTiem(int maPhieuTiem)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // 1. Lấy thông tin phiếu trước (MaCoSo và NgayHen từ bảng chi tiết)
                    int maCoSo = 0;
                    DateTime ngayHen = DateTime.MinValue;

                    string queryGet = @"
                SELECT 
                    PT.MaCoSo, 
                    (SELECT TOP 1 NgayHen FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = PT.MaPhieu) AS NgayHen
                FROM PHIEUTIEM PT WHERE MaPhieu = @MaPhieu";

                    SqlCommand cmdGet = new SqlCommand(queryGet, conn, transaction);
                    cmdGet.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);

                    using (SqlDataReader dr = cmdGet.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            maCoSo = Convert.ToInt32(dr["MaCoSo"]);
                            if (dr["NgayHen"] != DBNull.Value)
                                ngayHen = Convert.ToDateTime(dr["NgayHen"]);
                        }
                    }

                    if (maCoSo == 0 || ngayHen == DateTime.MinValue) return false; // Lỗi dữ liệu

                    // 2. Gọi Helper để xử lý logic chính
                    GanPhongTiem_Internal(maPhieuTiem, maCoSo, ngayHen, conn, transaction);

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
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

        public ChiTietPhieuViewModel GetChiTietPhieu(int maPhieuTiem, string tenBacSiTiem_Login)
        {
            var model = new ChiTietPhieuViewModel
            {
                MaPhieuTiem = maPhieuTiem,
                TenBacSiTiem_Login = tenBacSiTiem_Login,
                DanhSachMuiTiem = new List<MuiTiemTrongPhieu>(),
                TienSuBenhNhan = new List<string>()
            };

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1. Lấy thông tin Bệnh nhân, Khám sàng lọc
                string query = @"
            SELECT 
                PT.STT,
                PT.TrangThai,
                KH.MaKH, KH.HoTen, KH.NgaySinh, KH.GioiTinh, KH.DiaChi, KH.SDT,
                KSL.KetLuan, KSL.GhiChu AS GhiChuKSL, NV_Kham.HoTen AS TenBacSiKham
            FROM PHIEUTIEM PT
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
            JOIN PHIEUKHAMSANGLOC KSL ON PT.MaPhieu = KSL.MaPhieu
            JOIN NHANVIEN NV_Kham ON KSL.MaBacSiKham = NV_Kham.MaNV
            WHERE PT.MaPhieu = @MaPhieuTiem
            ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);

                string maKH = "";
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        maKH = dr["MaKH"].ToString().Trim();
                        model.STT = dr["STT"] != DBNull.Value ? Convert.ToInt32(dr["STT"]) : (int?)null;
                        model.TrangThaiPhieuTiem = dr["TrangThai"].ToString();

                        model.BenhNhanInfo = new KhachHang
                        {
                            MaKH = maKH,
                            HoTen = dr["HoTen"].ToString(),
                            NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"].ToString(),
                            DiaChi = dr["DiaChi"]?.ToString(),
                            SDT = dr["SDT"]?.ToString()
                        };
                        model.KhamSangLocInfo = new KhamSangLocInfo
                        {
                            KetLuan = dr["KetLuan"].ToString(),
                            GhiChu = dr["GhiChuKSL"]?.ToString(),
                            TenBacSiKham = dr["TenBacSiKham"].ToString(),
                        };
                    }
                    else
                    {
                        throw new Exception("Không tìm thấy phiếu tiêm.");
                    }
                }

                // 2. Lấy Tiền sử y tế của bệnh nhân
                model.TienSuBenhNhan = new List<string>();
                string queryTS = @"
            SELECT TSYT.TenTSYT 
            FROM TIENSU_YTE_BENHNHAN TSB
            JOIN DANHMUC_TIENSU_YTE TSYT ON TSB.MaTSYT = TSYT.MaTSYT
            WHERE TSB.MaKH = @MaKH";

                SqlCommand cmdTS = new SqlCommand(queryTS, conn);
                cmdTS.Parameters.AddWithValue("@MaKH", maKH);
                using (SqlDataReader drTS = cmdTS.ExecuteReader())
                {
                    while (drTS.Read())
                    {
                        model.TienSuBenhNhan.Add(drTS["TenTSYT"].ToString());
                    }
                }

                // 3. Lấy DANH SÁCH CÁC MŨI TIÊM trong phiếu này
                model.DanhSachMuiTiem = new List<MuiTiemTrongPhieu>();
                string queryMuiTiem = @"
                    SELECT 
                        CTPT.MaChiTietPhieuTiem,
                        V.TenVacXin,
                        CTPT.HinhThucTiem AS LoaiTiem,
                        LV.MaLo,
                        LV.HanSuDung,
                        CTPT.TinhTrangSauTiem,
                        NV_Tiem.HoTen AS TenBacSiTiem,
                        CTPT.GhiChu 
                    FROM CHI_TIET_PHIEU_TIEM CTPT
                    JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
                    JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
                    LEFT JOIN NHANVIEN NV_Tiem ON CTPT.BacSiTiem = NV_Tiem.MaNV
                    WHERE CTPT.MaPhieu = @MaPhieuTiem
                    ORDER BY CTPT.MaChiTietPhieuTiem
                ";

                SqlCommand cmdMui = new SqlCommand(queryMuiTiem, conn);
                cmdMui.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);
                using (SqlDataReader drMui = cmdMui.ExecuteReader())
                {
                    while (drMui.Read())
                    {
                        string tinhTrang = drMui["TinhTrangSauTiem"]?.ToString();
                        model.DanhSachMuiTiem.Add(new MuiTiemTrongPhieu
                        {
                            MaChiTietPhieuTiem = Convert.ToInt32(drMui["MaChiTietPhieuTiem"]),
                            TenVaccine = drMui["TenVacXin"].ToString(),
                            LoaiTiem = drMui["LoaiTiem"].ToString(),
                            MaLo = drMui["MaLo"].ToString(),
                            HanSuDung = Convert.ToDateTime(drMui["HanSuDung"]),
                            DaTiem = !string.IsNullOrEmpty(tinhTrang),
                            TinhTrangSauTiem = tinhTrang,
                            TenBacSiTiem = drMui["TenBacSiTiem"]?.ToString(),
                            GhiChu = drMui["GhiChu"]?.ToString()
                        });
                    }
                }
            }
            if (model.DanhSachMuiTiem.Any() && model.DanhSachMuiTiem.All(m => m.DaTiem))
            {
                model.TrangThaiPhieuTiem = "Hoàn thành";
            }
            return model;
        }

        public bool HoanThanhMotMui(int maChiTietPhieuTiem, string maBacSiTiem, string tinhTrangSauTiem, string ghiChu, int maPhieuTiem)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // BƯỚC 1: Cập nhật mũi tiêm chi tiết
                    string queryUpdateMui = @"
                UPDATE CHI_TIET_PHIEU_TIEM
                SET TinhTrangSauTiem = @TinhTrang,
                    GhiChu = @GhiChu,
                    BacSiTiem = @MaBacSiTiem,
                    NgayTiem = GETDATE()
                WHERE MaChiTietPhieuTiem = @MaCTPT";

                    SqlCommand cmdUpdateMui = new SqlCommand(queryUpdateMui, conn, transaction);
                    cmdUpdateMui.Parameters.AddWithValue("@MaCTPT", maChiTietPhieuTiem);
                    cmdUpdateMui.Parameters.AddWithValue("@MaBacSiTiem", maBacSiTiem);
                    cmdUpdateMui.Parameters.AddWithValue("@TinhTrang", (object)tinhTrangSauTiem ?? DBNull.Value);
                    cmdUpdateMui.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? DBNull.Value);

                    int rowsAffected = cmdUpdateMui.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // BƯỚC 2: Kiểm tra xem còn mũi nào chưa tiêm trong phiếu này không
                    string queryCheckConLai = @"
                SELECT COUNT(*) 
                FROM CHI_TIET_PHIEU_TIEM 
                WHERE MaPhieu = @MaPhieuTiem 
                  AND TinhTrangSauTiem IS NULL";

                    SqlCommand cmdCheckConLai = new SqlCommand(queryCheckConLai, conn, transaction);
                    cmdCheckConLai.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);
                    int soMuiConLai = (int)cmdCheckConLai.ExecuteScalar();

                    // BƯỚC 3: Nếu không còn mũi nào, cập nhật phiếu tiêm cha
                    if (soMuiConLai == 0)
                    {
                        string queryUpdatePhieu = @"
                    UPDATE PHIEUTIEM 
                    SET TrangThai = N'Hoàn thành' 
                    WHERE MaPhieu = @MaPhieuTiem";

                        SqlCommand cmdUpdatePhieu = new SqlCommand(queryUpdatePhieu, conn, transaction);
                        cmdUpdatePhieu.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);
                        cmdUpdatePhieu.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw; // Ném lỗi về Controller
                }
            }
        }

        public EmailTiemChungViewModel GetThongTinGuiEmail(int maChiTietPhieuTiem)
        {
            EmailTiemChungViewModel emailData = null;

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // (SỬA) Lấy NgayTiem từ bảng CHI_TIET_PHIEU_TIEM (CTPT)
                string query = @"
    SELECT 
        KH.HoTen AS TenKhachHang,
        KH.Email AS EmailKhachHang,
        V.TenVacXin,
        LV.MaLo,
        LV.HanSuDung,
        
        -- (SỬA) Lấy ngày tiêm thực tế từ chi tiết
        -- Nếu NgayTiem NULL (chưa tiêm xong), lấy tạm NgayHen hoặc Ngày hiện tại
        ISNULL(CTPT.NgayTiem, CTPT.NgayHen) AS NgayTiem,

        ISNULL(NV.HoTen, N'Chưa cập nhật') AS TenBacSiTiem,
        CS.TenCoSo AS TenCoSoTiem 
    FROM CHI_TIET_PHIEU_TIEM CTPT
    JOIN PHIEUTIEM PT ON CTPT.MaPhieu = PT.MaPhieu
    JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
    JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
    JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
    JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
    JOIN COSOTIEM CS ON PT.MaCoSo = CS.MaCoSo 
    LEFT JOIN NHANVIEN NV ON CTPT.BacSiTiem = NV.MaNV
    WHERE CTPT.MaChiTietPhieuTiem = @MaCTPT;
    ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCTPT", maChiTietPhieuTiem);

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        emailData = new EmailTiemChungViewModel
                        {
                            TenKhachHang = dr["TenKhachHang"].ToString(),
                            EmailKhachHang = dr["EmailKhachHang"].ToString(),
                            TenVaccine = dr["TenVacXin"].ToString(),
                            MaLo = dr["MaLo"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            NgayTiem = Convert.ToDateTime(dr["NgayTiem"]),
                            TenBacSiTiem = dr["TenBacSiTiem"].ToString(),
                            TenCoSoTiem = dr["TenCoSoTiem"].ToString()
                        };
                    }
                }
            }
            return emailData;
        }
        public ChungNhanPrintViewModel GetChungNhanForPrint(int maPhieuTiem)
        {
            ChungNhanPrintViewModel model = new ChungNhanPrintViewModel();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1. Lấy thông tin khách hàng (Giữ nguyên, không dính NgayHen)
                string queryKH = @"
            SELECT KH.HoTen, KH.NgaySinh, KH.CCCD, KH.DiaChi, KH.SDT
            FROM PHIEUTIEM PT
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
            WHERE PT.MaPhieu = @MaPhieuTiem";

                SqlCommand cmdKH = new SqlCommand(queryKH, conn);
                cmdKH.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);

                using (SqlDataReader dr = cmdKH.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        model.HoTen = dr["HoTen"].ToString();
                        if (dr["NgaySinh"] != DBNull.Value)
                        {
                            DateTime ngaySinhDT = (DateTime)dr["NgaySinh"];
                            model.NgaySinh = ngaySinhDT.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            model.NgaySinh = "";
                        }
                        model.CCCD = dr["CCCD"]?.ToString();
                        model.DiaChi = dr["DiaChi"]?.ToString();
                        model.SDT = dr["SDT"]?.ToString();
                    }
                }

                // 2. Lấy các mũi ĐÃ TIÊM (SỬA SQL)
                // Thay PT.NgayHen bằng CTPT.NgayTiem (hoặc CTPT.NgayHen)
                string queryMui = @"
            SELECT 
                V.TenVacXin, 
                
                -- (SỬA) Lấy ngày tiêm từ bảng chi tiết
                ISNULL(CTPT.NgayTiem, CTPT.NgayHen) AS NgayTiem, 
                
                CS.TenCoSo AS TenCoSoTiem, 
                ISNULL(NV.HoTen, N'N/A') AS TenBacSiTiem
            FROM CHI_TIET_PHIEU_TIEM CTPT
            JOIN PHIEUTIEM PT ON CTPT.MaPhieu = PT.MaPhieu
            JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
            JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
            JOIN COSOTIEM CS ON PT.MaCoSo = CS.MaCoSo
            LEFT JOIN NHANVIEN NV ON CTPT.BacSiTiem = NV.MaNV
            WHERE 
                CTPT.MaPhieu = @MaPhieuTiem
                AND CTPT.TinhTrangSauTiem IS NOT NULL";

                SqlCommand cmdMui = new SqlCommand(queryMui, conn);
                cmdMui.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);

                using (SqlDataReader dr = cmdMui.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        model.MuiTiemList.Add(new MuiTiemChungNhan
                        {
                            TenVaccine = dr["TenVacXin"].ToString(),
                            NgayTiem = Convert.ToDateTime(dr["NgayTiem"]),
                            TenCoSoTiem = dr["TenCoSoTiem"].ToString(),
                            TenBacSiTiem = dr["TenBacSiTiem"].ToString()
                        });
                    }
                }
            }
            return model;
        }

        public List<DaHoanThanhViewModel> GetDanhSachDaTiemTrongNgay(int maCoSo, DateTime ngay)
        {
            var list = new List<DaHoanThanhViewModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // SỬA SQL: Lấy ngày từ bảng chi tiết (CTPT) thay vì PT.NgayHen
                string query = @"
            SELECT DISTINCT -- Dùng DISTINCT vì 1 phiếu có nhiều chi tiết
                PT.MaPhieu AS MaPhieuTiem,
                NTDK.MaPhieuDK,
                KSL.STT,
                KH.HoTen AS HoTenBenhNhan,
                KH.SDT,
                ISNULL(P_KHAM.TenPhong, N'Chưa có') AS TenPhongKham,
                ISNULL(P_TIEM.TenPhong, N'Chưa có') AS TenPhongTiem
            FROM PHIEUTIEM PT
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
            
            -- JOIN CHI TIẾT ĐỂ LỌC NGÀY
            JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu

            LEFT JOIN PHIEUKHAMSANGLOC KSL ON PT.MaPhieu = KSL.MaPhieu 
            LEFT JOIN PHONG P_KHAM ON KSL.MaPhong = P_KHAM.MaPhong 
            LEFT JOIN PHONG P_TIEM ON PT.MaPhong = P_TIEM.MaPhong 
            WHERE 
                PT.MaCoSo = @MaCoSo
                
                -- (SỬA) Lọc theo ngày tiêm thực tế (nếu đã tiêm) hoặc ngày hẹn
                -- Ở đây ta lọc những người đã HOÀN THÀNH trong ngày hôm nay
                -- Nên dùng CTPT.NgayTiem (nếu có) hoặc CTPT.NgayHen
                AND (
                    (CTPT.NgayTiem IS NOT NULL AND CAST(CTPT.NgayTiem AS DATE) = @Ngay)
                    OR 
                    (CTPT.NgayTiem IS NULL AND CAST(CTPT.NgayHen AS DATE) = @Ngay)
                )

                AND PT.TrangThai = N'Hoàn thành'
            ORDER BY 
                KSL.STT ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngay.Date;
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new DaHoanThanhViewModel
                        {
                            MaPhieuTiem = Convert.ToInt32(dr["MaPhieuTiem"]),
                            MaPhieuDK = Convert.ToInt32(dr["MaPhieuDK"]),
                            STT = dr["STT"] != DBNull.Value ? (int?)dr["STT"] : null,
                            HoTenBenhNhan = dr["HoTenBenhNhan"].ToString(),
                            SDT = dr["SDT"].ToString(),
                            TenPhongKham = dr["TenPhongKham"].ToString(),
                            TenPhongTiem = dr["TenPhongTiem"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public ChiTietPhieuViewModel GetChiTietPhieu_HoanThanh(int maPhieuTiem, string tenBacSi)
        {
            var model = new ChiTietPhieuViewModel
            {
                MaPhieuTiem = maPhieuTiem,
                TenBacSiTiem_Login = tenBacSi,
                BenhNhanInfo = new KhachHang(),
                KhamSangLocInfo = new KhamSangLocInfo(),
                TienSuBenhNhan = new List<string>(),
                DanhSachMuiTiem = new List<MuiTiemTrongPhieu>()
            };

            string maKH = "";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // === TRUY VẤN 1: Lấy thông tin Phiếu Tiêm, Bệnh nhân, và Khám Sàng Lọc ===
                string queryPT = @"
            SELECT 
                PT.STT, PT.TrangThai, 
                KH.MaKH, KH.HoTen, KH.NgaySinh, KH.GioiTinh, KH.SDT, KH.CCCD, KH.DiaChi,
                KSL.KetLuan, KSL.GhiChu AS GhiChuKSL, 
                KSL.ChieuCao, KSL.CanNang, KSL.Mach, KSL.HuyetAp, KSL.NhipTho,
                BS_KHAM.HoTen AS TenBacSiKham, 
                P_KHAM.TenPhong AS TenPhongKham
            FROM PHIEUTIEM PT
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
            LEFT JOIN PHIEUKHAMSANGLOC KSL ON PT.MaPhieu = KSL.MaPhieu
            LEFT JOIN NHANVIEN BS_KHAM ON KSL.MaBacSiKham = BS_KHAM.MaNV
            LEFT JOIN PHONG P_KHAM ON KSL.MaPhong = P_KHAM.MaPhong
            WHERE PT.MaPhieu = @MaPhieuTiem";

                SqlCommand cmdPT = new SqlCommand(queryPT, conn);
                cmdPT.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);

                using (SqlDataReader dr = cmdPT.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        maKH = dr["MaKH"].ToString();
                        model.TrangThaiPhieuTiem = dr["TrangThai"].ToString();
                        model.STT = dr["STT"] != DBNull.Value ? (int?)dr["STT"] : null;

                        model.BenhNhanInfo = new KhachHang
                        {
                            MaKH = maKH,
                            HoTen = dr["HoTen"].ToString(),
                            NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"].ToString(),
                            SDT = dr["SDT"].ToString(),
                            CCCD = dr["CCCD"].ToString(),
                            DiaChi = dr["DiaChi"].ToString()
                        };

                        model.KhamSangLocInfo = new KhamSangLocInfo
                        {
                            KetLuan = dr["KetLuan"]?.ToString(),
                            GhiChu = dr["GhiChuKSL"]?.ToString(),
                            TenBacSiKham = dr["TenBacSiKham"]?.ToString(),
                            TenPhongKham = dr["TenPhongKham"]?.ToString(),
                            ChieuCao = dr["ChieuCao"] != DBNull.Value ? (decimal?)dr["ChieuCao"] : null,
                            CanNang = dr["CanNang"] != DBNull.Value ? (decimal?)dr["CanNang"] : null,
                            Mach = dr["Mach"] != DBNull.Value ? (int?)dr["Mach"] : null,
                            HuyetAp = dr["HuyetAp"]?.ToString(),
                            NhipTho = dr["NhipTho"] != DBNull.Value ? (int?)dr["NhipTho"] : null
                        };
                    }
                    else
                    {
                        return null;
                    }
                } // Đóng Reader 1

                // === TRUY VẤN 2: Lấy Tiền sử bệnh của Bệnh nhân ===
                if (!string.IsNullOrEmpty(maKH))
                {
                    string queryTienSu = @"
                SELECT TSYT.TenTSYT 
                FROM TIENSU_YTE_BENHNHAN TSBH
                JOIN DANHMUC_TIENSU_YTE TSYT ON TSBH.MaTSYT = TSYT.MaTSYT
                WHERE TSBH.MaKH = @MaKH";

                    SqlCommand cmdTienSu = new SqlCommand(queryTienSu, conn);
                    cmdTienSu.Parameters.AddWithValue("@MaKH", maKH);

                    using (SqlDataReader dr = cmdTienSu.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            model.TienSuBenhNhan.Add(dr["TenTSYT"].ToString());
                        }
                    }
                } // Đóng Reader 2

                // === TRUY VẤN 3: Lấy Danh sách các mũi tiêm trong phiếu ===
                string queryMuiTiem = @"
            SELECT 
                CTPT.MaChiTietPhieuTiem, CTPT.MaLo, CTPT.HinhThucTiem, CTPT.MuiThuMay,
                CTPT.TinhTrangSauTiem, CTPT.GhiChu,
                V.TenVacXin, LV.HanSuDung, 
                ISNULL(NV.HoTen, N'N/A') AS TenBacSiTiem
            FROM CHI_TIET_PHIEU_TIEM CTPT
            JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
            JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
            LEFT JOIN NHANVIEN NV ON CTPT.BacSiTiem = NV.MaNV
            WHERE CTPT.MaPhieu = @MaPhieuTiem";

                SqlCommand cmdMuiTiem = new SqlCommand(queryMuiTiem, conn);
                cmdMuiTiem.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);

                using (SqlDataReader dr = cmdMuiTiem.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        model.DanhSachMuiTiem.Add(new MuiTiemTrongPhieu
                        {
                            MaChiTietPhieuTiem = Convert.ToInt32(dr["MaChiTietPhieuTiem"]),
                            TenVaccine = dr["TenVaccine"].ToString(),
                            LoaiTiem = dr["HinhThucTiem"].ToString(),
                            MaLo = dr["MaLo"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            TinhTrangSauTiem = dr["TinhTrangSauTiem"]?.ToString(),
                            GhiChu = dr["GhiChu"]?.ToString(),
                            TenBacSiTiem = dr["TenBacSiTiem"].ToString(),
                            DaTiem = (dr["TinhTrangSauTiem"] != DBNull.Value && !string.IsNullOrEmpty(dr["TinhTrangSauTiem"].ToString()))
                        });
                    }
                } // Đóng Reader 3
            }
            return model;
        }


        // === HÀM PRIVATE HELPER (Nội bộ vùng này) ===

        private string GetBacSiTiemTaiCoSo(int maCoSo, SqlConnection conn, SqlTransaction tran)
        {
            string query = @"
                SELECT TOP 1 MaNV 
                FROM NHANVIEN 
                WHERE MaCoSo = @MaCoSo 
                  AND MaChucVu = 5 
                  AND TrangThai = 1";

            SqlCommand cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                return result.ToString().Trim();
            }

            throw new Exception($"Không tìm thấy Bác sĩ tiêm chủng (Mã CV 5) nào đang hoạt động tại Cơ sở {maCoSo} để gán.");
        }

        #endregion
    }
}