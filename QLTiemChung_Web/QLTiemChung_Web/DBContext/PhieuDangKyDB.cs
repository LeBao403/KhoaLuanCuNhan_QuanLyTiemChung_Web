using QLTiemChung_Web.Models;
using QLTiemChung_Web.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace QLTiemChung_Web.DBContext
{
    public class PhieuDangKyDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        #region Đăng Ký Tiêm & Thanh Toán
        // ===================================================================================
        // VÙNG 1: ĐĂNG KÝ TIÊM & THANH TOÁN
        // Bao gồm: Tạo phiếu đăng ký, xem chi tiết, kiểm tra/xác nhận thanh toán.
        // ===================================================================================

        // === HÀM PUBLIC ===

        //public List<PhieuDangKyViewModel> SearchPhieuDangKy(PhieuDangKyFilterModel filter)
        //{
        //    var list = new List<PhieuDangKyViewModel>();

        //    if (filter == null) filter = new PhieuDangKyFilterModel();
        //    string keywordSDT = filter.SDT?.Trim() ?? "";

        //    using (SqlConnection conn = new SqlConnection(connectStr))
        //    {
        //        StringBuilder queryBuilder = new StringBuilder(@"
        //    SELECT 
        //        PDK.MaPhieuDK,
        //        KH.HoTen AS TenNguoiDangKy,
        //        KH.SDT AS SDTNguoiDangKy,
        //        PDK.NgayDangKy,
        //        PDK.HinhThucDangKy,
        //        PDK.TrangThai,
        //        (SELECT COUNT(*) FROM NGUOI_TIEM_DK NTDK WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK) AS SoNguoiTiem
        //    FROM 
        //        PHIEUDANGKY PDK
        //    LEFT JOIN 
        //        KHACHHANG KH ON PDK.MaKHDK = KH.MaKH
        //    WHERE 1=1 
        //");

        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = conn;

        //        // 1. Lọc theo SĐT
        //        if (!string.IsNullOrEmpty(keywordSDT))
        //        {
        //            queryBuilder.Append(" AND KH.SDT LIKE @KeywordSDT ");
        //            cmd.Parameters.AddWithValue("@KeywordSDT", "%" + keywordSDT + "%");
        //        }

        //        // 2. Lọc theo Hình thức đăng ký
        //        if (!string.IsNullOrEmpty(filter.HinhThucDangKy))
        //        {
        //            queryBuilder.Append(" AND PDK.HinhThucDangKy = @HinhThuc ");
        //            cmd.Parameters.AddWithValue("@HinhThuc", filter.HinhThucDangKy);
        //        }

        //        // 3. Lọc theo KHOẢNG Ngày đăng ký
        //        if (filter.FromDate.HasValue)
        //        {
        //            queryBuilder.Append(" AND CAST(PDK.NgayDangKy AS DATE) >= @FromDate ");
        //            cmd.Parameters.AddWithValue("@FromDate", filter.FromDate.Value.Date);
        //        }
        //        if (filter.ToDate.HasValue)
        //        {
        //            queryBuilder.Append(" AND CAST(PDK.NgayDangKy AS DATE) <= @ToDate ");
        //            cmd.Parameters.AddWithValue("@ToDate", filter.ToDate.Value.Date);
        //        }

        //        queryBuilder.Append(" ORDER BY PDK.NgayDangKy DESC");

        //        cmd.CommandText = queryBuilder.ToString();
        //        conn.Open();

        //        using (SqlDataReader dr = cmd.ExecuteReader())
        //        {
        //            while (dr.Read())
        //            {
        //                list.Add(new PhieuDangKyViewModel
        //                {
        //                    MaPhieuDK = Convert.ToInt32(dr["MaPhieuDK"]),
        //                    TenNguoiDangKy = dr["TenNguoiDangKy"].ToString(),
        //                    SDTNguoiDangKy = dr["SDTNguoiDangKy"].ToString(),
        //                    NgayDangKy = Convert.ToDateTime(dr["NgayDangKy"]),
        //                    HinhThucDangKy = dr["HinhThucDangKy"].ToString(),
        //                    TrangThai = dr["TrangThai"].ToString(),
        //                    SoNguoiTiem = Convert.ToInt32(dr["SoNguoiTiem"])
        //                });
        //            }
        //        }
        //    }
        //    return list;
        //}

        public List<PhieuDangKyViewModel> SearchPhieuDangKy(PhieuDangKyFilterModel filter, int? maCoSo = null)
        {
            var list = new List<PhieuDangKyViewModel>();
            if (filter == null) filter = new PhieuDangKyFilterModel();
            string keywordSDT = filter.SDT?.Trim() ?? "";

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                // === SỬA CÂU SQL: JOIN SÂU VÀO CHI_TIET_PHIEU_TIEM ===
                StringBuilder queryBuilder = new StringBuilder(@"
        SELECT 
            PDK.MaPhieuDK,
            KH.HoTen AS TenNguoiDangKy,
            KH.SDT AS SDTNguoiDangKy,
            PDK.NgayDangKy,
            PDK.HinhThucDangKy,
            PDK.TrangThai,
            (SELECT COUNT(*) FROM NGUOI_TIEM_DK NTDK WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK) AS SoNguoiTiem
        FROM 
            PHIEUDANGKY PDK
        LEFT JOIN 
            KHACHHANG KH ON PDK.MaKHDK = KH.MaKH
        WHERE 1=1 
        
        -- ĐIỀU KIỆN LỌC (EXISTS)
        AND EXISTS (
            SELECT 1 
            FROM NGUOI_TIEM_DK NTDK
            JOIN PHIEUTIEM PT ON NTDK.MaNguoiDK = PT.MaNguoiDK
            -- MỚI: Join thêm bảng Chi Tiết để lấy NgayHen
            JOIN CHI_TIET_PHIEU_TIEM CTPT ON PT.MaPhieu = CTPT.MaPhieu 
            
            WHERE NTDK.MaPhieuDK = PDK.MaPhieuDK
              AND PT.TrangThai != N'Đã hủy' 
              AND PT.TrangThai != N'Hủy'
              
              -- Lọc theo Cơ sở (nếu có)
              AND (@MaCoSoFilter IS NULL OR PT.MaCoSo = @MaCoSoFilter)
              
              -- Lọc theo NGAY HẸN (trong bảng CHI_TIET_PHIEU_TIEM)
              AND (@FromDate IS NULL OR CAST(CTPT.NgayHen AS DATE) >= @FromDate)
              AND (@ToDate IS NULL OR CAST(CTPT.NgayHen AS DATE) <= @ToDate)
        )
    ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                // Tham số
                cmd.Parameters.AddWithValue("@MaCoSoFilter", (object)maCoSo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FromDate", filter.FromDate.HasValue ? (object)filter.FromDate.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@ToDate", filter.ToDate.HasValue ? (object)filter.ToDate.Value.Date : DBNull.Value);

                if (!string.IsNullOrEmpty(keywordSDT))
                {
                    queryBuilder.Append(" AND KH.SDT LIKE @KeywordSDT ");
                    cmd.Parameters.AddWithValue("@KeywordSDT", "%" + keywordSDT + "%");
                }

                if (!string.IsNullOrEmpty(filter.HinhThucDangKy))
                {
                    queryBuilder.Append(" AND PDK.HinhThucDangKy = @HinhThuc ");
                    cmd.Parameters.AddWithValue("@HinhThuc", filter.HinhThucDangKy);
                }

                // Sắp xếp: Ưu tiên ngày đăng ký mới nhất
                queryBuilder.Append(" ORDER BY PDK.NgayDangKy DESC");

                cmd.CommandText = queryBuilder.ToString();
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new PhieuDangKyViewModel
                        {
                            MaPhieuDK = Convert.ToInt32(dr["MaPhieuDK"]),
                            TenNguoiDangKy = dr["TenNguoiDangKy"].ToString(),
                            SDTNguoiDangKy = dr["SDTNguoiDangKy"].ToString(),
                            NgayDangKy = Convert.ToDateTime(dr["NgayDangKy"]),
                            HinhThucDangKy = dr["HinhThucDangKy"].ToString(),
                            TrangThai = dr["TrangThai"].ToString(),
                            SoNguoiTiem = Convert.ToInt32(dr["SoNguoiTiem"])
                        });
                    }
                }
            }
            return list;
        }

        public PhieuDangKyDetailsViewModel GetPhieuDangKyDetails(int maPhieuDK)
        {
            var model = new PhieuDangKyDetailsViewModel
            {
                DanhSachNguoiTiem = new List<NguoiTiemDetailsViewModel>()
            };

            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // ... (Phần 1 & 2: Lấy PDK và NguoiTiem GIỮ NGUYÊN) ...
                    // (Bạn copy lại đoạn code phần 1 và 2 cũ vào đây để tiết kiệm chỗ nhé)

                    // === TRUY VẤN 1: Lấy Phiếu Đăng Ký ===
                    string queryPDK = @"SELECT PDK.*, KH.HoTen, KH.SDT FROM PHIEUDANGKY PDK JOIN KHACHHANG KH ON PDK.MaKHDK = KH.MaKH WHERE PDK.MaPhieuDK = @MaPhieuDK";
                    SqlCommand cmdPDK = new SqlCommand(queryPDK, conn, transaction);
                    cmdPDK.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                    using (SqlDataReader drPDK = cmdPDK.ExecuteReader())
                    {
                        if (drPDK.Read())
                        {
                            model.PhieuDangKy = new PhieuDangKy { MaPhieuDK = maPhieuDK, MaKHDK = drPDK["MaKHDK"].ToString(), NgayDangKy = Convert.ToDateTime(drPDK["NgayDangKy"]), HinhThucDangKy = drPDK["HinhThucDangKy"].ToString(), TrangThai = drPDK["TrangThai"].ToString() };
                            model.NguoiDangKy = new KhachHang { HoTen = drPDK["HoTen"].ToString(), SDT = drPDK["SDT"].ToString() };
                        }
                        else { throw new Exception("Không tìm thấy Phiếu Đăng Ký."); }
                    }

                    // === TRUY VẤN 2: Lấy Danh sách Người Tiêm ===
                    string queryNguoiTiem = @"SELECT NTDK.MaNguoiDK, NTDK.MaKH, NTDK.QuanHe, KH.HoTen, KH.NgaySinh, KH.GioiTinh FROM NGUOI_TIEM_DK NTDK JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH WHERE NTDK.MaPhieuDK = @MaPhieuDK";
                    SqlCommand cmdNguoiTiem = new SqlCommand(queryNguoiTiem, conn, transaction);
                    cmdNguoiTiem.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                    using (SqlDataReader drNT = cmdNguoiTiem.ExecuteReader())
                    {
                        while (drNT.Read())
                        {
                            model.DanhSachNguoiTiem.Add(new NguoiTiemDetailsViewModel
                            {
                                NguoiTiemDK = new NguoiTiemDK { MaNguoiDK = Convert.ToInt32(drNT["MaNguoiDK"]), MaKH = drNT["MaKH"].ToString(), MaPhieuDK = maPhieuDK, QuanHe = drNT["QuanHe"].ToString() },
                                KhachHang = new KhachHang { HoTen = drNT["HoTen"].ToString(), NgaySinh = Convert.ToDateTime(drNT["NgaySinh"]), GioiTinh = drNT["GioiTinh"].ToString() }
                            });
                        }
                    }

                    // === TRUY VẤN 3: Lấy Phiếu Tiêm ===
                    foreach (var nguoiTiem in model.DanhSachNguoiTiem)
                    {
                        string queryPhieuTiem = @"
                    SELECT 
                        PT.MaPhieu, PT.NgayLap, PT.TrangThai, PT.TongSoMui, PT.Loai, PT.MaPhieuDKGoi, PT.STT,
                        CS.TenCoSo, 
                        ISNULL(P.TenPhong, N'Chưa gán') AS TenPhongKSL,
                        (SELECT TOP 1 NgayHen FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = PT.MaPhieu) AS NgayHenChiTiet
                    FROM PHIEUTIEM PT
                    JOIN COSOTIEM CS ON PT.MaCoSo = CS.MaCoSo
                    LEFT JOIN PHIEUKHAMSANGLOC PKSL ON PT.MaPhieu = PKSL.MaPhieu
                    LEFT JOIN PHONG P ON PKSL.MaPhong = P.MaPhong
                    WHERE PT.MaNguoiDK = @MaNguoiDK";

                        SqlCommand cmdPT = new SqlCommand(queryPhieuTiem, conn, transaction);
                        cmdPT.Parameters.AddWithValue("@MaNguoiDK", nguoiTiem.NguoiTiemDK.MaNguoiDK);

                        using (SqlDataReader drPT = cmdPT.ExecuteReader())
                        {
                            while (drPT.Read())
                            {
                                var phieuTiemVM = new PhieuTiemFullDetails
                                {
                                    PhieuTiem = new PhieuTiem
                                    {
                                        MaPhieu = Convert.ToInt32(drPT["MaPhieu"]),
                                        NgayLap = Convert.ToDateTime(drPT["NgayLap"]),
                                        // NgayHen: ĐÃ XÓA KHỎI CLASS PHIEUTIEM NÊN KHÔNG GÁN Ở ĐÂY NỮA
                                        TrangThai = drPT["TrangThai"].ToString(),
                                        TongSoMui = Convert.ToInt32(drPT["TongSoMui"]),
                                        Loai = drPT["Loai"].ToString(),
                                        MaPhieuDKGoi = drPT["MaPhieuDKGoi"] != DBNull.Value ? (int?)drPT["MaPhieuDKGoi"] : null,
                                        STT = drPT["STT"] != DBNull.Value ? (int?)drPT["STT"] : null
                                    },
                                    TenCoSo = drPT["TenCoSo"].ToString(),
                                    TenPhongKSL = drPT["TenPhongKSL"].ToString(),

                                    // (SỬA) Gán vào thuộc tính MỚI của ViewModel
                                    NgayHenDisplay = drPT["NgayHenChiTiet"] != DBNull.Value
                                                  ? Convert.ToDateTime(drPT["NgayHenChiTiet"])
                                                  : DateTime.MinValue
                                };
                                nguoiTiem.PhieuTiemList.Add(phieuTiemVM);
                            }
                        }

                        // Kiểm tra thanh toán (Giữ nguyên)
                        foreach (var phieuTiemVM in nguoiTiem.PhieuTiemList)
                        {
                            if (phieuTiemVM.PhieuTiem.Loai == "Lẻ")
                            {
                                (phieuTiemVM.DaThanhToan, phieuTiemVM.MaHienThiHoaDon) = CheckThanhToanNoiBo_Le(phieuTiemVM.PhieuTiem.MaPhieu, conn, transaction);
                            }
                            else if (phieuTiemVM.PhieuTiem.Loai == "Gói" && phieuTiemVM.PhieuTiem.MaPhieuDKGoi.HasValue)
                            {
                                (phieuTiemVM.DaThanhToan, phieuTiemVM.MaHienThiHoaDon) = CheckThanhToanNoiBo_Goi(phieuTiemVM.PhieuTiem.MaPhieuDKGoi.Value, conn, transaction);
                            }
                        }

                        // 4. Lấy CHI_TIET_PHIEU_TIEM
                        foreach (var phieuTiem in nguoiTiem.PhieuTiemList)
                        {
                            string queryCTPT = @"
                        SELECT CTPT.*, V.TenVacXin, 
                            ISNULL(NV.HoTen, N'Chưa gán') AS TenBacSi
                        FROM CHI_TIET_PHIEU_TIEM CTPT
                        JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
                        JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
                        LEFT JOIN NHANVIEN NV ON CTPT.BacSiTiem = NV.MaNV
                        WHERE CTPT.MaPhieu = @MaPhieu";

                            SqlCommand cmdCTPT = new SqlCommand(queryCTPT, conn, transaction);
                            cmdCTPT.Parameters.AddWithValue("@MaPhieu", phieuTiem.PhieuTiem.MaPhieu);

                            using (SqlDataReader drCTPT = cmdCTPT.ExecuteReader())
                            {
                                while (drCTPT.Read())
                                {
                                    phieuTiem.ChiTietTiemList.Add(new ChiTietTiemViewModel
                                    {
                                        TenVaccine = drCTPT["TenVacXin"].ToString(),
                                        TenBacSi = drCTPT["TenBacSi"].ToString(),
                                        ChiTietPhieuTiem = new ChiTietPhieuTiem
                                        {
                                            MaChiTietPhieuTiem = Convert.ToInt32(drCTPT["MaChiTietPhieuTiem"]),
                                            MaLo = drCTPT["MaLo"].ToString(),
                                            HinhThucTiem = drCTPT["HinhThucTiem"].ToString(),
                                            MuiThuMay = drCTPT["MuiThuMay"] != DBNull.Value ? (int?)drCTPT["MuiThuMay"] : null,
                                            TinhTrangSauTiem = drCTPT["TinhTrangSauTiem"]?.ToString(),

                                            // (SỬA) Đọc NgayHen và NgayTiem (Ép kiểu an toàn)
                                            NgayHen = Convert.ToDateTime(drCTPT["NgayHen"]),
                                            NgayTiem = drCTPT["NgayTiem"] != DBNull.Value ? (DateTime?)drCTPT["NgayTiem"] : null
                                        }
                                    });
                                }
                            }
                        }
                    }

                    transaction.Commit();
                    return model;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }


        // === HÀM HELPER MỚI: ĐỌC PHÁC ĐỒ, TÍNH NGÀY, TÌM LÔ ===
        private List<ChiTietPhacDoItem> LayPhacDoVaTimLo(int maGoi, DateTime ngayBatDau, SqlConnection conn, SqlTransaction tran)
        {
            var listPhacDo = new List<ChiTietPhacDoItem>();

            // 1. Lấy thông tin phác đồ
            string queryPhacDo = @"
        SELECT P.MaVaccine, V.TenVacXin, P.ThuTuMui, P.KhoangCachNgay
        FROM PHACDO_GOI P
        JOIN VACCINE V ON P.MaVaccine = V.MaVaccine
        WHERE P.MaGoi = @MaGoi
        ORDER BY P.KhoangCachNgay ASC, P.ThuTuMui ASC";

            SqlCommand cmd = new SqlCommand(queryPhacDo, conn, tran);
            cmd.Parameters.AddWithValue("@MaGoi", maGoi);

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    int khoangCach = Convert.ToInt32(dr["KhoangCachNgay"]);

                    listPhacDo.Add(new ChiTietPhacDoItem
                    {
                        MaVaccine = dr["MaVaccine"].ToString(),
                        TenVaccine = dr["TenVacXin"].ToString(),
                        MuiThuMay = Convert.ToInt32(dr["ThuTuMui"]),
                        // TÍNH TOÁN NGÀY HẸN TỰ ĐỘNG
                        NgayHenDuKien = ngayBatDau.Date.AddDays(khoangCach),
                        MaLoTemp = null // Sẽ tìm ở bước sau
                    });
                }
            }

            // 2. Tìm Lô cho từng dòng trong phác đồ
            foreach (var item in listPhacDo)
            {
                // Logic tìm lô "thông minh" (như cũ)
                string queryTimLo = @"
            SELECT TOP 1 LV.MaLo 
            FROM LO_VACCINE LV
            JOIN TONKHO_COSO TK ON LV.MaLo = TK.MaLo
            WHERE LV.MaVaccine = @MaVaccine 
              AND LV.HanSuDung > GETDATE() 
              AND TK.SoLuongHienTai > 0
            ORDER BY LV.HanSuDung ASC";

                SqlCommand cmdTimLo = new SqlCommand(queryTimLo, conn, tran);
                cmdTimLo.Parameters.AddWithValue("@MaVaccine", item.MaVaccine);

                object result = cmdTimLo.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    item.MaLoTemp = result.ToString();
                }
                else
                {
                    throw new Exception($"Vắc xin '{item.TenVaccine}' (Mũi {item.MuiThuMay}) trong gói hiện đã hết hàng.");
                }
            }

            return listPhacDo;
        }

        // === PUBLIC 1: DÙNG CHO STAFF (OFFLINE) ===
        public bool CreatePhieuDangKy(PhieuDangKyCreateModel model)
        {
            try
            {
                int id = CreatePhieuDangKy_Base(model, "Offline");
                return id > 0;
            }
            catch
            {
                throw;
            }
        }

        // === PUBLIC 2: DÙNG CHO KHÁCH (ONLINE) ===
        public int CreatePhieuDangKy_Online(PhieuDangKyCreateModel model)
        {
            try
            {
                return CreatePhieuDangKy_Base(model, "Online");
            }
            catch
            {
                throw;
            }
        }


        private int CreatePhieuDangKy_Base(PhieuDangKyCreateModel model, string hinhThucDangKy)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. TẠO PHIẾU ĐĂNG KÝ CHÍNH (HEADER)
                    string queryPDK = @"
                INSERT INTO PHIEUDANGKY (MaKHDK, NgayDangKy, HinhThucDangKy, TrangThai)
                VALUES (@MaKHDK, GETDATE(), @HinhThuc, N'Đã xác nhận'); 
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    SqlCommand cmdPDK = new SqlCommand(queryPDK, conn, transaction);
                    cmdPDK.Parameters.AddWithValue("@MaKHDK", model.MaKHDK.Trim());
                    cmdPDK.Parameters.AddWithValue("@HinhThuc", hinhThucDangKy);
                    int maPhieuDK = (int)cmdPDK.ExecuteScalar();

                    if (maPhieuDK <= 0) throw new Exception("Không thể tạo Phiếu Đăng Ký.");

                    // 2. DUYỆT QUA TỪNG NGƯỜI TIÊM
                    foreach (var nguoiTiem in model.DanhSachNguoiTiem)
                    {
                        // 2.1 Lưu người tiêm
                        string queryNTDK = @"
                    INSERT INTO NGUOI_TIEM_DK (MaPhieuDK, MaKH, QuanHe)
                    VALUES (@MaPhieuDK, @MaKH, @QuanHe);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        SqlCommand cmdNTDK = new SqlCommand(queryNTDK, conn, transaction);
                        cmdNTDK.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);
                        cmdNTDK.Parameters.AddWithValue("@MaKH", nguoiTiem.MaKH.Trim());
                        cmdNTDK.Parameters.AddWithValue("@QuanHe", nguoiTiem.QuanHe ?? "Bản thân");
                        int maNguoiDK = (int)cmdNTDK.ExecuteScalar();

                        // 2.2 Phân loại Vắc xin / Gói
                        var listIds = nguoiTiem.SelectedVaccineOrGoiIds ?? new List<string>();
                        var dsGoiIds = listIds.Where(id => id.StartsWith("GOI")).Select(id => Convert.ToInt32(id.Replace("GOI", "").Trim())).ToList();
                        var dsLeMaLo = listIds.Where(id => !id.StartsWith("GOI")).Select(id => id.Trim()).ToList();

                        int maPhieuTiemDaiDien = 0;

                        // === TRƯỜNG HỢP A: CÓ CHỌN VẮC XIN HOẶC GÓI ===
                        if (dsLeMaLo.Any() || dsGoiIds.Any())
                        {
                            // A.1: Xử lý Lẻ (Giữ nguyên logic cũ)
                            if (dsLeMaLo.Any())
                            {
                                string queryPT = @"INSERT INTO PHIEUTIEM (MaNguoiDK, Loai, MaCoSo, TongSoMui, TrangThai) VALUES (@Ma, N'Lẻ', @CoSo, @Tong, N'Đang thực hiện'); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                                SqlCommand cmdPT = new SqlCommand(queryPT, conn, transaction);
                                cmdPT.Parameters.AddWithValue("@Ma", maNguoiDK);
                                cmdPT.Parameters.AddWithValue("@CoSo", nguoiTiem.MaCoSo);
                                cmdPT.Parameters.AddWithValue("@Tong", dsLeMaLo.Count);
                                int maPT = (int)cmdPT.ExecuteScalar();

                                foreach (var maLo in dsLeMaLo)
                                {
                                    string queryCT = @"INSERT INTO CHI_TIET_PHIEU_TIEM (MaPhieu, MaLo, HinhThucTiem, MuiThuMay, NgayHen, NgayTiem) VALUES (@MaP, @Lo, N'Lẻ', 1, @Ngay, NULL)";
                                    SqlCommand cmdCT = new SqlCommand(queryCT, conn, transaction);
                                    cmdCT.Parameters.AddWithValue("@MaP", maPT);
                                    cmdCT.Parameters.AddWithValue("@Lo", maLo);
                                    cmdCT.Parameters.AddWithValue("@Ngay", nguoiTiem.NgayHen.Date);
                                    cmdCT.ExecuteNonQuery();
                                }
                                TaoHoaDonChoPhieuTiemLe(maPT, nguoiTiem.MaKH.Trim(), conn, transaction);
                                if (maPhieuTiemDaiDien == 0) maPhieuTiemDaiDien = maPT;
                            }

                            // A.2: Xử lý Gói (Giữ nguyên logic cũ)
                            foreach (var maGoi in dsGoiIds)
                            {
                                int maPhieuDKGoi = TaoPhieuDangKyGoi(maGoi, nguoiTiem.MaKH.Trim(), conn, transaction);
                                List<ChiTietPhacDoItem> phacDoList = LayPhacDoVaTimLo(maGoi, nguoiTiem.NgayHen, conn, transaction);
                                var nhomTheoNgay = phacDoList.GroupBy(x => x.NgayHenDuKien.Date).ToList();

                                foreach (var nhom in nhomTheoNgay)
                                {
                                    DateTime ngayHenDotNay = nhom.Key;
                                    string queryPT = @"INSERT INTO PHIEUTIEM (MaNguoiDK, MaPhieuDKGoi, Loai, MaCoSo, TongSoMui, TrangThai) VALUES (@Ma, @MaG, N'Gói', @CoSo, @Tong, N'Đang thực hiện'); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                                    SqlCommand cmdPT = new SqlCommand(queryPT, conn, transaction);
                                    cmdPT.Parameters.AddWithValue("@Ma", maNguoiDK);
                                    cmdPT.Parameters.AddWithValue("@MaG", maPhieuDKGoi);
                                    cmdPT.Parameters.AddWithValue("@CoSo", nguoiTiem.MaCoSo);
                                    cmdPT.Parameters.AddWithValue("@Tong", nhom.Count());
                                    int maPT = (int)cmdPT.ExecuteScalar();

                                    foreach (var item in nhom)
                                    {
                                        string queryCT = @"INSERT INTO CHI_TIET_PHIEU_TIEM (MaPhieu, MaLo, HinhThucTiem, MuiThuMay, NgayHen, NgayTiem) VALUES (@MaP, @Lo, N'Gói', @Mui, @Ngay, NULL)";
                                        SqlCommand cmdCT = new SqlCommand(queryCT, conn, transaction);
                                        cmdCT.Parameters.AddWithValue("@MaP", maPT);
                                        cmdCT.Parameters.AddWithValue("@Lo", item.MaLoTemp);
                                        cmdCT.Parameters.AddWithValue("@Mui", item.MuiThuMay);
                                        cmdCT.Parameters.AddWithValue("@Ngay", ngayHenDotNay);
                                        cmdCT.ExecuteNonQuery();
                                    }
                                    if (maPhieuTiemDaiDien == 0) maPhieuTiemDaiDien = maPT;
                                }
                            }
                        }
                        // === TRƯỜNG HỢP B: KHÔNG CHỌN GÌ (KHÁCH VÃNG LAI) ===
                        else
                        {
                            // 1. Tạo 1 Phiếu tiêm (Vỏ)
                            string queryPT_Rong = @"
                        INSERT INTO PHIEUTIEM (MaNguoiDK, Loai, MaCoSo, TongSoMui, TrangThai)
                        VALUES (@MaNguoiDK, N'Lẻ', @MaCoSo, 0, N'Đang thực hiện');
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            SqlCommand cmdPT = new SqlCommand(queryPT_Rong, conn, transaction);
                            cmdPT.Parameters.AddWithValue("@MaNguoiDK", maNguoiDK);
                            cmdPT.Parameters.AddWithValue("@MaCoSo", nguoiTiem.MaCoSo);
                            int maPhieuRong = (int)cmdPT.ExecuteScalar();

                            // 2. (MỚI - SỬA ĐỔI) Tạo 1 dòng chi tiết RỖNG (MaLo = NULL)
                            // Mục đích: Để lưu NgayHen, phục vụ Check-in và Dời lịch
                            string queryCT_Rong = @"
                        INSERT INTO CHI_TIET_PHIEU_TIEM (MaPhieu, MaLo, HinhThucTiem, MuiThuMay, NgayHen, TinhTrangSauTiem, NgayTiem)
                        VALUES (@MaPhieu, NULL, N'Lẻ', 1, @NgayHen, NULL, NULL)";

                            SqlCommand cmdCT = new SqlCommand(queryCT_Rong, conn, transaction);
                            cmdCT.Parameters.AddWithValue("@MaPhieu", maPhieuRong);
                            cmdCT.Parameters.AddWithValue("@NgayHen", nguoiTiem.NgayHen.Date); // Lưu ngày hẹn
                            cmdCT.ExecuteNonQuery();

                            if (maPhieuTiemDaiDien == 0) maPhieuTiemDaiDien = maPhieuRong;
                        }

                        // 3. HANGFIRE (Lên lịch nhắc) - Giữ nguyên
                        if (maPhieuTiemDaiDien > 0)
                        {
                            DateTime ngayHenGoc = nguoiTiem.NgayHen.Date;
                            DateTime thoiDiemGui = ngayHenGoc.AddDays(-7).AddHours(9);
                            if (thoiDiemGui < DateTime.Now) thoiDiemGui = ngayHenGoc.AddDays(-1).AddHours(9);
                            if (thoiDiemGui < DateTime.Now) thoiDiemGui = DateTime.Now.AddMinutes(2);

                            if (ngayHenGoc.AddDays(1) > DateTime.Now)
                            {
                                Hangfire.BackgroundJob.Schedule(
                                    () => new PhieuDangKyDB().NhacLichTiemTask(maPhieuTiemDaiDien),
                                    thoiDiemGui
                                );
                            }
                        }
                    }

                    transaction.Commit();
                    return maPhieuDK;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Lỗi khi tạo phiếu: " + ex.Message, ex);
                }
            }
        }

        public void NhacLichTiemTask(int maPhieuTiem)
        {
            string connectStrTask = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            try
            {
                EmailLichHenViewModel model = null;
                bool daGui = false;
                bool duDieuKienGui = false; // Biến kiểm tra điều kiện

                using (var conn = new SqlConnection(connectStrTask))
                {
                    conn.Open();
            
                    // 1. Kiểm tra cờ đã gửi chưa
                    string queryCheck = "SELECT DaGuiMailNhac FROM PHIEUTIEM WHERE MaPhieu = @MaPhieu";
                    SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
            
                    object result = cmdCheck.ExecuteScalar();
                    if (result != null && result != DBNull.Value) daGui = (bool)result;

                    if (daGui) return; // Đã gửi rồi thì thôi

                    // 2. (QUAN TRỌNG) KIỂM TRA TRẠNG THÁI THANH TOÁN (LẺ HOẶC GÓI)
                    // Logic: Phải "Đã thanh toán" mới được nhắc.
            
                    string queryCheckTT = @"
                        SELECT 
                            CASE 
                                -- Nếu là Lẻ: Check bảng HOADON (dựa trên MaPhieuTiem)
                                WHEN PT.Loai = N'Lẻ' AND EXISTS (
                                    SELECT 1 FROM HOADON H 
                                    WHERE H.MaPhieuTiem = PT.MaPhieu 
                                      AND H.TrangThaiThanhToan = N'Đã thanh toán'
                                ) THEN 1
                        
                                -- Nếu là Gói: Check bảng PHIEUDK_GOI (dựa trên MaPhieuDKGoi)
                                WHEN PT.Loai = N'Gói' AND PT.MaPhieuDKGoi IS NOT NULL AND EXISTS (
                                    SELECT 1 FROM PHIEUDK_GOI PDG 
                                    WHERE PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi 
                                      AND PDG.TrangThaiThanhToan = N'Đã thanh toán'
                                ) THEN 1
                        
                                -- Các trường hợp khác (chưa thanh toán hoặc lỗi) -> 0
                                ELSE 0 
                            END
                        FROM PHIEUTIEM PT
                        WHERE PT.MaPhieu = @MaPhieu";

                    SqlCommand cmdCheckTT = new SqlCommand(queryCheckTT, conn);
                    cmdCheckTT.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
            
                    object resultTT = cmdCheckTT.ExecuteScalar();
                    if (resultTT != null && Convert.ToInt32(resultTT) == 1)
                    {
                        duDieuKienGui = true;
                    }

                    if (!duDieuKienGui) 
                    {
                        // Log để biết tại sao không gửi (Debug)
                        // System.Diagnostics.Debug.WriteLine($"[HANGFIRE] MaPhieu {maPhieuTiem} chưa thanh toán -> Bỏ qua.");
                        return; 
                    }

                    // 3. Lấy dữ liệu chi tiết (Nếu đủ điều kiện)
                    model = GetThongTinNhacLich(maPhieuTiem, conn);
                } 

                // 4. Gửi Email & Cập nhật Cờ
                if (model != null && !string.IsNullOrEmpty(model.EmailKhachHang))
                {
                    EmailService emailService = new EmailService();
                    emailService.SendReminderEmail(model);

                    using (var conn = new SqlConnection(connectStrTask))
                    {
                        conn.Open();
                        string queryUpdate = "UPDATE PHIEUTIEM SET DaGuiMailNhac = 1 WHERE MaPhieu = @MaPhieu";
                        SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn);
                        cmdUpdate.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Ném lỗi để Hangfire biết job fail
                throw new Exception($"Lỗi Hangfire Task (MaPhieu {maPhieuTiem}): {ex.Message}");
            }
        }

        // === HÀM HELPER: LẤY DỮ LIỆU CHO EMAIL (TRẢ VỀ VIEWMODEL CỦA BẠN) ===
        // === (SỬA LẠI) HÀM HELPER: LẤY DỮ LIỆU CHO EMAIL ===
        private EmailLichHenViewModel GetThongTinNhacLich(int maPhieuTiem, SqlConnection conn)
        {
            EmailLichHenViewModel model = null;

            // 1. Lấy thông tin cơ bản + NgayHen từ bảng CHI TIẾT
            string queryInfo = @"
        SELECT 
            KH.HoTen AS TenKhachHang,
            KH.Email AS EmailKhachHang,
            
            -- (SỬA) Lấy ngày hẹn từ bảng chi tiết (Lấy dòng đầu tiên)
            (SELECT TOP 1 NgayHen FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = PT.MaPhieu) AS NgayHen,
            
            PT.Loai,
            PT.MaPhieuDKGoi,
            CS.TenCoSo,
            CS.DiaChi AS DiaChiCoSo
        FROM PHIEUTIEM PT
        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
        JOIN KHACHHANG KH ON NTDK.MaKH = KH.MaKH
        JOIN COSOTIEM CS ON PT.MaCoSo = CS.MaCoSo
        WHERE PT.MaPhieu = @MaPhieu";

            SqlCommand cmd = new SqlCommand(queryInfo, conn);
            cmd.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);

            string loaiPhieu = "";
            int? maPhieuDKGoi = null;

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    model = new EmailLichHenViewModel
                    {
                        TenKhachHang = dr["TenKhachHang"].ToString(),
                        EmailKhachHang = dr["EmailKhachHang"].ToString(),

                        // (SỬA) Đọc NgayHen (Check null cho an toàn)
                        NgayHen = dr["NgayHen"] != DBNull.Value ? Convert.ToDateTime(dr["NgayHen"]) : DateTime.MinValue,

                        TenCoSo = dr["TenCoSo"].ToString(),
                        DiaChiCoSo = dr["DiaChiCoSo"].ToString()
                    };
                    loaiPhieu = dr["Loai"].ToString();
                    maPhieuDKGoi = dr["MaPhieuDKGoi"] != DBNull.Value ? (int?)dr["MaPhieuDKGoi"] : null;
                }
            }

            if (model == null) return null;

            // 2. Lấy tên Vắc xin/Gói (để hiển thị trong mail)
            if (loaiPhieu == "Lẻ")
            {
                // Lấy từ CHI_TIET_PHIEU_TIEM
                string queryLe = @"
            SELECT V.TenVacXin
            FROM CHI_TIET_PHIEU_TIEM CTPT
            JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo 
            JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
            WHERE CTPT.MaPhieu = @MaPhieu";

                SqlCommand cmdLe = new SqlCommand(queryLe, conn);
                cmdLe.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
                using (SqlDataReader dr = cmdLe.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        model.VaccineList.Add(dr["TenVacXin"].ToString());
                    }
                }
            }
            else if (loaiPhieu == "Gói" && maPhieuDKGoi.HasValue)
            {
                // Lấy tên Gói
                string queryGoi = @"
            SELECT G.TenGoi
            FROM PHIEUDK_GOI PDG
            JOIN GOI_VACCINE G ON PDG.MaGoi = G.MaGoi
            WHERE PDG.MaPhieuDKGoi = @MaDKGoi";

                SqlCommand cmdGoi = new SqlCommand(queryGoi, conn);
                cmdGoi.Parameters.AddWithValue("@MaDKGoi", maPhieuDKGoi);
                object tenGoi = cmdGoi.ExecuteScalar();
                if (tenGoi != null)
                {
                    model.VaccineList.Add("Gói: " + tenGoi.ToString());
                }
            }

            return model;
        }

        public decimal GetTongTienChoPhieuDangKy(int maPhieuDK)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                string query = @"
            DECLARE @TongTienLe DECIMAL(18,2) = 0;
            DECLARE @TongTienGoi DECIMAL(18,2) = 0;

            -- 1. Tính tiền Vắc xin Lẻ (Dựa trên HOADON 'Chưa thanh toán')
            SELECT @TongTienLe = ISNULL(SUM(H.TongTien), 0)
            FROM HOADON H
            JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
            JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
            WHERE NTDK.MaPhieuDK = @MaPhieuDK 
              AND PT.Loai = N'Lẻ' 
              AND H.TrangThaiThanhToan = N'Chưa thanh toán';

            -- 2. Tính tiền Gói (Dựa trên PHIEUDK_GOI 'Chưa thanh toán')
            -- QUAN TRỌNG: Dùng DISTINCT để tránh cộng trùng khi gói có nhiều mũi tiêm
            SELECT @TongTienGoi = ISNULL(SUM(T.ThanhTien), 0)
            FROM (
                SELECT DISTINCT PDG.MaPhieuDKGoi, PDG.ThanhTien
                FROM PHIEUDK_GOI PDG
                JOIN PHIEUTIEM PT ON PDG.MaPhieuDKGoi = PT.MaPhieuDKGoi
                JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                WHERE NTDK.MaPhieuDK = @MaPhieuDK 
                  AND PT.Loai = N'Gói' 
                  AND PDG.TrangThaiThanhToan = N'Chưa thanh toán'
            ) AS T;

            -- 3. Trả về tổng
            SELECT @TongTienLe + @TongTienGoi;
        ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToDecimal(result);
                }
                return 0;
            }
        }

        //public bool XacNhanThanhToanVaTruKho_PhieuDK(int maPhieuDK)
        //{
        //    using (SqlConnection conn = new SqlConnection(connectStr))
        //    {
        //        conn.Open();
        //        SqlTransaction transaction = conn.BeginTransaction();
        //        try
        //        {
        //            // Lấy tất cả PhieuTiem (cả Lẻ và Gói) thuộc PhieuDangKy này
        //            string queryGetPhieuTiem = @"
        //        SELECT PT.MaPhieu, PT.Loai, PT.MaPhieuDKGoi, PT.MaCoSo
        //        FROM PHIEUTIEM PT
        //        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
        //        WHERE NTDK.MaPhieuDK = @MaPhieuDK";

        //            SqlCommand cmdGetPT = new SqlCommand(queryGetPhieuTiem, conn, transaction);
        //            cmdGetPT.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

        //            var phieuTiemList = new List<(int MaPhieu, string Loai, int? MaPhieuDKGoi, int MaCoSo)>();
        //            using (SqlDataReader dr = cmdGetPT.ExecuteReader())
        //            {
        //                while (dr.Read())
        //                {
        //                    phieuTiemList.Add((
        //                        Convert.ToInt32(dr["MaPhieu"]),
        //                        dr["Loai"].ToString(),
        //                        dr["MaPhieuDKGoi"] != DBNull.Value ? (int?)dr["MaPhieuDKGoi"] : null,
        //                        Convert.ToInt32(dr["MaCoSo"])
        //                    ));
        //                }
        //            }

        //            if (!phieuTiemList.Any())
        //            {
        //                throw new Exception("Không tìm thấy phiếu tiêm nào thuộc phiếu đăng ký này.");
        //            }

        //            // Lặp qua từng phiếu tiêm để cập nhật hóa đơn VÀ trừ kho
        //            foreach (var pt in phieuTiemList)
        //            {
        //                // 1. CẬP NHẬT HÓA ĐƠN/GÓI
        //                if (pt.Loai == "Lẻ")
        //                {
        //                    string queryUpdateHD = @"
        //                UPDATE HOADON SET TrangThaiThanhToan = N'Đã thanh toán', NgayThanhToan = GETDATE()
        //                WHERE MaPhieuTiem = @MaPhieu AND TrangThaiThanhToan = N'Chưa thanh toán'";
        //                    SqlCommand cmdUpdateHD = new SqlCommand(queryUpdateHD, conn, transaction);
        //                    cmdUpdateHD.Parameters.AddWithValue("@MaPhieu", pt.MaPhieu);
        //                    cmdUpdateHD.ExecuteNonQuery();
        //                }
        //                else if (pt.Loai == "Gói" && pt.MaPhieuDKGoi.HasValue)
        //                {
        //                    string queryUpdateGoi = @"
        //                UPDATE PHIEUDK_GOI SET NgayThanhToan = GETDATE()
        //                WHERE MaPhieuDKGoi = @MaPhieuDKGoi AND NgayThanhToan IS NULL";
        //                    SqlCommand cmdUpdateGoi = new SqlCommand(queryUpdateGoi, conn, transaction);
        //                    cmdUpdateGoi.Parameters.AddWithValue("@MaPhieuDKGoi", pt.MaPhieuDKGoi.Value);
        //                    cmdUpdateGoi.ExecuteNonQuery();
        //                }

        //                // 2. TRỪ KHO (BƯỚC QUAN TRỌNG)
        //                string queryGetMaLo = "SELECT MaLo FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = @MaPhieu";
        //                SqlCommand cmdGetMaLo = new SqlCommand(queryGetMaLo, conn, transaction);
        //                cmdGetMaLo.Parameters.AddWithValue("@MaPhieu", pt.MaPhieu);

        //                var maLoList = new List<string>();
        //                using (SqlDataReader drLo = cmdGetMaLo.ExecuteReader())
        //                {
        //                    while (drLo.Read()) { maLoList.Add(drLo["MaLo"].ToString()); }
        //                }

        //                foreach (var maLo in maLoList)
        //                {
        //                    string queryUpdateKho = @"
        //                UPDATE TONKHO_COSO 
        //                SET SoLuongHienTai = SoLuongHienTai - 1 
        //                WHERE MaCoSo = @MaCoSo AND MaLo = @MaLo AND SoLuongHienTai > 0";
        //                    SqlCommand cmdUpdateKho = new SqlCommand(queryUpdateKho, conn, transaction);
        //                    cmdUpdateKho.Parameters.AddWithValue("@MaCoSo", pt.MaCoSo);
        //                    cmdUpdateKho.Parameters.AddWithValue("@MaLo", maLo);
        //                    cmdUpdateKho.ExecuteNonQuery();
        //                }
        //            }

        //            transaction.Commit();
        //            return true;
        //        }
        //        catch (Exception)
        //        {
        //            transaction.Rollback();
        //            throw;
        //        }
        //    }
        //}
        public bool XacNhanThanhToanVaTruKho_PhieuDK(int maPhieuDK, string hinhThucThanhToan)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Lấy tất cả PhieuTiem của phiếu đăng ký
                    string queryGetPhieuTiem = @"
        SELECT PT.MaPhieu, PT.Loai, PT.MaPhieuDKGoi, PT.MaCoSo
        FROM PHIEUTIEM PT
        JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
        WHERE NTDK.MaPhieuDK = @MaPhieuDK";

                    SqlCommand cmdGetPT = new SqlCommand(queryGetPhieuTiem, conn, transaction);
                    cmdGetPT.Parameters.AddWithValue("@MaPhieuDK", maPhieuDK);

                    var phieuTiemList = new List<(int MaPhieu, string Loai, int? MaPhieuDKGoi, int MaCoSo)>();
                    using (SqlDataReader dr = cmdGetPT.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            phieuTiemList.Add((
                                Convert.ToInt32(dr["MaPhieu"]),
                                dr["Loai"].ToString(),
                                dr["MaPhieuDKGoi"] != DBNull.Value ? (int?)dr["MaPhieuDKGoi"] : null,
                                Convert.ToInt32(dr["MaCoSo"])
                            ));
                        }
                    }

                    if (!phieuTiemList.Any())
                    {
                        throw new Exception("Không tìm thấy phiếu tiêm nào thuộc phiếu đăng ký này.");
                    }

                    // Lặp từng phiếu tiêm để update hóa đơn + trừ kho
                    foreach (var pt in phieuTiemList)
                    {
                        // 1. Cập nhật hóa đơn hoặc phiếu gói
                        if (pt.Loai == "Lẻ")
                        {
                            string queryUpdateHD = @"
                UPDATE HOADON 
                SET TrangThaiThanhToan = N'Đã thanh toán', 
                    NgayThanhToan = GETDATE(),
                    HinhThucThanhToan = @HinhThuc
                WHERE MaPhieuTiem = @MaPhieu AND TrangThaiThanhToan = N'Chưa thanh toán'";

                            SqlCommand cmdUpdateHD = new SqlCommand(queryUpdateHD, conn, transaction);
                            cmdUpdateHD.Parameters.AddWithValue("@MaPhieu", pt.MaPhieu);
                            cmdUpdateHD.Parameters.AddWithValue("@HinhThuc", hinhThucThanhToan);
                            cmdUpdateHD.ExecuteNonQuery();
                        }
                        else if (pt.Loai == "Gói" && pt.MaPhieuDKGoi.HasValue)
                        {
                            string queryUpdateGoi = @"
                UPDATE PHIEUDK_GOI 
                SET NgayThanhToan = GETDATE()
                WHERE MaPhieuDKGoi = @MaPhieuDKGoi AND NgayThanhToan IS NULL";

                            SqlCommand cmdUpdateGoi = new SqlCommand(queryUpdateGoi, conn, transaction);
                            cmdUpdateGoi.Parameters.AddWithValue("@MaPhieuDKGoi", pt.MaPhieuDKGoi.Value);
                            cmdUpdateGoi.ExecuteNonQuery();
                        }

                        // 2. Trừ kho theo từng lô
                        string queryGetMaLo = "SELECT MaLo FROM CHI_TIET_PHIEU_TIEM WHERE MaPhieu = @MaPhieu";
                        SqlCommand cmdGetMaLo = new SqlCommand(queryGetMaLo, conn, transaction);
                        cmdGetMaLo.Parameters.AddWithValue("@MaPhieu", pt.MaPhieu);

                        var maLoList = new List<string>();
                        using (SqlDataReader drLo = cmdGetMaLo.ExecuteReader())
                        {
                            while (drLo.Read())
                                maLoList.Add(drLo["MaLo"].ToString());
                        }

                        foreach (var maLo in maLoList)
                        {
                            string queryUpdateKho = @"
                UPDATE TONKHO_COSO 
                SET SoLuongHienTai = SoLuongHienTai - 1 
                WHERE MaCoSo = @MaCoSo AND MaLo = @MaLo AND SoLuongHienTai > 0";

                            SqlCommand cmdUpdateKho = new SqlCommand(queryUpdateKho, conn, transaction);
                            cmdUpdateKho.Parameters.AddWithValue("@MaCoSo", pt.MaCoSo);
                            cmdUpdateKho.Parameters.AddWithValue("@MaLo", maLo);
                            cmdUpdateKho.ExecuteNonQuery();
                        }
                    }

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
        // === HÀM PRIVATE HELPER (Nội bộ vùng này) ===

        private List<ChiTietGoiVaccineItem> GetChiTietGoiTiem(int maGoi, SqlConnection conn, SqlTransaction tran)
        {
            var dsItems = new List<ChiTietGoiVaccineItem>();

            // Lấy danh sách vắc xin
            string query = @"
        SELECT CT.MaVaccine, V.TenVacXin, CT.SoLuong
        FROM CHITIET_GOIVACCINE CT
        JOIN VACCINE V ON CT.MaVaccine = V.MaVaccine
        WHERE CT.MaGoi = @MaGoi";

            SqlCommand cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@MaGoi", maGoi);

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    dsItems.Add(new ChiTietGoiVaccineItem
                    {
                        VaccineInfo = new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString()
                        },
                        SoLuong = Convert.ToInt32(dr["SoLuong"]),
                        MaLoTemp = null
                    });
                }
            }

            // Tìm lô cho từng vắc xin
            foreach (var item in dsItems)
            {
                // Tìm MaLo còn hạn, còn hàng
                string queryTimLo = @"
            SELECT TOP 1 LV.MaLo 
            FROM LO_VACCINE LV
            JOIN TONKHO_COSO TK ON LV.MaLo = TK.MaLo
            WHERE LV.MaVaccine = @MaVaccine 
              AND LV.HanSuDung > GETDATE() 
              AND TK.SoLuongHienTai > 0
            ORDER BY LV.HanSuDung ASC";

                SqlCommand cmdTimLo = new SqlCommand(queryTimLo, conn, tran);
                cmdTimLo.Parameters.AddWithValue("@MaVaccine", item.VaccineInfo.MaVaccine);

                object result = cmdTimLo.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    item.MaLoTemp = result.ToString();
                }
                else
                {
                    throw new Exception($"Vắc xin '{item.VaccineInfo.TenVacXin}' trong gói đã hết hàng.");
                }
            }

            return dsItems;
        }

        private void TaoHoaDonChoPhieuTiemLe(int maPhieuTiem, string maKH, SqlConnection conn, SqlTransaction transaction)
        {
            // Tạo Hóa đơn cha
            string queryHD = @"
        INSERT INTO HOADON (MaKH, MaPhieuTiem, NgayThanhToan, TrangThaiThanhToan)
        VALUES (@MaKH, @MaPhieuTiem, NULL, N'Chưa thanh toán');
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlCommand cmdHD = new SqlCommand(queryHD, conn, transaction);
            cmdHD.Parameters.AddWithValue("@MaKH", maKH);
            cmdHD.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);
            int maHD = (int)cmdHD.ExecuteScalar();

            // Lấy giá tiền từ CHI_TIET_PHIEU_TIEM (vì đã insert ở trên rồi)
            string queryGetCTs = @"
        SELECT CTPT.MaChiTietPhieuTiem, V.Gia
        FROM CHI_TIET_PHIEU_TIEM CTPT
        JOIN LO_VACCINE LV ON CTPT.MaLo = LV.MaLo
        JOIN VACCINE V ON LV.MaVaccine = V.MaVaccine
        WHERE CTPT.MaPhieu = @MaPhieuTiem";

            SqlCommand cmdGetCTs = new SqlCommand(queryGetCTs, conn, transaction);
            cmdGetCTs.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);

            decimal tongTien = 0;
            var listCTs = new List<(int MaCTPT, decimal DonGia)>();

            using (SqlDataReader dr = cmdGetCTs.ExecuteReader())
            {
                while (dr.Read())
                {
                    decimal gia = Convert.ToDecimal(dr["Gia"]);
                    listCTs.Add((Convert.ToInt32(dr["MaChiTietPhieuTiem"]), gia));
                    tongTien += gia;
                }
            }

            // Insert CT_HOADON
            foreach (var ct in listCTs)
            {
                string queryCTHD = @"
            INSERT INTO CT_HOADON (MaHD, MaChiTietPhieuTiem, DonGia, ThanhTien)
            VALUES (@MaHD, @MaChiTietPhieuTiem, @DonGia, @ThanhTien)";

                SqlCommand cmdCTHD = new SqlCommand(queryCTHD, conn, transaction);
                cmdCTHD.Parameters.AddWithValue("@MaHD", maHD);
                cmdCTHD.Parameters.AddWithValue("@MaChiTietPhieuTiem", ct.MaCTPT);
                cmdCTHD.Parameters.AddWithValue("@DonGia", ct.DonGia);
                cmdCTHD.Parameters.AddWithValue("@ThanhTien", ct.DonGia);
                cmdCTHD.ExecuteNonQuery();
            }

            // Update Tổng tiền
            string queryUpdateHD = @"UPDATE HOADON SET TongTien = @TongTien WHERE MaHD = @MaHD";
            SqlCommand cmdUpdateHD = new SqlCommand(queryUpdateHD, conn, transaction);
            cmdUpdateHD.Parameters.AddWithValue("@TongTien", tongTien);
            cmdUpdateHD.Parameters.AddWithValue("@MaHD", maHD);
            cmdUpdateHD.ExecuteNonQuery();
        }

        private int TaoPhieuDangKyGoi(int maGoi, string maKH, SqlConnection conn, SqlTransaction transaction)
        {
            // 1. Lấy giá của gói
            SqlCommand cmdGetGia = new SqlCommand("SELECT Gia FROM GOI_VACCINE WHERE MaGoi = @MaGoi", conn, transaction);
            cmdGetGia.Parameters.AddWithValue("@MaGoi", maGoi);
            decimal giaGoi = (decimal)cmdGetGia.ExecuteScalar();

            // 2. Tạo Phiếu ĐK Gói (Hóa đơn Gói)
            string queryDKGoi = @"
        INSERT INTO PHIEUDK_GOI (MaGoi, MaKH, TinhTrang, DonGia, ThanhTien, NgayThanhToan)
        VALUES (@MaGoi, @MaKH, N'Chưa hoàn thành', @Gia, @Gia, NULL);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlCommand cmdDKGoi = new SqlCommand(queryDKGoi, conn, transaction);
            cmdDKGoi.Parameters.AddWithValue("@MaGoi", maGoi);
            cmdDKGoi.Parameters.AddWithValue("@MaKH", maKH);
            cmdDKGoi.Parameters.AddWithValue("@Gia", giaGoi);

            return (int)cmdDKGoi.ExecuteScalar();
        }

        private (bool DaThanhToan, string MaHienThi) CheckThanhToanNoiBo(string loaiPhieu, int maPhieuTiem, int? maPhieuDKGoi, SqlConnection conn, SqlTransaction trans)
        {
            if (loaiPhieu == "Lẻ")
            {
                return CheckThanhToanNoiBo_Le(maPhieuTiem, conn, trans);
            }
            else if (loaiPhieu == "Gói" && maPhieuDKGoi.HasValue)
            {
                return CheckThanhToanNoiBo_Goi(maPhieuDKGoi.Value, conn, trans);
            }
            return (false, "N/A");
        }

        private (bool DaThanhToan, string MaHienThi) CheckThanhToanNoiBo_Le(int maPhieuTiem, SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand("SELECT MaHD, TrangThaiThanhToan FROM HOADON WHERE MaPhieuTiem = @MaPhieuTiem", conn, trans);
            cmd.Parameters.AddWithValue("@MaPhieuTiem", maPhieuTiem);
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    bool daTT = dr["TrangThaiThanhToan"].ToString() == "Đã thanh toán";
                    string maHD = "HĐ-" + dr["MaHD"].ToString();
                    return (daTT, maHD);
                }
            }
            return (false, "N/A");
        }

        private (bool DaThanhToan, string MaHienThi) CheckThanhToanNoiBo_Goi(int maPhieuDKGoi, SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand("SELECT NgayThanhToan FROM PHIEUDK_GOI WHERE MaPhieuDKGoi = @MaPhieuDKGoi", conn, trans);
            cmd.Parameters.AddWithValue("@MaPhieuDKGoi", maPhieuDKGoi);
            var result = cmd.ExecuteScalar();
            bool daTT = (result != null && result != DBNull.Value);
            string maHD = "GÓI-" + maPhieuDKGoi.ToString();
            return (daTT, maHD);
        }

        #endregion


        // Hàm Helper để chia thuốc vào các đợt
        private Dictionary<int, List<ChiTietGoiVaccineItem>> PhanBoVaccineVaoCacDot(List<ChiTietGoiVaccineItem> vaccinesInGoi)
        {
            // Key: Số thứ tự đợt (0, 1, 2...), Value: Danh sách vắc xin cần tiêm trong đợt đó
            var lichTiem = new Dictionary<int, List<ChiTietGoiVaccineItem>>();

            // Tìm số lượng mũi lớn nhất trong gói (Ví dụ gói có vắc xin cần tiêm tới 3 mũi -> Max = 3 đợt)
            int maxMui = vaccinesInGoi.Max(v => v.SoLuong);

            for (int i = 0; i < maxMui; i++)
            {
                lichTiem[i] = new List<ChiTietGoiVaccineItem>();

                foreach (var vac in vaccinesInGoi)
                {
                    // Nếu vắc xin này cần tiêm > i mũi (VD: cần 3 mũi, hiện tại là đợt 0 -> Có tiêm)
                    if (vac.SoLuong > i)
                    {
                        // Tạo bản sao object để dùng cho đợt này (quan trọng)
                        var itemChoDotnay = new ChiTietGoiVaccineItem
                        {
                            VaccineInfo = vac.VaccineInfo,
                            SoLuong = 1, // Mỗi đợt chỉ tiêm 1 mũi của loại này
                            MaLoTemp = vac.MaLoTemp
                        };
                        lichTiem[i].Add(itemChoDotnay);
                    }
                }
            }
            return lichTiem;
        }

        public bool UpdateNgayHen(int maPhieuTiem, DateTime ngayMoi, string lyDo)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                // Cập nhật bảng CHI_TIET_PHIEU_TIEM (nơi chứa NgayHen)
                // Cập nhật luôn GhiChu nếu cần
                string query = @"
            UPDATE CHI_TIET_PHIEU_TIEM 
            SET NgayHen = @NgayMoi,
                GhiChu = ISNULL(GhiChu, '') + N' [Dời lịch: ' + @LyDo + N']'
            WHERE MaPhieu = @MaPhieu";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NgayMoi", ngayMoi);
                cmd.Parameters.AddWithValue("@MaPhieu", maPhieuTiem);
                cmd.Parameters.AddWithValue("@LyDo", lyDo ?? "Không có lý do");

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        // Trong file: DBContext/KhachHangDB.cs


        public bool HuyLichHen(int maPhieu, string maKH, string lyDo)
        {
            using (SqlConnection conn = new SqlConnection(connectStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. LẤY THÔNG TIN CƠ BẢN
                    string getInfoSql = @"
                SELECT PT.Loai, PT.MaPhieuDKGoi, PT.TrangThai 
                FROM PHIEUTIEM PT
                JOIN NGUOI_TIEM_DK NTDK ON PT.MaNguoiDK = NTDK.MaNguoiDK
                JOIN PHIEUDANGKY PDK ON NTDK.MaPhieuDK = PDK.MaPhieuDK
                WHERE PT.MaPhieu = @MaPhieu 
                  AND (PDK.MaKHDK = @MaKH OR NTDK.MaKH = @MaKH)";

                    SqlCommand cmdGet = new SqlCommand(getInfoSql, conn, transaction);
                    cmdGet.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdGet.Parameters.AddWithValue("@MaKH", maKH);

                    string loaiPhieu = "";
                    int? maPhieuDKGoi = null;
                    string trangThaiHienTai = "";

                    using (var dr = cmdGet.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            loaiPhieu = dr["Loai"].ToString();
                            if (dr["MaPhieuDKGoi"] != DBNull.Value) maPhieuDKGoi = Convert.ToInt32(dr["MaPhieuDKGoi"]);
                            trangThaiHienTai = dr["TrangThai"].ToString();
                        }
                        else throw new Exception("Không tìm thấy phiếu hoặc không có quyền.");
                    }

                    // Check trạng thái cơ bản
                    if (trangThaiHienTai == "Hoàn thành" || trangThaiHienTai == "Đã hủy")
                        throw new Exception("Phiếu này không thể hủy.");

                    // 2. KIỂM TRA ĐÃ THANH TOÁN CHƯA? (QUAN TRỌNG)
                    bool daThanhToan = false;

                    if (loaiPhieu == "Lẻ")
                    {
                        // Check Hóa đơn lẻ
                        string checkBill = "SELECT COUNT(*) FROM HOADON WHERE MaPhieuTiem = @P AND TrangThaiThanhToan = N'Đã thanh toán'";
                        SqlCommand cmdBill = new SqlCommand(checkBill, conn, transaction);
                        cmdBill.Parameters.AddWithValue("@P", maPhieu);
                        daThanhToan = (int)cmdBill.ExecuteScalar() > 0;
                    }
                    else if (maPhieuDKGoi.HasValue) // Gói
                    {
                        // Check Hóa đơn Gói
                        string checkGoi = "SELECT COUNT(*) FROM PHIEUDK_GOI WHERE MaPhieuDKGoi = @G AND TrangThaiThanhToan = N'Đã thanh toán'";
                        SqlCommand cmdGoi = new SqlCommand(checkGoi, conn, transaction);
                        cmdGoi.Parameters.AddWithValue("@G", maPhieuDKGoi);
                        daThanhToan = (int)cmdGoi.ExecuteScalar() > 0;
                    }

                    // === LOGIC CHẶN HỦY NẾU ĐÃ THANH TOÁN ===
                    if (daThanhToan)
                    {
                        throw new Exception("Lịch hẹn này ĐÃ THANH TOÁN nên không thể hủy trực tuyến. Vui lòng liên hệ trung tâm để được hỗ trợ hoàn tiền/bảo lưu.");
                    }


                    // 3. THỰC HIỆN HỦY (CHỈ CẬP NHẬT TRẠNG THÁI, KHÔNG ĐỤNG KHO)

                    // Xác định danh sách cần hủy
                    List<int> listIdHuy = new List<int> { maPhieu };

                    // Nếu là GÓI CHƯA THANH TOÁN -> Hủy luôn cả dây (tất cả các mũi chưa tiêm của gói đó)
                    if (loaiPhieu == "Gói" && maPhieuDKGoi.HasValue)
                    {
                        listIdHuy.Clear();
                        string getAllSql = "SELECT MaPhieu FROM PHIEUTIEM WHERE MaPhieuDKGoi = @G AND TrangThai != N'Hoàn thành'";
                        SqlCommand cmdAll = new SqlCommand(getAllSql, conn, transaction);
                        cmdAll.Parameters.AddWithValue("@G", maPhieuDKGoi);
                        using (var dr = cmdAll.ExecuteReader())
                        {
                            while (dr.Read()) listIdHuy.Add((int)dr["MaPhieu"]);
                        }
                    }

                    // Update Status
                    foreach (int id in listIdHuy)
                    {
                        string updateSql = @"
                    UPDATE PHIEUTIEM SET TrangThai = N'Đã hủy' WHERE MaPhieu = @P;
                    UPDATE CHI_TIET_PHIEU_TIEM SET GhiChu = ISNULL(GhiChu, '') + N' [Khách hủy (Chưa TT): ' + @L + N']' WHERE MaPhieu = @P;";

                        SqlCommand cmdUp = new SqlCommand(updateSql, conn, transaction);
                        cmdUp.Parameters.AddWithValue("@P", id);
                        cmdUp.Parameters.AddWithValue("@L", lyDo ?? "");
                        cmdUp.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(ex.Message);
                }
            }
        }
        public PhieuDangKyChiTietModel GetPhieuDangKyChiTiet(int id)
        {
            PhieuDangKyChiTietModel result = null;
            // Gọi đúng tên "dbcs" bạn đã khai báo trong Web.config
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
            {
                // Truy vấn JOIN các bảng dựa trên schema của bạn
                string sql = @"
            SELECT TOP 1
                p.MaPhieuDK,
                kh.HoTen AS TenKH,
                ISNULL(cs.TenCoSo, N'Chưa xác định') AS CoSo,
                p.NgayDangKy AS NgayGio,
                ISNULL(hd.TongTien, 0) AS TongTien,
                p.TrangThai
            FROM PHIEUDANGKY p
            INNER JOIN KHACHHANG kh ON p.MaKHDK = kh.MaKH
            LEFT JOIN NGUOI_TIEM_DK ntdk ON p.MaPhieuDK = ntdk.MaPhieuDK
            LEFT JOIN PHIEUTIEM pt ON ntdk.MaNguoiDK = pt.MaNguoiDK
            LEFT JOIN COSOTIEM cs ON pt.MaCoSo = cs.MaCoSo
            LEFT JOIN HOADON hd ON pt.MaPhieu = hd.MaPhieuTiem
            WHERE p.MaPhieuDK = @id";

                var cmd = new System.Data.SqlClient.SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        result = new PhieuDangKyChiTietModel
                        {
                            MaPhieuDK = (int)rdr["MaPhieuDK"],
                            TenKH = rdr["TenKH"].ToString(),
                            CoSo = rdr["CoSo"].ToString(),
                            NgayGio = (DateTime)rdr["NgayGio"],
                            TongTien = (decimal)rdr["TongTien"],
                            TrangThai = rdr["TrangThai"].ToString()
                        };
                    }
                }
            }
            return result;
        }
    }
}