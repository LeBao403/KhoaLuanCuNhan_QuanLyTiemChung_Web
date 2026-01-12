using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Configuration;

namespace QLTiemChung_Web.DBContext
{
    public class KhamSangLocDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;


        #region Khám Sàng Lọc
        // ===================================================================================
        // VÙNG 2: KHÁM SÀNG LỌC
        // Bao gồm: Check-in, lấy danh sách chờ khám, lưu kết quả khám.
        // ===================================================================================

        // === HÀM PUBLIC ===

        // Trong file: TiemChungDB.cs (hoặc KhamSangLocDB.cs)

        public List<HenKhamViewModel> GetDanhSachHenKham(DateTime ngayHen, int maCoSo, int maPhong)
        {
            var list = new List<HenKhamViewModel>();

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // SỬA CÂU TRUY VẤN: JOIN VỚI CHI_TIET_PHIEU_TIEM ĐỂ LẤY NGÀY HẸN
                string query = @"
        SELECT DISTINCT -- Dùng DISTINCT để tránh lặp nếu 1 phiếu có nhiều mũi tiêm cùng ngày
            PT.MaPhieu, 
            CTPT.NgayHen, -- (SỬA) Lấy ngày hẹn từ bảng chi tiết
            PT.TrangThai AS TrangThaiPhieuTiem,
            KSL.STT,
            KH.MaKH, KH.HoTen, KH.NgaySinh, KH.GioiTinh, KH.SDT,
            KSL.KetLuan AS KetLuanKham
        FROM PHIEUTIEM PT
        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
        JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
        
        -- (MỚI) JOIN BẢNG CHI TIẾT ĐỂ LẤY NGÀY HẸN
        JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu
        
        -- JOIN BẢNG KSL ĐỂ LẤY STT VÀ PHÒNG
        INNER JOIN PHIEUKHAMSANGLOC KSL ON PT.MaPhieu = KSL.MaPhieu
        
        WHERE 
          PT.MaCoSo = @MaCoSo
          AND KSL.MaPhong = @MaPhong 
          
          -- (SỬA) Lọc theo ngày hẹn trong bảng chi tiết
          AND CAST(CTPT.NgayHen AS DATE) = @NgayHen
          
          AND PT.TrangThai IN (N'Đang thực hiện', N'Hoàn thành')
          AND KSL.STT IS NOT NULL 
        ORDER BY 
          KSL.STT ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                cmd.Parameters.AddWithValue("@NgayHen", ngayHen.Date);
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new HenKhamViewModel
                        {
                            MaPhieu = Convert.ToInt32(dr["MaPhieu"]),
                            // (SỬA) Đọc NgayHen từ cột đã lấy từ bảng chi tiết
                            NgayHen = Convert.ToDateTime(dr["NgayHen"]),

                            TrangThaiPhieuTiem = dr["TrangThaiPhieuTiem"].ToString(),
                            STT = dr["STT"] != DBNull.Value ? Convert.ToInt32(dr["STT"]) : (int?)null,
                            MaKH = dr["MaKH"].ToString().Trim(),
                            HoTen = dr["HoTen"].ToString(),
                            NgaySinh = Convert.ToDateTime(dr["NgaySinh"]),
                            GioiTinh = dr["GioiTinh"].ToString(),
                            SDT = dr["SDT"].ToString(),
                            KetLuanKham = dr["KetLuanKham"]?.ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<DanhMucTienSuYTe> GetDanhMucTienSuYTe()
        {
            var list = new List<DanhMucTienSuYTe>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT MaTSYT, TenTSYT FROM DANHMUC_TIENSU_YTE ORDER BY MaTSYT";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new DanhMucTienSuYTe
                        {
                            MaTSYT = dr["MaTSYT"].ToString().Trim(),
                            TenTSYT = dr["TenTSYT"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<string> GetTienSuBenhNhan(string maKH)
        {
            var list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT MaTSYT FROM TIENSU_YTE_BENHNHAN WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH.Trim());
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(dr["MaTSYT"].ToString().Trim());
                    }
                }
            }
            return list;
        }

        public bool SaveKhamSangLoc(KhamSangLocSubmitModel model)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // --- BƯỚC 1: KIỂM TRA PHIẾU KHÁM ĐÃ TỒN TẠI CHƯA ---
                    string queryCheck = "SELECT COUNT(*) FROM PHIEUKHAMSANGLOC WHERE MaPhieu = @MaPhieu";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn, transaction);
                    cmdCheck.Parameters.AddWithValue("@MaPhieu", model.MaPhieu);
                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count > 0)
                    {
                        // --- BƯỚC 2A: NẾU ĐÃ CÓ -> UPDATE LẠI PHIẾU ---
                        string queryUpdateKSL = @"
                UPDATE PHIEUKHAMSANGLOC SET
                    NgayKham = @NgayKham,
                    ChieuCao = @ChieuCao,
                    CanNang = @CanNang,
                    Mach = @Mach,
                    HuyetAp = @HuyetAp,
                    NhipTho = @NhipTho,
                    KetLuan = @KetLuan,
                    GhiChu = @GhiChu,
                    MaBacSiKham = @MaBacSiKham
                WHERE MaPhieu = @MaPhieu";

                        SqlCommand cmdUpdateKSL = new SqlCommand(queryUpdateKSL, conn, transaction);
                        cmdUpdateKSL.Parameters.AddWithValue("@MaPhieu", model.MaPhieu);
                        cmdUpdateKSL.Parameters.AddWithValue("@NgayKham", model.NgayKham);
                        cmdUpdateKSL.Parameters.AddWithValue("@ChieuCao", (object)model.ChieuCao ?? DBNull.Value);
                        cmdUpdateKSL.Parameters.AddWithValue("@CanNang", (object)model.CanNang ?? DBNull.Value);
                        cmdUpdateKSL.Parameters.AddWithValue("@Mach", (object)model.Mach ?? DBNull.Value);
                        cmdUpdateKSL.Parameters.AddWithValue("@HuyetAp", (object)model.HuyetAp ?? DBNull.Value);
                        cmdUpdateKSL.Parameters.AddWithValue("@NhipTho", (object)model.NhipTho ?? DBNull.Value);
                        cmdUpdateKSL.Parameters.AddWithValue("@KetLuan", model.KetLuan);
                        cmdUpdateKSL.Parameters.AddWithValue("@GhiChu", (object)model.GhiChu ?? DBNull.Value);
                        cmdUpdateKSL.Parameters.AddWithValue("@MaBacSiKham", model.MaBacSiKham);
                        cmdUpdateKSL.ExecuteNonQuery();
                    }
                    else
                    {
                        // --- BƯỚC 2B: NẾU CHƯA CÓ -> INSERT PHIẾU MỚI ---
                        string queryInsertKSL = @"
                INSERT INTO PHIEUKHAMSANGLOC 
                    (MaPhieu, NgayKham, ChieuCao, CanNang, Mach, HuyetAp, NhipTho, KetLuan, GhiChu, MaBacSiKham)
                VALUES 
                    (@MaPhieu, @NgayKham, @ChieuCao, @CanNang, @Mach, @HuyetAp, @NhipTho, @KetLuan, @GhiChu, @MaBacSiKham)";

                        SqlCommand cmdInsertKSL = new SqlCommand(queryInsertKSL, conn, transaction);
                        cmdInsertKSL.Parameters.AddWithValue("@MaPhieu", model.MaPhieu);
                        cmdInsertKSL.Parameters.AddWithValue("@NgayKham", model.NgayKham);
                        cmdInsertKSL.Parameters.AddWithValue("@ChieuCao", (object)model.ChieuCao ?? DBNull.Value);
                        cmdInsertKSL.Parameters.AddWithValue("@CanNang", (object)model.CanNang ?? DBNull.Value);
                        cmdInsertKSL.Parameters.AddWithValue("@Mach", (object)model.Mach ?? DBNull.Value);
                        cmdInsertKSL.Parameters.AddWithValue("@HuyetAp", (object)model.HuyetAp ?? DBNull.Value);
                        cmdInsertKSL.Parameters.AddWithValue("@NhipTho", (object)model.NhipTho ?? DBNull.Value);
                        cmdInsertKSL.Parameters.AddWithValue("@KetLuan", model.KetLuan);
                        cmdInsertKSL.Parameters.AddWithValue("@GhiChu", (object)model.GhiChu ?? DBNull.Value);
                        cmdInsertKSL.Parameters.AddWithValue("@MaBacSiKham", model.MaBacSiKham);
                        cmdInsertKSL.ExecuteNonQuery();
                    }

                    // --- BƯỚC 3: CẬP NHẬT TIỀN SỬ Y TẾ ---
                    string queryDeleteTS = "DELETE FROM TIENSU_YTE_BENHNHAN WHERE MaKH = @MaKH";
                    SqlCommand cmdDeleteTS = new SqlCommand(queryDeleteTS, conn, transaction);
                    cmdDeleteTS.Parameters.AddWithValue("@MaKH", model.MaKH);
                    cmdDeleteTS.ExecuteNonQuery();

                    if (model.TienSuDaChon != null && model.TienSuDaChon.Any())
                    {
                        string queryInsertTS = "INSERT INTO TIENSU_YTE_BENHNHAN (MaTSYT, MaKH) VALUES (@MaTSYT, @MaKH)";
                        foreach (string maTSYT in model.TienSuDaChon)
                        {
                            SqlCommand cmdInsertTS = new SqlCommand(queryInsertTS, conn, transaction);
                            cmdInsertTS.Parameters.AddWithValue("@MaTSYT", maTSYT);
                            cmdInsertTS.Parameters.AddWithValue("@MaKH", model.MaKH);
                            cmdInsertTS.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Lỗi khi lưu phiếu khám (UPSERT): " + ex.Message, ex);
                }
            }
        }
        public bool KiemTraDaThanhToan(int maPhieuTiem)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = @"
            DECLARE @DaThanhToan BIT = 0;
            DECLARE @Loai NVARCHAR(20);
            DECLARE @MaPhieuDKGoi INT;

            SELECT @Loai = Loai, @MaPhieuDKGoi = MaPhieuDKGoi 
            FROM PHIEUTIEM 
            WHERE MaPhieu = @MaPhieuTiem;

            IF (@Loai = N'Lẻ')
            BEGIN
                IF EXISTS (SELECT 1 FROM HOADON WHERE MaPhieuTiem = @MaPhieuTiem AND TrangThaiThanhToan = N'Đã thanh toán')
                    SET @DaThanhToan = 1;
            END
            ELSE IF (@Loai = N'Gói' AND @MaPhieuDKGoi IS NOT NULL)
            BEGIN
                IF EXISTS (SELECT 1 FROM PHIEUDK_GOI WHERE MaPhieuDKGoi = @MaPhieuDKGoi AND NgayThanhToan IS NOT NULL)
                    SET @DaThanhToan = 1;
            END

            SELECT @DaThanhToan;
        ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);
                conn.Open();
                return (bool)cmd.ExecuteScalar();
            }
        }

        // Trong file: /DBContext/TiemChungDB.cs

        public (int STT, string TenPhong) CheckInPhieuKSL(int maPhieuTiem)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                int maCoSo = 0;
                DateTime ngayHen = DateTime.MinValue;
                int newSTT = 0;
                int maPhongDuocChon = 0;
                string tenPhongDuocChon = "";
                string maBacSiDuocChon = null;

                try
                {
                    // === Bước 1: Lấy thông tin phiếu tiêm ===
                    try
                    {
                        // SỬA LỖI QUAN TRỌNG: Lấy cả NgayLap để dự phòng (fallback)
                        string queryGetInfo = @"
                    SELECT 
                        PT.MaCoSo,
                        PT.NgayLap, 
                        (SELECT TOP 1 NgayHen FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = PT.MaPhieu) AS NgayHenChiTiet
                    FROM PHIEUTIEM PT
                    WHERE PT.MaPhieu = @MaPhieu";

                        SqlCommand cmdGetInfo = new SqlCommand(queryGetInfo, conn, transaction);
                        cmdGetInfo.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);

                        using (SqlDataReader dr = cmdGetInfo.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                maCoSo = Convert.ToInt32(dr["MaCoSo"]);

                                // LOGIC ƯU TIÊN NGÀY HẸN:
                                // 1. Nếu có ngày hẹn trong chi tiết (Khách đặt trước/Gói) -> Lấy ngày đó
                                if (dr["NgayHenChiTiet"] != DBNull.Value)
                                {
                                    ngayHen = Convert.ToDateTime(dr["NgayHenChiTiet"]);
                                }
                                // 2. Nếu KHÔNG có (Khách vãng lai/Chưa chọn thuốc) -> Lấy ngày tạo phiếu (NgayLap)
                                // Vì khách vãng lai luôn tạo phiếu và check-in trong cùng ngày
                                else if (dr["NgayLap"] != DBNull.Value)
                                {
                                    ngayHen = Convert.ToDateTime(dr["NgayLap"]);
                                }
                                // 3. Trường hợp xấu nhất: Lấy ngày hôm nay
                                else
                                {
                                    ngayHen = DateTime.Today;
                                }
                            }
                        }

                        // --- Các kiểm tra Logic ---
                        if (maCoSo == 0) throw new Exception("Không tìm thấy phiếu tiêm.");

                        // Chỉ cho phép check-in ĐÚNG NGÀY
                        if (ngayHen.Date != DateTime.Today)
                        {
                            throw new Exception($"Không thể check-in. Ngày hẹn ({ngayHen:dd/MM/yyyy}) khác với ngày hôm nay.");
                        }

                        // Kiểm tra đã check-in chưa
                        string queryCheckKSL = "SELECT count(*) FROM PHIEUKHAMSANGLOC WHERE MaPhieu = @MaPhieu";
                        SqlCommand cmdCheckKSL = new SqlCommand(queryCheckKSL, conn, transaction);
                        cmdCheckKSL.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
                        if ((int)cmdCheckKSL.ExecuteScalar() > 0) throw new Exception("Bệnh nhân này đã được cấp số khám rồi.");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("[Lỗi xác thực phiếu] " + ex.Message, ex);
                    }

                    // === Bước 2: Tìm phòng KSL vắng nhất ===
                    try
                    {
                        // Tìm phòng KSL hoạt động tại cơ sở này, sắp xếp theo số lượng khách đang chờ ít nhất
                        string queryFindRoom = @"
                    SELECT TOP 1 
                        P.MaPhong, P.TenPhong, COUNT(KSL.MaPhieu) AS SoLuongCho
                    FROM PHONG P
                    LEFT JOIN PHIEUKHAMSANGLOC KSL ON P.MaPhong = KSL.MaPhong AND CAST(KSL.NgayKham AS DATE) = @Ngay
                    WHERE P.MaCoSo = @CoSo 
                      AND P.LoaiPhong = N'Khám sàng lọc' 
                      AND P.TrangThai = 1
                    GROUP BY P.MaPhong, P.TenPhong
                    ORDER BY SoLuongCho ASC, P.MaPhong ASC"; // Ưu tiên phòng ít người nhất

                        SqlCommand cmdRoom = new SqlCommand(queryFindRoom, conn, transaction);
                        cmdRoom.Parameters.AddWithValue("@CoSo", maCoSo);
                        cmdRoom.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngayHen.Date;

                        using (var dr = cmdRoom.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                maPhongDuocChon = (int)dr["MaPhong"];
                                tenPhongDuocChon = dr["TenPhong"].ToString();
                            }
                        }

                        if (maPhongDuocChon == 0) throw new Exception("Không tìm thấy phòng khám sàng lọc nào đang hoạt động.");
                    }
                    catch (Exception ex) { throw new Exception("[Lỗi tìm phòng] " + ex.Message, ex); }

                    // === Bước 3: Lấy số thứ tự (STT) tiếp theo ===
                    try
                    {
                        string querySTT = "SELECT ISNULL(MAX(STT), 0) + 1 FROM PHIEUKHAMSANGLOC WHERE MaPhong = @P AND CAST(NgayKham AS DATE) = @D";
                        SqlCommand cmdSTT = new SqlCommand(querySTT, conn, transaction);
                        cmdSTT.Parameters.AddWithValue("@P", maPhongDuocChon);
                        cmdSTT.Parameters.Add("@D", SqlDbType.Date).Value = ngayHen.Date;
                        newSTT = (int)cmdSTT.ExecuteScalar();
                    }
                    catch (Exception ex) { throw new Exception("[Lỗi cấp số] " + ex.Message, ex); }

                    // === Bước 4: Tìm bác sĩ trực phòng đó (Optional) ===
                    SqlCommand cmdBS = new SqlCommand("SELECT TOP 1 MaNV FROM NHANVIEN WHERE MaPhong = @P AND TrangThai = 1", conn, transaction);
                    cmdBS.Parameters.AddWithValue("@P", maPhongDuocChon);
                    object bsObj = cmdBS.ExecuteScalar();
                    if (bsObj != null) maBacSiDuocChon = bsObj.ToString();

                    // === Bước 5: Lưu dữ liệu (INSERT & UPDATE) ===
                    try
                    {
                        // 5.1 Tạo phiếu khám
                        string sqlIns = "INSERT INTO PHIEUKHAMSANGLOC (MaPhieu, NgayKham, MaPhong, MaBacSiKham, STT) VALUES (@MP, @Ngay, @P, @BS, @STT)";
                        SqlCommand cmdIns = new SqlCommand(sqlIns, conn, transaction);
                        cmdIns.Parameters.AddWithValue("@MP", maPhieuTiem);
                        cmdIns.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngayHen.Date;
                        cmdIns.Parameters.AddWithValue("@P", maPhongDuocChon);
                        cmdIns.Parameters.AddWithValue("@BS", (object)maBacSiDuocChon ?? DBNull.Value);
                        cmdIns.Parameters.AddWithValue("@STT", newSTT);
                        cmdIns.ExecuteNonQuery();

                        // 5.2 Cập nhật trạng thái phiếu tiêm (Gán phòng khám vào để Lễ tân theo dõi)
                        // Lưu ý: Cột MaPhong trong PHIEUTIEM có thể dùng để lưu Phòng Tiêm hoặc Phòng Khám tùy giai đoạn.
                        // Ở giai đoạn này ta lưu Phòng Khám.
                        string sqlUpd = "UPDATE PHIEUTIEM SET STT = @STT, MaPhong = @P WHERE MaPhieu = @MP";
                        SqlCommand cmdUpd = new SqlCommand(sqlUpd, conn, transaction);
                        cmdUpd.Parameters.AddWithValue("@STT", newSTT);
                        cmdUpd.Parameters.AddWithValue("@P", maPhongDuocChon);
                        cmdUpd.Parameters.AddWithValue("@MP", maPhieuTiem);
                        cmdUpd.ExecuteNonQuery();
                    }
                    catch (Exception ex) { throw new Exception("[Lỗi lưu dữ liệu] " + ex.Message, ex); }

                    transaction.Commit();
                    return (newSTT, tenPhongDuocChon);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(ex.Message); // Ném lỗi gốc ra ngoài để Controller bắt
                }
            }
        }

        public KhamSangLocSubmitModel GetChiTietPhieuKham(int maPhieu)
        {
            KhamSangLocSubmitModel phieuKham = null;
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                string query = "SELECT * FROM PHIEUKHAMSANGLOC WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        phieuKham = new KhamSangLocSubmitModel
                        {
                            MaPhieu = Convert.ToInt32(dr["MaPhieu"]),
                            NgayKham = Convert.ToDateTime(dr["NgayKham"]),
                            ChieuCao = dr["ChieuCao"] != DBNull.Value ? Convert.ToDecimal(dr["ChieuCao"]) : (decimal?)null,
                            CanNang = dr["CanNang"] != DBNull.Value ? Convert.ToDecimal(dr["CanNang"]) : (decimal?)null,
                            Mach = dr["Mach"] != DBNull.Value ? Convert.ToInt32(dr["Mach"]) : (int?)null,
                            HuyetAp = dr["HuyetAp"]?.ToString(),
                            NhipTho = dr["NhipTho"] != DBNull.Value ? Convert.ToInt32(dr["NhipTho"]) : (int?)null,
                            KetLuan = dr["KetLuan"].ToString(),
                            GhiChu = dr["GhiChu"]?.ToString(),
                            MaBacSiKham = dr["MaBacSiKham"]?.ToString()
                        };
                    }
                }
            }
            return phieuKham;
        }

        #endregion

        // Trong file: DBContext/TiemChungDB.cs

        // 1. Tìm Vắc xin để chỉ định (Có check tồn kho)
        public List<VaccineAvailableModel> SearchVaccineForDoctor(string keyword, int maCoSo)
        {
            var list = new List<VaccineAvailableModel>();
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                // Tìm vắc xin (ưu tiên lấy lô có hạn dùng gần nhất - FEFO)
                string query = @"
            SELECT TOP 20 
                V.MaVaccine, 
                V.TenVacXin, 
                V.Gia,
                L.MaLo,
                L.HanSuDung,
                TK.SoLuongHienTai
            FROM VACCINE V
            JOIN LO_VACCINE L ON V.MaVaccine = L.MaVaccine
            JOIN TONKHO_COSO TK ON L.MaLo = TK.MaLo
            WHERE TK.MaCoSo = @MaCoSo 
              AND TK.SoLuongHienTai > 0
              AND L.HanSuDung > GETDATE()
              AND (V.TenVacXin LIKE @Keyword OR V.MaVaccine LIKE @Keyword)
            ORDER BY L.HanSuDung ASC"; // Lấy lô hết hạn trước ra trước

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new VaccineAvailableModel
                        {
                            MaVaccine = dr["MaVaccine"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString(),
                            Gia = Convert.ToDecimal(dr["Gia"]),
                            MaLoGoiY = dr["MaLo"].ToString(), // Lô hệ thống tự chọn
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            TonKho = Convert.ToInt32(dr["SoLuongHienTai"])
                        });
                    }
                }
            }
            return list;
        }

        // =================================================================================
        // 1. HÀM DÙNG CHUNG: TỰ ĐỘNG TÍNH TOÁN & CẬP NHẬT HÓA ĐƠN
        // =================================================================================
        private void CapNhatHoaDonTuDong(int maPhieu, SqlConnection conn, SqlTransaction trans)
        {
            // B1: Lấy thông tin Khách hàng từ Phiếu tiêm
            string getInfo = "SELECT PT.MaNguoiDK, NT.MaKH FROM PHIEUTIEM PT JOIN NGUOI_TIEM_DK NT ON PT.MaNguoiDK = NT.MaNguoiDK WHERE PT.MaPhieu = @P";
            string maKH = "";
            using (SqlCommand cmd = new SqlCommand(getInfo, conn, trans))
            {
                cmd.Parameters.AddWithValue("@P", maPhieu);
                object res = cmd.ExecuteScalar(); // Lấy MaKH (cần query join kỹ hơn nếu maKH ở bảng NguoiTiemDK trả về ID)
                                                  // Giả sử lấy được MaKH string trực tiếp hoặc qua join
                using (var dr = cmd.ExecuteReader()) { if (dr.Read()) maKH = dr["MaKH"].ToString(); }
            }

            // B2: Tìm hoặc Tạo Hóa Đơn (Chưa thanh toán)
            string findHD = "SELECT MaHD FROM HOADON WHERE MaPhieuTiem = @P AND TrangThaiThanhToan = N'Chưa thanh toán'";
            int maHD = 0;

            using (SqlCommand cmd = new SqlCommand(findHD, conn, trans))
            {
                cmd.Parameters.AddWithValue("@P", maPhieu);
                object res = cmd.ExecuteScalar();
                if (res != null) maHD = Convert.ToInt32(res);
                else
                {
                    // Tạo mới nếu chưa có
                    string createHD = "INSERT INTO HOADON (MaKH, MaPhieuTiem, TrangThaiThanhToan, TongTien) OUTPUT INSERTED.MaHD VALUES (@K, @P, N'Chưa thanh toán', 0)";
                    using (SqlCommand cmdIns = new SqlCommand(createHD, conn, trans))
                    {
                        cmdIns.Parameters.AddWithValue("@K", maKH);
                        cmdIns.Parameters.AddWithValue("@P", maPhieu);
                        maHD = (int)cmdIns.ExecuteScalar();
                    }
                }
            }

            // B3: Xóa sạch chi tiết hóa đơn cũ (để insert lại cho chuẩn, tránh duplicate)
            string clearCTHD = "DELETE FROM CT_HOADON WHERE MaHD = @HD";
            using (SqlCommand cmd = new SqlCommand(clearCTHD, conn, trans))
            {
                cmd.Parameters.AddWithValue("@HD", maHD);
                cmd.ExecuteNonQuery();
            }

            // B4: Insert lại toàn bộ chi tiết dựa trên CHI_TIET_PHIEU_TIEM hiện tại
            // Chỉ lấy những mũi ĐÃ CÓ VACCINE (MaLo không null)
            string syncCTHD = @"
        INSERT INTO CT_HOADON (MaHD, MaChiTietPhieuTiem, DonGia, ThanhTien)
        SELECT 
            @HD, 
            CT.MaChiTietPhieuTiem, 
            L.DonGia, 
            L.DonGia -- (Thành tiền = Đơn giá * 1)
        FROM CHI_TIET_PHIEU_TIEM CT
        JOIN LO_VACCINE L ON CT.MaLo = L.MaLo
        WHERE CT.MaPhieu = @P AND CT.MaLo IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(syncCTHD, conn, trans))
            {
                cmd.Parameters.AddWithValue("@HD", maHD);
                cmd.Parameters.AddWithValue("@P", maPhieu);
                cmd.ExecuteNonQuery();
            }

            // B5: Cập nhật lại Tổng Tiền ở bảng HOADON
            string updateTong = "UPDATE HOADON SET TongTien = ISNULL((SELECT SUM(ThanhTien) FROM CT_HOADON WHERE MaHD = @HD), 0) WHERE MaHD = @HD";
            using (SqlCommand cmd = new SqlCommand(updateTong, conn, trans))
            {
                cmd.Parameters.AddWithValue("@HD", maHD);
                cmd.ExecuteNonQuery();
            }
        }

        // =================================================================================
        // 2. HÀM THÊM VACCINE (GỌI HÀM CHUNG)
        // =================================================================================
        public bool AddChiTietMuiTiem(int maPhieu, string maLo, DateTime ngayHen)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // --- Logic Thêm/Sửa Mũi Tiêm ---
                    string checkEmpty = "SELECT TOP 1 MaChiTietPhieuTiem FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = @MaPhieu AND MaLo IS NULL";
                    SqlCommand cmdCheck = new SqlCommand(checkEmpty, conn, trans);
                    cmdCheck.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    object emptyId = cmdCheck.ExecuteScalar();

                    if (emptyId != null)
                    {
                        // Update vào chỗ trống
                        string update = "UPDATE CHI_TIET_PHIEU_TIEM SET MaLo = @MaLo, NgayHen = @D WHERE MaChiTietPhieuTiem = @ID";
                        SqlCommand cmd = new SqlCommand(update, conn, trans);
                        cmd.Parameters.AddWithValue("@MaLo", maLo);
                        cmd.Parameters.AddWithValue("@D", ngayHen);
                        cmd.Parameters.AddWithValue("@ID", emptyId);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // Insert dòng mới
                        string insert = "INSERT INTO CHI_TIET_PHIEU_TIEM (MaPhieu, MaLo, HinhThucTiem, MuiThuMay, NgayHen) VALUES (@P, @L, N'Lẻ', 1, @D)";
                        SqlCommand cmd = new SqlCommand(insert, conn, trans);
                        cmd.Parameters.AddWithValue("@P", maPhieu);
                        cmd.Parameters.AddWithValue("@L", maLo);
                        cmd.Parameters.AddWithValue("@D", ngayHen);
                        cmd.ExecuteNonQuery();
                    }

                    // --- GỌI HÀM CHUNG ĐỂ SỬA HÓA ĐƠN ---
                    CapNhatHoaDonTuDong(maPhieu, conn, trans);

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception("Lỗi AddVaccine: " + ex.Message);
                }
            }
        }

        // =================================================================================
        // 3. HÀM XÓA VACCINE (GỌI HÀM CHUNG)
        // =================================================================================
        public bool RemoveChiTietMuiTiem(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Lấy MaPhieu để dùng sau
                    string getPhieu = "SELECT MaPhieu FROM CHI_TIET_PHIEU_TIEM WHERE MaChiTietPhieuTiem = @ID";
                    SqlCommand cmdGet = new SqlCommand(getPhieu, conn, trans);
                    cmdGet.Parameters.AddWithValue("@ID", id);
                    int maPhieu = Convert.ToInt32(cmdGet.ExecuteScalar());

                    // Đếm số lượng
                    string countQ = "SELECT COUNT(*) FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = @P";
                    SqlCommand cmdCount = new SqlCommand(countQ, conn, trans);
                    cmdCount.Parameters.AddWithValue("@P", maPhieu);
                    int count = (int)cmdCount.ExecuteScalar();

                    // --- Logic Xóa/Sửa Mũi Tiêm ---
                    // Lưu ý: Phải xóa CT_HOADON liên quan đến dòng này trước khi xóa dòng này (nếu có FK cascade thì k cần, nhưng làm thủ công cho chắc)
                    string preDeleteHD = "DELETE FROM CT_HOADON WHERE MaChiTietPhieuTiem = @ID";
                    SqlCommand cmdPre = new SqlCommand(preDeleteHD, conn, trans);
                    cmdPre.Parameters.AddWithValue("@ID", id);
                    cmdPre.ExecuteNonQuery();

                    if (count > 1)
                    {
                        // Xóa thật
                        string del = "DELETE FROM CHI_TIET_PHIEU_TIEM WHERE MaChiTietPhieuTiem = @ID AND NgayTiem IS NULL";
                        SqlCommand cmd = new SqlCommand(del, conn, trans);
                        cmd.Parameters.AddWithValue("@ID", id);
                        if (cmd.ExecuteNonQuery() == 0) throw new Exception("Không xóa được (Đã tiêm).");
                    }
                    else
                    {
                        // Set Null
                        string setNull = "UPDATE CHI_TIET_PHIEU_TIEM SET MaLo = NULL WHERE MaChiTietPhieuTiem = @ID AND NgayTiem IS NULL";
                        SqlCommand cmd = new SqlCommand(setNull, conn, trans);
                        cmd.Parameters.AddWithValue("@ID", id);
                        if (cmd.ExecuteNonQuery() == 0) throw new Exception("Không hủy được (Đã tiêm).");
                    }

                    // --- GỌI HÀM CHUNG ĐỂ TÍNH LẠI TỔNG TIỀN ---
                    CapNhatHoaDonTuDong(maPhieu, conn, trans);

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception("Lỗi RemoveVaccine: " + ex.Message);
                }
            }
        }
    }
}