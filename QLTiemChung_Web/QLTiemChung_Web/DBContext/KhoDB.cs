using QLTiemChung_Web.Models;
using QLTiemChung_Web.Models.Kho;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;


namespace QLTiemChung_Web.DBContext
{
    public class KhoDB
    {
        private string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        private int MapTrangThaiNhapToInt(object dbValue)
        {
            if (dbValue == null || dbValue == DBNull.Value) return 0;

            var s = dbValue.ToString().Trim();
            if (s == "Đã duyệt") return 1;
            if (s == "Từ chối") return 2;
            // mặc định (Chờ duyệt, rỗng, giá trị lạ...)
            return 0;
        }
        private int MapTrangThaiXuatToInt(object dbValue)
        {
            if (dbValue == null || dbValue == DBNull.Value)
                return 0;

            var val = dbValue.ToString().Trim();

            if (string.Equals(val, "Đã duyệt", StringComparison.OrdinalIgnoreCase))
                return 1;

            if (string.Equals(val, "Từ chối", StringComparison.OrdinalIgnoreCase))
                return 2;

            // còn lại coi là "Chờ duyệt"
            return 0;
        }
        // ================== TÌM KIẾM & QUẢN LÝ LÔ VACCINE ==================

        // Tìm kiếm lô vaccine theo keyword + filter
        public List<LoVaccine> SearchLo(string keyword, string tinhTrang, DateTime? hanTu, DateTime? hanDen)
        {
            var list = new List<LoVaccine>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand())
            {
                cmd.Connection = conn;

                cmd.CommandText = @"
SELECT
    L.MaLo,
    L.MaVaccine,
    V.TenVacXin,
    LVC.TenLoaiVaccine,
    L.TinhTrang,
    L.HanSuDung,
    L.SoLuongNhap,
    L.DaSuDung,
    L.DonGia
FROM LO_VACCINE L
JOIN VACCINE V ON L.MaVaccine = V.MaVaccine
LEFT JOIN LOAI_VACCINE LVC ON V.MaLoaiVaccine = LVC.MaLoaiVaccine
WHERE 1=1
";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    cmd.CommandText += @"
 AND (
        L.MaLo LIKE @kw
     OR V.TenVacXin LIKE @kw
     OR V.MoTa LIKE @kw
     OR LVC.TenLoaiVaccine LIKE @kw
 )";
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword.Trim() + "%");
                }

                if (!string.IsNullOrWhiteSpace(tinhTrang))
                {
                    cmd.CommandText += " AND L.TinhTrang = @tinhtrang";
                    cmd.Parameters.AddWithValue("@tinhtrang", tinhTrang);
                }

                if (hanTu.HasValue)
                {
                    cmd.CommandText += " AND L.HanSuDung >= @hanTu";
                    cmd.Parameters.AddWithValue("@hanTu", hanTu.Value.Date);
                }

                if (hanDen.HasValue)
                {
                    cmd.CommandText += " AND L.HanSuDung <= @hanDen";
                    cmd.Parameters.AddWithValue("@hanDen", hanDen.Value.Date);
                }

                cmd.CommandText += " ORDER BY L.HanSuDung ASC";

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoVaccine
                        {
                            MaLo = dr["MaLo"].ToString(),
                            MaVaccine = dr["MaVaccine"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString(),
                            TenLoaiVaccine = dr["TenLoaiVaccine"] == DBNull.Value ? "" : dr["TenLoaiVaccine"].ToString(),
                            TinhTrang = dr["TinhTrang"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            SoLuongNhap = Convert.ToInt32(dr["SoLuongNhap"]),
                            DaSuDung = Convert.ToInt32(dr["DaSuDung"]),
                            DonGia = Convert.ToDecimal(dr["DonGia"])
                        });
                    }
                }
            }

            return list;
        }

        // CRUD LO_VACCINE (tạo lô = nhập từ nhà sản xuất )
        public void InsertLo(LoVaccine lo)
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
INSERT INTO LO_VACCINE (MaLo, MaVaccine, TinhTrang, HanSuDung, SoLuongNhap, DaSuDung, DonGia)
VALUES (@MaLo, @MaVaccine, @TinhTrang, @HanSuDung, @SoLuongNhap, 0, @DonGia);", conn))
            {
                cmd.Parameters.AddWithValue("@MaLo", lo.MaLo);
                cmd.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                cmd.Parameters.AddWithValue("@TinhTrang", lo.TinhTrang);
                cmd.Parameters.AddWithValue("@HanSuDung", lo.HanSuDung);
                cmd.Parameters.AddWithValue("@SoLuongNhap", lo.SoLuongNhap);
                cmd.Parameters.AddWithValue("@DonGia", lo.DonGia);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public LoVaccine GetLoById(string maLo)
        {
            if (string.IsNullOrWhiteSpace(maLo)) return null;

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
SELECT 
    L.MaLo,
    L.MaVaccine,
    L.TinhTrang,
    L.HanSuDung,
    L.SoLuongNhap,
    L.DaSuDung,
    L.DonGia,
    V.TenVacXin,
    LV.TenLoaiVaccine,
    V.MoTa
FROM LO_VACCINE L
INNER JOIN VACCINE V ON L.MaVaccine = V.MaVaccine
LEFT JOIN LOAI_VACCINE LV ON V.MaLoaiVaccine = LV.MaLoaiVaccine
WHERE L.MaLo = @MaLo;", conn))
            {
                cmd.Parameters.AddWithValue("@MaLo", maLo.Trim());

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new LoVaccine
                        {
                            MaLo = dr["MaLo"].ToString(),
                            MaVaccine = dr["MaVaccine"].ToString(),
                            TinhTrang = dr["TinhTrang"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            SoLuongNhap = Convert.ToInt32(dr["SoLuongNhap"]),
                            DaSuDung = Convert.ToInt32(dr["DaSuDung"]),
                            DonGia = dr["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["DonGia"]),
                            TenVacXin = dr["TenVacXin"].ToString(),
                            TenLoaiVaccine = dr["TenLoaiVaccine"] == DBNull.Value ? null : dr["TenLoaiVaccine"].ToString(),
                            MoTa = dr["MoTa"] == DBNull.Value ? null : dr["MoTa"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        // Sinh mã lô mới
        public string GenerateMaLo()
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand("SELECT TOP 1 MaLo FROM LO_VACCINE ORDER BY MaLo DESC", conn))
            {
                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return "LO001";   // lô đầu tiên

                string lastMa = result.ToString();  // ví dụ: LO017
                int number = int.Parse(lastMa.Substring(2)); // tách "017" -> 17
                number++;

                return "LO" + number.ToString("D3"); // format thành LO018
            }
        }

        // Lấy danh sách vaccine cho dropdown khi tạo lô
        public List<Vaccine> GetAllVaccinesForLo()
        {
            var list = new List<Vaccine>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT MaVaccine, TenVacXin
        FROM VACCINE
        ORDER BY TenVacXin;", conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        public void UpdateLo(LoVaccine lo)
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
UPDATE LO_VACCINE
SET MaVaccine=@MaVaccine,
    TinhTrang=@TinhTrang,
    HanSuDung=@HanSuDung,
    SoLuongNhap=@SoLuongNhap,
    DonGia=@DonGia
WHERE MaLo=@MaLo", conn))
            {
                cmd.Parameters.AddWithValue("@MaLo", lo.MaLo);
                cmd.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                cmd.Parameters.AddWithValue("@TinhTrang", lo.TinhTrang);
                cmd.Parameters.AddWithValue("@HanSuDung", lo.HanSuDung);
                cmd.Parameters.AddWithValue("@SoLuongNhap", lo.SoLuongNhap);
                cmd.Parameters.AddWithValue("@DonGia", lo.DonGia);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteLo(string maLo)
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand("DELETE FROM LO_VACCINE WHERE MaLo=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", maLo);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        // ================== NHẬP KHO & TỒN KHO CƠ SỞ ==================
        public List<QLTiemChung_Web.Models.NhaSanXuat> GetDanhSachNhaSanXuat()
        {
            var list = new List<QLTiemChung_Web.Models.NhaSanXuat>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT MaNSX, TenNSX
        FROM NHASANXUAT
        ORDER BY TenNSX;", conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new QLTiemChung_Web.Models.NhaSanXuat
                        {
                            MaNSX = Convert.ToInt32(dr["MaNSX"]),
                            TenNSX = dr["TenNSX"].ToString()
                        });
                    }
                }
            }

            return list;
        }
        public List<Vaccine> GetVaccinesByNhaSanXuat(int maNSX)
        {
            var list = new List<Vaccine>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT MaVaccine, TenVacXin
        FROM VACCINE
        WHERE MaNSX = @MaNSX
        ORDER BY TenVacXin;", conn))
            {
                cmd.Parameters.AddWithValue("@MaNSX", maNSX);
                conn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Vaccine
                        {
                            MaVaccine = dr["MaVaccine"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString()
                        });
                    }
                }
            }

            return list;
        }
        public List<LoTonKhoViewModel> GetLoByNhaSanXuat(int maNSX)
        {
            var list = new List<LoTonKhoViewModel>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT 
            lo.MaLo,
            v.TenVacXin,
            lo.HanSuDung,
            lo.SoLuongNhap,
            lo.DaSuDung,
            TonKho = (lo.SoLuongNhap - lo.DaSuDung)
        FROM LO_VACCINE lo
        JOIN VACCINE v ON lo.MaVaccine = v.MaVaccine
        WHERE v.MaNSX = @MaNSX
          AND lo.TinhTrang = N'Thành công'
        ORDER BY lo.HanSuDung, lo.MaLo;", conn))
            {
                cmd.Parameters.AddWithValue("@MaNSX", maNSX);
                conn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var item = new LoTonKhoViewModel();
                        item.MaLo = dr["MaLo"].ToString().Trim();
                        item.TenVacXin = dr["TenVacXin"].ToString();
                        item.HanSuDung = Convert.ToDateTime(dr["HanSuDung"]);
                        item.SoLuongNhap = 0;
                        item.DaSuDung = dr["DaSuDung"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(dr["DaSuDung"]);
                        item.TonKho = Convert.ToInt32(dr["TonKho"]);   // <= quan trọng

                        list.Add(item);
                    }
                }
            }

            return list;
        }


        public decimal? GetGiaVaccine(string maVaccine)
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT Gia 
        FROM VACCINE
        WHERE MaVaccine = @MaVaccine;", conn))
            {
                cmd.Parameters.AddWithValue("@MaVaccine", maVaccine);
                conn.Open();

                var result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;

                return Convert.ToDecimal(result);
            }
        }

        public decimal TinhTongTienPhieuNhap(List<(string MaLo, int SoLuong)> chiTiet)
        {
            decimal tong = 0;

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                foreach (var item in chiTiet)
                {
                    using (var cmd = new SqlCommand(@"
                SELECT V.Gia
                FROM LO_VACCINE L
                JOIN VACCINE V ON L.MaVaccine = V.MaVaccine
                WHERE L.MaLo = @MaLo;", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaLo", item.MaLo);
                        var o = cmd.ExecuteScalar();
                        decimal gia1Lieu = o == null || o == DBNull.Value ? 0 : Convert.ToDecimal(o);

                        tong += gia1Lieu * item.SoLuong;
                    }
                }
            }

            return tong;
        }
        public int TaoPhieuNhapTuNhaSanXuat(
    string maNV,
    DateTime ngayNhap,
    int maCoSoNhan,
    List<(string MaLo, int SoLuong)> chiTiet,
    decimal tongTien)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Tạo phiếu nhập (header) – MaCoSoXuat để NULL (vì là NSX)
                        var cmdPN = new SqlCommand(@"
                            INSERT INTO PHIEU_NHAP (NgayNhap, TongTien, MaNV, TrangThai, GhiChu, MaCoSoNhan, MaCoSoXuat)
                            OUTPUT INSERTED.MaPN
                            VALUES (@NgayNhap, @TongTien, @MaNV, 0, NULL, @MaCoSoNhan, NULL);", conn, tran);

                        cmdPN.Parameters.AddWithValue("@NgayNhap", ngayNhap.Date);
                        cmdPN.Parameters.AddWithValue("@TongTien", tongTien);
                        cmdPN.Parameters.AddWithValue("@MaNV", maNV);
                        cmdPN.Parameters.AddWithValue("@MaCoSoNhan", maCoSoNhan);

                        int maPN = Convert.ToInt32(cmdPN.ExecuteScalar());

                        // 2. Chi tiết phiếu nhập
                        foreach (var ct in chiTiet) // ct: (string MaLo, int SoLuong)
                        {
                            // 1. Lấy đơn giá 1 liều theo MaLo
                            decimal donGia = 0;

                            using (var cmdGia = new SqlCommand(@"
        SELECT v.Gia
        FROM LO_VACCINE l
        JOIN VACCINE v ON l.MaVaccine = v.MaVaccine
        WHERE l.MaLo = @MaLo;", conn, tran))
                            {
                                cmdGia.Parameters.AddWithValue("@MaLo", ct.MaLo);

                                var objGia = cmdGia.ExecuteScalar();
                                if (objGia != null && objGia != DBNull.Value)
                                {
                                    donGia = Convert.ToDecimal(objGia); // giá 1 liều
                                }
                            }

                            // 2. Lưu chi tiết phiếu nhập
                            using (var cmdCT = new SqlCommand(@"
        INSERT INTO CT_PHIEU_NHAP (MaPN, MaLo, SoLuongNhap, DonGia)
        VALUES (@MaPN, @MaLo, @SoLuongNhap, @DonGia);", conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaPN", maPN);
                                cmdCT.Parameters.AddWithValue("@MaLo", ct.MaLo);
                                cmdCT.Parameters.AddWithValue("@SoLuongNhap", ct.SoLuong); // lấy từ tuple
                                cmdCT.Parameters.AddWithValue("@DonGia", donGia);          // giá 1 liều

                                cmdCT.ExecuteNonQuery();
                            }
                        }
                        tran.Commit();
                        return maPN;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        public class VaccineItem
        {
            public string MaVaccine { get; set; }
            public string TenVacXin { get; set; }
        }

        public List<VaccineItem> GetVaccineByNhaSanXuat(int maNSX)
        {
            var list = new List<VaccineItem>();
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT MaVaccine, TenVacXin
        FROM VACCINE
        WHERE MaNSX = @MaNSX
        ORDER BY TenVacXin;", conn))
            {
                cmd.Parameters.AddWithValue("@MaNSX", maNSX);
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new VaccineItem
                        {
                            MaVaccine = dr["MaVaccine"].ToString().Trim(),
                            TenVacXin = dr["TenVacXin"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // CHỈ tạo PHIEU_NHAP + CT_PHIEU_NHAP, chưa đụng LO_VACCINE
        public int TaoPhieuNhapVoiLoMoi(
            string maNV,
            DateTime ngayNhap,
            int maNSX,                 // hiện tại chưa dùng, nhưng giữ lại để sau này cần filter theo NSX
            List<LoMoiInput> loMoi)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. TÍNH TỔNG TIỀN = Σ (Giá 1 liều * Số lượng nhập)
                        decimal tongTien = 0;
                        foreach (var lo in loMoi)
                        {
                            if (string.IsNullOrWhiteSpace(lo.MaVaccine) || lo.SoLuongNhap <= 0)
                                continue;

                            // Nếu client chưa truyền DonGia1Lieu thì lấy từ bảng VACCINE
                            decimal donGia1Lieu = lo.DonGia1Lieu ?? 0;
                            if (donGia1Lieu == 0)
                            {
                                using (var cmdGia = new SqlCommand(
                                    "SELECT Gia FROM VACCINE WHERE MaVaccine = @MaVaccine",
                                    conn, tran))
                                {
                                    cmdGia.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                                    var obj = cmdGia.ExecuteScalar();
                                    if (obj == null || obj == DBNull.Value)
                                        throw new Exception("Không tìm thấy giá vaccine " + lo.MaVaccine);

                                    donGia1Lieu = Convert.ToDecimal(obj);
                                }
                            }

                            tongTien += donGia1Lieu * lo.SoLuongNhap;
                        }

                        // 2. TẠO PHIẾU NHẬP (không còn MaCoSoNhan)
                        int maPN;
                        using (var cmdPN = new SqlCommand(@"
INSERT INTO PHIEU_NHAP (NgayNhap, TongTien, MaNV)
OUTPUT INSERTED.MaPN
VALUES (@NgayNhap, @TongTien, @MaNV);", conn, tran))
                        {
                            cmdPN.Parameters.AddWithValue("@NgayNhap", ngayNhap.Date);
                            cmdPN.Parameters.AddWithValue("@TongTien",
                                tongTien == 0 ? (object)DBNull.Value : tongTien);
                            cmdPN.Parameters.AddWithValue("@MaNV", maNV);

                            maPN = Convert.ToInt32(cmdPN.ExecuteScalar());
                        }

                        // 3. VỚI MỖI LÔ MỚI: TẠO LÔ TRONG LO_VACCINE + GHI CHI TIẾT PHIẾU
                        foreach (var lo in loMoi)
                        {
                            // Bỏ dòng rỗng
                            if (string.IsNullOrWhiteSpace(lo.MaVaccine) || lo.SoLuongNhap <= 0)
                                continue;

                            // 3.1. Lấy giá 1 liều nếu chưa có
                            decimal donGia1Lieu = lo.DonGia1Lieu ?? 0;
                            if (donGia1Lieu == 0)
                            {
                                using (var cmdGia = new SqlCommand(
                                    "SELECT Gia FROM VACCINE WHERE MaVaccine = @MaVaccine",
                                    conn, tran))
                                {
                                    cmdGia.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                                    var obj = cmdGia.ExecuteScalar();
                                    if (obj == null || obj == DBNull.Value)
                                        throw new Exception("Không tìm thấy giá vaccine " + lo.MaVaccine);

                                    donGia1Lieu = Convert.ToDecimal(obj);
                                }
                            }

                            // 3.2. Hạn sử dụng: nếu null thì +1 năm
                            DateTime hanSuDung = lo.HanSuDung ?? DateTime.Today.AddYears(1);

                            // 3.3. Mã lô: ưu tiên dùng mã đã sinh bên client, nếu trống thì tự sinh thêm
                            string maLoThucTe = !string.IsNullOrWhiteSpace(lo.MaLo)
                                ? lo.MaLo.Trim()
                                : GenerateMaLo();     // dùng hàm sinh mã lô hiện có của bạn

                            // 3.4. Tạo lô trong LO_VACCINE
                            decimal thanhTienLo = donGia1Lieu * lo.SoLuongNhap;   // tổng tiền của cả lô

                            using (var cmdLo = new SqlCommand(@"
INSERT INTO LO_VACCINE
    (MaLo, MaVaccine, TinhTrang, HanSuDung, SoLuongNhap, DaSuDung, DonGia)
VALUES
    (@MaLo, @MaVaccine, N'Thành công', @HanSuDung, @SoLuongNhap, 0, @DonGia);",
                                conn, tran))
                            {
                                cmdLo.Parameters.AddWithValue("@MaLo", maLoThucTe);
                                cmdLo.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                                cmdLo.Parameters.AddWithValue("@HanSuDung", hanSuDung);
                                cmdLo.Parameters.AddWithValue("@SoLuongNhap", lo.SoLuongNhap);
                                cmdLo.Parameters.AddWithValue("@DonGia", thanhTienLo);
                                cmdLo.ExecuteNonQuery();
                            }

                            // 3.5. Ghi chi tiết phiếu nhập
                            // CT_PHIEU_NHAP chỉ dùng 3 cột: MaPN, MaLo, DonGia (giá 1 liều)
                            using (var cmdCT = new SqlCommand(@"
INSERT INTO CT_PHIEU_NHAP (MaPN, MaLo, DonGia)
VALUES (@MaPN, @MaLo, @DonGia);", conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaPN", maPN);
                                cmdCT.Parameters.AddWithValue("@MaLo", maLoThucTe);
                                cmdCT.Parameters.AddWithValue("@DonGia", donGia1Lieu);
                                cmdCT.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return maPN;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        public void CapNhatTrangThaiPhieuNhap(int maPN, int trangThai, string ghiChu = null)
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
UPDATE PHIEU_NHAP
SET TrangThai = CASE @TrangThai
                    WHEN 1 THEN N'Đã duyệt'
                    WHEN 2 THEN N'Từ chối'
                    ELSE N'Chờ duyệt'
                END,
    GhiChu    = @GhiChu
WHERE MaPN = @MaPN;", conn))
            {
                cmd.Parameters.AddWithValue("@MaPN", maPN);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        // Sinh mã lô tạm dùng trong chi tiết (tăng dần LO001, LO002,...)
        private string GenerateTempMaLo(int maNSX, SqlConnection conn, SqlTransaction tran)
        {
            using (var cmd = new SqlCommand(@"
SELECT MAX(MaLo)
FROM CT_PHIEU_NHAP
WHERE MaLo LIKE 'LO%';", conn, tran))
            {
                var max = cmd.ExecuteScalar() as string;
                int next = 1;
                if (!string.IsNullOrWhiteSpace(max) && max.Length >= 4)
                {
                    int.TryParse(max.Substring(2), out next);
                    next++;
                }
                return "LO" + next.ToString("000");
            }
        }

        /// <summary>
        /// Ví dụ hàm sinh mã lô tự động dạng LO + yyyyMMddHHmmss + random.
        /// Bạn có thể đổi thành cách khác.
        /// </summary>
        private string TaoMaLoTuDong(SqlConnection conn, SqlTransaction tran)
        {
            string ma;
            while (true)
            {
                ma = "LO" + DateTime.Now.ToString("yyMMddHHmmssfff");
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM LO_VACCINE WHERE MaLo = @MaLo", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaLo", ma);
                    var count = (int)cmd.ExecuteScalar();
                    if (count == 0) break;
                }
            }
            return ma;
        }
        // =============== CT PHIẾU NHẬP & DANH SÁCH PHIẾU NHẬP ==============================

        public List<PhieuNhapListItem> GetDanhSachPhieuNhap()
        {
            var list = new List<PhieuNhapListItem>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT 
            pn.MaPN,
            pn.NgayNhap,
            pn.MaNV,
            pn.TongTien,
            ISNULL(pn.TrangThai, 0) AS TrangThai
        FROM PHIEU_NHAP pn
        ORDER BY pn.MaPN DESC;", conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int maPN = dr["MaPN"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MaPN"]);
                        DateTime ngayNhap = dr["NgayNhap"] == DBNull.Value
                            ? DateTime.MinValue
                            : Convert.ToDateTime(dr["NgayNhap"]);

                        decimal? tongTien = null;
                        if (dr["TongTien"] != DBNull.Value)
                            tongTien = Convert.ToDecimal(dr["TongTien"]);

                        int trangThai = 0;
                        if (dr["TrangThai"] != DBNull.Value)
                            int.TryParse(dr["TrangThai"].ToString(), out trangThai);

                        list.Add(new PhieuNhapListItem
                        {
                            MaPN = maPN,
                            NgayNhap = ngayNhap,
                            MaNV = dr["MaNV"] == DBNull.Value ? null : dr["MaNV"].ToString(),
                            TongTien = tongTien,
                            TrangThai = trangThai,
                            TenCoSoNhan = "-"   // không dùng nữa
                        });
                    }
                }
            }

            return list;
        }

        public void DuyetPhieuNhapKhoTong(int maPN)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Kiểm tra phiếu có tồn tại & chưa duyệt
                        string trangThaiHienTai = null;

                        using (var cmdHeader = new SqlCommand(@"
                    SELECT TrangThai
                    FROM PHIEU_NHAP
                    WHERE MaPN = @MaPN", conn, tran))
                        {
                            cmdHeader.Parameters.AddWithValue("@MaPN", maPN);
                            var obj = cmdHeader.ExecuteScalar();
                            if (obj == null || obj == DBNull.Value)
                                throw new Exception("Không tìm thấy phiếu nhập.");

                            trangThaiHienTai = obj.ToString().Trim();
                        }

                        if (trangThaiHienTai == "Đã duyệt")
                            throw new Exception("Phiếu nhập đã được duyệt trước đó.");

                        if (trangThaiHienTai == "Từ chối")
                            throw new Exception("Phiếu nhập đã bị từ chối trước đó.");

                        // 2. Lấy toàn bộ chi tiết phiếu nhập
                        var chiTiet = new List<LoMoiInput>();

                        using (var cmdCT = new SqlCommand(@"
                    SELECT MaLo, MaVaccine, SoLuongNhap, HanSuDung, DonGia
                    FROM CT_PHIEU_NHAP
                    WHERE MaPN = @MaPN", conn, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@MaPN", maPN);
                            using (var dr = cmdCT.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    chiTiet.Add(new LoMoiInput
                                    {
                                        MaLo = dr["MaLo"].ToString().Trim(),
                                        MaVaccine = dr["MaVaccine"].ToString().Trim(),
                                        SoLuongNhap = dr["SoLuongNhap"] == DBNull.Value ? 0 : Convert.ToInt32(dr["SoLuongNhap"]),
                                        HanSuDung = dr["HanSuDung"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["HanSuDung"]),
                                        DonGia1Lieu = dr["DonGia"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["DonGia"])
                                    });
                                }
                            }
                        }

                        if (!chiTiet.Any())
                            throw new Exception("Phiếu nhập không có chi tiết, không thể duyệt.");

                        // 3. Đẩy từng dòng vào LO_VACCINE
                        foreach (var lo in chiTiet)
                        {
                            if (lo.SoLuongNhap <= 0)
                                throw new Exception($"Lô {lo.MaLo}: số lượng nhập phải > 0.");

                            using (var cmdCheck = new SqlCommand(
                                "SELECT COUNT(*) FROM LO_VACCINE WHERE MaLo = @MaLo", conn, tran))
                            {
                                cmdCheck.Parameters.AddWithValue("@MaLo", lo.MaLo);
                                int existed = (int)cmdCheck.ExecuteScalar();
                                if (existed > 0)
                                    throw new Exception($"Mã lô {lo.MaLo} đã tồn tại trong kho vaccine.");
                            }

                            DateTime hsd = lo.HanSuDung ?? DateTime.Today.AddYears(1);
                            decimal donGia1Lieu = lo.DonGia1Lieu ?? 0;

                            decimal donGiaLo = donGia1Lieu * lo.SoLuongNhap;

                            using (var cmdIns = new SqlCommand(@"
                        INSERT INTO LO_VACCINE
                            (MaLo, MaVaccine, TinhTrang, HanSuDung, SoLuongNhap, DaSuDung, DonGia)
                        VALUES
                            (@MaLo, @MaVaccine, N'Thành công', @HanSuDung, @SoLuongNhap, 0, @DonGia);",
                                conn, tran))
                            {
                                cmdIns.Parameters.AddWithValue("@MaLo", lo.MaLo);
                                cmdIns.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                                cmdIns.Parameters.AddWithValue("@HanSuDung", hsd);
                                cmdIns.Parameters.AddWithValue("@SoLuongNhap", lo.SoLuongNhap);
                                cmdIns.Parameters.AddWithValue("@DonGia", donGiaLo);

                                cmdIns.ExecuteNonQuery();
                            }
                        }

                        // 4. Cập nhật trạng thái = 'Đã duyệt'
                        using (var cmdUpdate = new SqlCommand(@"
                    UPDATE PHIEU_NHAP
                    SET TrangThai = N'Đã duyệt'
                    WHERE MaPN = @MaPN;", conn, tran))
                        {
                            cmdUpdate.Parameters.AddWithValue("@MaPN", maPN);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        public void TuChoiPhieuNhap(int maPN, string ghiChu)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
            UPDATE PHIEU_NHAP
            SET TrangThai = N'Từ chối',
                GhiChu    = @GhiChu
            WHERE MaPN = @MaPN", conn))
                {
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu ?? "");

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        throw new Exception("Không tìm thấy phiếu nhập để từ chối.");
                }
            }
        }

        public PhieuNhapDetailsViewModel GetChiTietPhieuNhap(int maPN)
        {
            var vm = new PhieuNhapDetailsViewModel();

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // ===== 1. LẤY HEADER PHIẾU NHẬP =====
                using (var cmd = new SqlCommand(@"
                    SELECT 
                        pn.MaPN,
                        pn.NgayNhap,
                        pn.MaNV,
                        pn.TongTien,
                        ISNULL(pn.TrangThai, 0) AS TrangThai
                    FROM PHIEU_NHAP pn
                    WHERE pn.MaPN = @MaPN;", conn))
                {
                    cmd.Parameters.AddWithValue("@MaPN", maPN);

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            return null;

                        vm.MaPN = maPN;

                        if (dr["NgayNhap"] != DBNull.Value)
                            vm.NgayNhap = Convert.ToDateTime(dr["NgayNhap"]);

                        vm.MaNV = dr["MaNV"] == DBNull.Value ? null : dr["MaNV"].ToString();
                        vm.TenCoSoNhan = "-"; // không còn cơ sở nhận

                        if (dr["TongTien"] != DBNull.Value)
                            vm.TongTien = Convert.ToDecimal(dr["TongTien"]);
                        else
                            vm.TongTien = null;

                        int tt = MapTrangThaiNhapToInt(dr["TrangThai"]);
                        vm.TrangThai = tt;
                    }
                }

                // ===== 2. LẤY CHI TIẾT LÔ TRONG PHIẾU =====
                vm.ChiTiet = new List<PhieuNhapChiTietItem>();

                using (var cmd = new SqlCommand(@"
                SELECT 
                    ct.MaLo,
                    l.SoLuongNhap,          
                    ct.DonGia,              
                    l.HanSuDung,
                    v.TenVacXin
                FROM CT_PHIEU_NHAP ct
                JOIN LO_VACCINE l ON ct.MaLo = l.MaLo
                JOIN VACCINE v ON l.MaVaccine = v.MaVaccine
                WHERE ct.MaPN = @MaPN;", conn))
                {
                    cmd.Parameters.AddWithValue("@MaPN", maPN);

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var item = new PhieuNhapChiTietItem
                            {
                                MaLo = dr["MaLo"].ToString(),
                                TenVacXin = dr["TenVacXin"].ToString(),
                                HanSuDung = dr["HanSuDung"] != DBNull.Value
                                                ? Convert.ToDateTime(dr["HanSuDung"])
                                                : DateTime.MinValue,
                                // SỐ LƯỢNG NHẬP LẤY TỪ LO_VACCINE.SoLuongNhap
                                SoLuong = dr["SoLuongNhap"] != DBNull.Value
                                                ? Convert.ToInt32(dr["SoLuongNhap"])
                                                : 0,

                                // ĐƠN GIÁ 1 LIỀU LẤY TỪ CT_PHIEU_NHAP.DonGia
                                DonGia = dr["DonGia"] != DBNull.Value
                                                ? Convert.ToDecimal(dr["DonGia"])
                                                : 0
                            };

                            vm.ChiTiet.Add(item);
                        }
                    }
                }
            }

            return vm;
        }
        private void CapNhatTonKhoCoSo(int maCoSo, string maLo, int soLuong, SqlConnection conn, SqlTransaction tran)
        {
            using (var cmd = new SqlCommand(@"
        MERGE TONKHO_COSO AS t
        USING (SELECT @MaCoSo AS MaCoSo, @MaLo AS MaLo) AS s
        ON t.MaCoSo = s.MaCoSo AND t.MaLo = s.MaLo
        WHEN MATCHED THEN
            UPDATE SET SoLuongTon = SoLuongTon + @SL
        WHEN NOT MATCHED THEN
            INSERT (MaCoSo, MaLo, SoLuongTon)
            VALUES (@MaCoSo, @MaLo, @SL);", conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                cmd.Parameters.AddWithValue("@MaLo", maLo);
                cmd.Parameters.AddWithValue("@SL", soLuong);
                cmd.ExecuteNonQuery();
            }
        }
        //public void TuChoiPhieuNhap(int maPN, string ghiChu)
        //{
        //    using (var conn = new SqlConnection(connectStr))
        //    {
        //        conn.Open();
        //        using (var cmd = new SqlCommand(@"
        //    UPDATE PHIEU_NHAP
        //    SET TrangThai = N'Từ chối',
        //        GhiChu    = @GhiChu
        //    WHERE MaPN = @MaPN", conn))
        //        {
        //            cmd.Parameters.AddWithValue("@MaPN", maPN);
        //            cmd.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? "");
        //            cmd.ExecuteNonQuery();
        //        }
        //    }
        //}
        public List<PhieuNhapListItem> GetDanhSachPhieuNhap(
    string keyword, int page, int pageSize, out int totalRows)
        {
            var result = new List<PhieuNhapListItem>();
            totalRows = 0;

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // Đếm tổng
                using (var cmdCount = new SqlCommand(@"
            SELECT COUNT(*)
            FROM PHIEU_NHAP pn
            WHERE (@kw IS NULL OR @kw = '' 
                   OR CONVERT(varchar(50), pn.MaPN) LIKE '%' + @kw + '%'
                   OR pn.MaNV LIKE '%' + @kw + '%')", conn))
                {
                    cmdCount.Parameters.AddWithValue("@kw", (object)keyword ?? DBNull.Value);
                    totalRows = (int)cmdCount.ExecuteScalar();
                }

                int skip = (page - 1) * pageSize;

                using (var cmd = new SqlCommand(@"
            SELECT pn.MaPN, pn.NgayNhap, pn.MaNV, pn.TrangThai, pn.TongTien
            FROM PHIEU_NHAP pn
            WHERE (@kw IS NULL OR @kw = '' 
                   OR CONVERT(varchar(50), pn.MaPN) LIKE '%' + @kw + '%'
                   OR pn.MaNV LIKE '%' + @kw + '%')
            ORDER BY pn.MaPN DESC
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;", conn))
                {
                    cmd.Parameters.AddWithValue("@kw", (object)keyword ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@skip", skip);
                    cmd.Parameters.AddWithValue("@take", pageSize);

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int trangThaiInt = MapTrangThaiNhapToInt(dr["TrangThai"]);

                            result.Add(new PhieuNhapListItem
                            {
                                MaPN = Convert.ToInt32(dr["MaPN"]),
                                NgayNhap = Convert.ToDateTime(dr["NgayNhap"]),
                                TenCoSoNhan = "-",               // bỏ cơ sở nhận
                                MaNV = dr["MaNV"].ToString(),
                                TongTien = dr["TongTien"] != DBNull.Value
                                            ? (decimal?)Convert.ToDecimal(dr["TongTien"])
                                            : null,
                                TrangThai = trangThaiInt
                            });
                        }
                    }
                }
            }

            return result;
        }

        public class LoMoiInfo
        {
            public string MaLo { get; set; }
            public DateTime HanSuDung { get; set; }
            public decimal DonGia1Lieu { get; set; }
        }
        public LoMoiInfo GenerateLoMoiInfo(string maVaccine)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // 1. Lấy giá vaccine
                decimal gia;
                using (var cmdGia = new SqlCommand(
                    "SELECT Gia FROM VACCINE WHERE MaVaccine = @MaVaccine", conn))
                {
                    cmdGia.Parameters.AddWithValue("@MaVaccine", maVaccine);
                    var obj = cmdGia.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value)
                        throw new Exception("Không tìm thấy giá vaccine");

                    gia = Convert.ToDecimal(obj);
                }

                // 2. Sinh mã lô mới (LO + 3 số tăng dần)
                string maLoMoi;
                using (var cmdMax = new SqlCommand(
                    "SELECT MAX(MaLo) FROM LO_VACCINE WHERE MaLo LIKE 'LO%'", conn))
                {
                    var max = cmdMax.ExecuteScalar() as string;
                    int next = 1;
                    if (!string.IsNullOrWhiteSpace(max) && max.Length >= 4)
                    {
                        int.TryParse(max.Substring(2), out next);
                        next++;
                    }
                    maLoMoi = "LO" + next.ToString("000");
                }

                // 3. Hạn sử dụng mặc định = hôm nay + 1 năm (bạn đổi rule được)
                var hsd = DateTime.Today.AddYears(1);

                return new LoMoiInfo
                {
                    MaLo = maLoMoi,
                    HanSuDung = hsd,
                    DonGia1Lieu = gia
                };
            }
        }
        public int GetLastLoNumber()
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(
                "SELECT MAX(CAST(SUBSTRING(MaLo, 3, 10) AS INT)) FROM LO_VACCINE WHERE MaLo LIKE 'LO%'", conn))
            {
                conn.Open();
                var obj = cmd.ExecuteScalar();
                if (obj == DBNull.Value || obj == null)
                    return 0;
                return Convert.ToInt32(obj);
            }
        }


        // ================== XUẤT KHO & TỒN KHO CƠ SỞ ==================

        // Lấy tồn kho theo cơ sở (dùng cho màn xuất)
        public List<LoTonKhoXuatItem> GetTonKhoTheoCoSo(int maCoSo)
        {
            var list = new List<LoTonKhoXuatItem>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
            SELECT 
                tk.MaLo,
                v.TenVacXin,
                lo.HanSuDung,
                COALESCE(ct.DonGia, CASE WHEN lo.SoLuongNhap > 0 THEN lo.DonGia / lo.SoLuongNhap ELSE 0 END) AS DonGia,
                tk.SoLuongHienTai AS TonKho
            FROM TONKHO_COSO tk
            JOIN LO_VACCINE lo ON tk.MaLo = lo.MaLo
            JOIN VACCINE v ON lo.MaVaccine = v.MaVaccine
            LEFT JOIN (
                SELECT MaLo, MAX(DonGia) AS DonGia
                FROM CT_PHIEU_NHAP
                GROUP BY MaLo
            ) ct ON ct.MaLo = lo.MaLo
            WHERE tk.MaCoSo = @MaCoSo
              AND lo.TinhTrang = N'Thành công'
              AND lo.HanSuDung >= CONVERT(date, GETDATE())
            ORDER BY lo.HanSuDung ASC;", conn))
            {
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoTonKhoXuatItem
                        {
                            MaLo = dr["MaLo"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            DonGia = dr["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["DonGia"]),
                            TonKho = dr["TonKho"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TonKho"])
                        });
                    }
                }
            }

            return list;
        }

        

        public List<CoSoTiem> GetAllCoSoTiem()
        {
            var list = new List<CoSoTiem>();
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT MaCoSo, TenCoSo
        FROM COSOTIEM
        ORDER BY TenCoSo;", conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new CoSoTiem
                        {
                            MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                            TenCoSo = dr["TenCoSo"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<LoTonKhoViewModel> GetTonKhoByCoSo(int maCoSo)
        {
            var list = new List<LoTonKhoViewModel>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT 
            tk.MaLo,
            v.TenVacXin,
            lo.HanSuDung,
            -- tính DonGia per-dose tương tự nếu cần
            COALESCE(ct.DonGia, CASE WHEN lo.SoLuongNhap > 0 THEN lo.DonGia / lo.SoLuongNhap ELSE 0 END) AS DonGia,
            tk.SoLuongHienTai AS SoLuongHienTai
        FROM TONKHO_COSO tk
        JOIN LO_VACCINE lo ON tk.MaLo = lo.MaLo
        JOIN VACCINE v ON lo.MaVaccine = v.MaVaccine
        LEFT JOIN (
            SELECT MaLo, MAX(DonGia) AS DonGia
            FROM CT_PHIEU_NHAP
            GROUP BY MaLo
        ) ct ON ct.MaLo = lo.MaLo
        WHERE tk.MaCoSo = @MaCoSo
          AND tk.SoLuongHienTai > 0
        ORDER BY lo.HanSuDung, tk.MaLo;", conn))
            {
                cmd.Parameters.AddWithValue("@MaCoSo", maCoSo);
                conn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoTonKhoViewModel
                        {
                            MaLo = dr["MaLo"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            DonGia = dr["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["DonGia"]),
                            TonKho = dr["SoLuongHienTai"] == DBNull.Value ? 0 : Convert.ToInt32(dr["SoLuongHienTai"]),
                            SoLuongNhap = 0
                        });
                    }
                }
            }

            return list;
        }

        public List<CoSoTiem> GetDanhSachCoSo()
        {
            var list = new List<CoSoTiem>();
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(
                @"SELECT MaCoSo, TenCoSo FROM COSOTIEM WHERE TrangThai = 1 ORDER BY TenCoSo", conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new CoSoTiem
                        {
                            MaCoSo = Convert.ToInt32(dr["MaCoSo"]),
                            TenCoSo = dr["TenCoSo"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Hàm tính tổng tiền theo danh sách lô + số lượng (dùng chung cho phiếu xuất / nhập sau này)
        public decimal TinhTongTien(List<(string MaLo, int SoLuong)> chiTiet)
        {
            decimal tong = 0;

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                foreach (var item in chiTiet)
                {
                    using (var cmd = new SqlCommand(
                        "SELECT DonGia, SoLuongNhap FROM LO_VACCINE WHERE MaLo = @MaLo", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaLo", item.MaLo);
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                var donGiaLo = dr["DonGia"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["DonGia"]);      // tổng tiền lô
                                var soLuongNhap = dr["SoLuongNhap"] == DBNull.Value ? 0 : Convert.ToInt32(dr["SoLuongNhap"]);

                                if (soLuongNhap > 0)
                                {
                                    var donGia1Mui = donGiaLo / soLuongNhap;  // giá 1 mũi
                                    tong += donGia1Mui * item.SoLuong;        // tiền cho số lượng xuất
                                }
                            }
                        }
                    }
                }
            }

            return tong;
        }

        // delta > 0 : cộng tồn ; delta < 0 : trừ tồn (nếu không đủ sẽ ném exception)
        public void CapNhatTonKho(int maCoSo, string maLo, int delta, SqlConnection conn, SqlTransaction tran)
        {
            int ton = 0;

            using (var cmdCheck = new SqlCommand(@"
SELECT SoLuongHienTai FROM TONKHO_COSO
WHERE MaCoSo = @MaCoSo AND MaLo = @MaLo;", conn, tran))
            {
                cmdCheck.Parameters.AddWithValue("@MaCoSo", maCoSo);
                cmdCheck.Parameters.AddWithValue("@MaLo", maLo);
                var o = cmdCheck.ExecuteScalar();
                ton = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }

            int newTon = ton + delta;
            if (newTon < 0)
                throw new Exception($"Cơ sở {maCoSo} không đủ tồn kho cho lô {maLo}.");

            if (ton == 0 && delta > 0)
            {
                // Insert mới
                using (var cmdIns = new SqlCommand(@"
INSERT INTO TONKHO_COSO (MaCoSo, MaLo, SoLuongHienTai, NgayCapNhat)
VALUES (@MaCoSo, @MaLo, @SL, GETDATE());", conn, tran))
                {
                    cmdIns.Parameters.AddWithValue("@MaCoSo", maCoSo);
                    cmdIns.Parameters.AddWithValue("@MaLo", maLo);
                    cmdIns.Parameters.AddWithValue("@SL", newTon);
                    cmdIns.ExecuteNonQuery();
                }
            }
            else
            {
                // Update
                using (var cmdUp = new SqlCommand(@"
UPDATE TONKHO_COSO
SET SoLuongHienTai = @SL, NgayCapNhat = GETDATE()
WHERE MaCoSo = @MaCoSo AND MaLo = @MaLo;", conn, tran))
                {
                    cmdUp.Parameters.AddWithValue("@MaCoSo", maCoSo);
                    cmdUp.Parameters.AddWithValue("@MaLo", maLo);
                    cmdUp.Parameters.AddWithValue("@SL", newTon);
                    cmdUp.ExecuteNonQuery();
                }
            }
        }

        // ================== DANH SÁCH & CHI TIẾT PHIẾU XUẤT ==================

        public List<PhieuXuatListItem> GetDanhSachPhieuXuat(
            string keyword, int page, int pageSize, out int totalRows)
        {
            var list = new List<PhieuXuatListItem>();
            totalRows = 0;

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();

                // --------- ĐẾM TỔNG BẢN GHI ----------
                using (var cmdCount = new SqlCommand(@"
            SELECT COUNT(*)
            FROM PHIEU_XUAT px
            LEFT JOIN COSOTIEM csN ON px.CoSoNhan = csN.MaCoSo
            WHERE (@kw IS NULL OR @kw = '' 
                   OR CONVERT(varchar(50), px.MaPX) LIKE '%' + @kw + '%'
                   OR csN.TenCoSo LIKE '%' + @kw + '%'
                   OR px.MaNV LIKE '%' + @kw + '%')", conn))
                {
                    cmdCount.Parameters.AddWithValue("@kw", (object)keyword ?? DBNull.Value);
                    totalRows = (int)cmdCount.ExecuteScalar();
                }

                int skip = (page - 1) * pageSize;

                // --------- LẤY DANH SÁCH PHÂN TRANG ----------
                using (var cmd = new SqlCommand(@"
SELECT 
    px.MaPX,
    px.NgayXuat,
    px.CoSoNhan AS MaCoSoNhan,
    csN.TenCoSo AS TenCoSoNhan,
    px.MaNV,
    px.TongTien,
    px.TrangThai
FROM PHIEU_XUAT px
LEFT JOIN COSOTIEM csN ON px.CoSoNhan = csN.MaCoSo
WHERE (@kw IS NULL OR @kw = '' 
       OR CONVERT(varchar(50), px.MaPX) LIKE '%' + @kw + '%'
       OR csN.TenCoSo LIKE '%' + @kw + '%'
       OR px.MaNV LIKE '%' + @kw + '%')
ORDER BY px.MaPX DESC
OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;", conn))
                {
                    cmd.Parameters.AddWithValue("@kw", (object)keyword ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@skip", skip);
                    cmd.Parameters.AddWithValue("@take", pageSize);

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new PhieuXuatListItem
                            {
                                MaPX = Convert.ToInt32(dr["MaPX"]),
                                NgayXuat = Convert.ToDateTime(dr["NgayXuat"]),
                                TenCoSoNhan = dr["TenCoSoNhan"] == DBNull.Value ? null : dr["TenCoSoNhan"].ToString(),
                                MaNV = dr["MaNV"].ToString(),
                                TongTien = dr["TongTien"] == DBNull.Value
                                            ? (decimal?)null
                                            : Convert.ToDecimal(dr["TongTien"]),
                                TrangThai = MapTrangThaiXuatToInt(dr["TrangThai"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public PhieuXuatDetailsViewModel GetPhieuXuatDetails(int maPX)
        {
            PhieuXuatDetailsViewModel vm = null;

            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Lấy info phiếu chính
                        using (var cmd = new SqlCommand(@"
SELECT
    px.MaPX, px.MaNV, px.NgayXuat,
    px.CoSoNhan AS MaCoSoNhan,
    px.TongTien, px.TrangThai, px.GhiChu,
    csN.TenCoSo AS TenCoSoNhan
FROM PHIEU_XUAT px
LEFT JOIN COSOTIEM csN ON px.CoSoNhan = csN.MaCoSo
WHERE px.MaPX = @MaPX;", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPX", maPX);
                            using (var dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    vm = new PhieuXuatDetailsViewModel
                                    {
                                        MaPX = Convert.ToInt32(dr["MaPX"]),
                                        MaNV = dr["MaNV"].ToString(),
                                        NgayXuat = Convert.ToDateTime(dr["NgayXuat"]),
                                        MaCoSoNhan = Convert.ToInt32(dr["MaCoSoNhan"]),
                                        TenCoSoNhan = dr["TenCoSoNhan"] == DBNull.Value ? "-" : dr["TenCoSoNhan"].ToString(),
                                        TongTien = dr["TongTien"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["TongTien"]),
                                        TrangThai = MapTrangThaiXuatToInt(dr["TrangThai"]),
                                        GhiChu = dr["GhiChu"] == DBNull.Value ? null : dr["GhiChu"].ToString(),
                                        DanhSachChiTiet = new List<ChiTietPhieuXuatItem>()
                                    };
                                }
                            }
                        }

                        if (vm == null)
                        {
                            tran.Rollback();
                            return null;
                        }

                        // 2. Lấy chi tiết lô - lấy DonGia (cột LO.DonGia có thể là tổng lô), đọc SoLuongNhap để tính đơn giá per-dose
                        using (var cmdCT = new SqlCommand(@"
SELECT
    ct.MaLo, ct.SoLuongXuat,
    v.TenVacXin, l.HanSuDung, l.DonGia AS DonGiaLo, l.SoLuongNhap AS SoLuongNhapLo,
    ct2.DonGia AS DonGiaCTPN -- nếu có (thường không có trong CT_PHIEU_XUAT), nhưng giữ để tham khảo
FROM CT_PHIEU_XUAT ct
JOIN LO_VACCINE l ON ct.MaLo = l.MaLo
JOIN VACCINE v ON l.MaVaccine = v.MaVaccine
LEFT JOIN CT_PHIEU_NHAP ct2 ON ct2.MaLo = ct.MaLo -- lấy DonGia per-dose nếu có ở CT_PHIEU_NHAP
WHERE ct.MaPX = @MaPX
ORDER BY ct.MaLo;", conn, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@MaPX", maPX);
                            using (var drCT = cmdCT.ExecuteReader())
                            {
                                while (drCT.Read())
                                {
                                    decimal donGiaPerDose = 0m;

                                    // ưu tiên DonGia từ CT_PHIEU_NHAP nếu có
                                    if (drCT["DonGiaCTPN"] != DBNull.Value)
                                    {
                                        donGiaPerDose = Convert.ToDecimal(drCT["DonGiaCTPN"]);
                                    }
                                    else
                                    {
                                        var donGiaLo = drCT["DonGiaLo"] == DBNull.Value ? 0m : Convert.ToDecimal(drCT["DonGiaLo"]);
                                        var soLuongNhapLo = drCT["SoLuongNhapLo"] == DBNull.Value ? 0 : Convert.ToInt32(drCT["SoLuongNhapLo"]);
                                        if (soLuongNhapLo > 0)
                                            donGiaPerDose = donGiaLo / soLuongNhapLo;
                                        else
                                            donGiaPerDose = donGiaLo; // fallback
                                    }

                                    vm.DanhSachChiTiet.Add(new ChiTietPhieuXuatItem
                                    {
                                        MaLo = drCT["MaLo"].ToString(),
                                        SoLuongXuat = Convert.ToInt32(drCT["SoLuongXuat"]),
                                        TenVacXin = drCT["TenVacXin"].ToString(),
                                        HanSuDung = Convert.ToDateTime(drCT["HanSuDung"]),
                                        DonGia = donGiaPerDose
                                    });
                                }
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }

            return vm;
        }

        public List<(string MaLo, int SoLuongXuat)> GetChiTietPhieuXuat(int maPX)
        {
            var list = new List<(string MaLo, int SoLuongXuat)>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
SELECT MaLo, SoLuongXuat 
FROM CT_PHIEU_XUAT 
WHERE MaPX = @MaPX;", conn))
            {
                cmd.Parameters.AddWithValue("@MaPX", maPX);
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add((dr["MaLo"].ToString(), Convert.ToInt32(dr["SoLuongXuat"])));
                    }
                }
            }

            return list;
        }

        public dynamic GetPhieuXuatById(int maPX)
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
SELECT CoSoNhan 
FROM PHIEU_XUAT 
WHERE MaPX = @MaPX;", conn))
            {
                cmd.Parameters.AddWithValue("@MaPX", maPX);
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new
                        {
                            MaCoSoXuat = (int?)null, // không dùng nữa
                            CoSoNhan = Convert.ToInt32(dr["CoSoNhan"])
                        };
                    }
                }
            }
            return null;
        }

        public void CapNhatTrangThaiPhieuXuat(int maPX, int trangThai, string ghiChu = null)
        {
            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
UPDATE PHIEU_XUAT
SET TrangThai = CASE @TrangThai
                    WHEN 1 THEN N'Đã duyệt'
                    WHEN 2 THEN N'Từ chối'
                    ELSE N'Chờ duyệt'
                END,
    GhiChu = @GhiChu
WHERE MaPX = @MaPX;", conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@MaPX", maPX);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? DBNull.Value);

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new Exception($"Không tìm thấy phiếu xuất #{maPX} để cập nhật.");
            }
        }
        // Lấy lô từ kho tổng (LO_VACCINE) để xuất cho cơ sở nhận
        public List<LoTonKhoXuatItem> GetLoChoXuatTuKhoTong()
        {
            var list = new List<LoTonKhoXuatItem>();

            using (var conn = new SqlConnection(connectStr))
            using (var cmd = new SqlCommand(@"
        SELECT 
            lo.MaLo,
            v.TenVacXin,
            lo.HanSuDung,
            -- Nếu có DonGia trong CT_PHIEU_NHAP (đơn giá 1 liều) thì dùng nó,
            -- nếu không có thì fallback sang lo.DonGia/lo.SoLuongNhap (tính ra đơn giá 1 liều)
            COALESCE(ct.DonGia, CASE WHEN lo.SoLuongNhap > 0 THEN lo.DonGia / lo.SoLuongNhap ELSE 0 END) AS DonGia,
            TonKho = (lo.SoLuongNhap - lo.DaSuDung)
        FROM LO_VACCINE lo
        JOIN VACCINE v ON lo.MaVaccine = v.MaVaccine
        LEFT JOIN (
            SELECT MaLo, MAX(DonGia) AS DonGia
            FROM CT_PHIEU_NHAP
            GROUP BY MaLo
        ) ct ON ct.MaLo = lo.MaLo
        WHERE lo.TinhTrang = N'Thành công'
          AND lo.HanSuDung >= CONVERT(date, GETDATE())
          AND (lo.SoLuongNhap - lo.DaSuDung) > 0
        ORDER BY lo.HanSuDung, lo.MaLo;", conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoTonKhoXuatItem
                        {
                            MaLo = dr["MaLo"].ToString(),
                            TenVacXin = dr["TenVacXin"].ToString(),
                            HanSuDung = Convert.ToDateTime(dr["HanSuDung"]),
                            DonGia = dr["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["DonGia"]),
                            TonKho = Convert.ToInt32(dr["TonKho"])
                        });
                    }
                }
            }

            return list;
        }

        // Tạo phiếu xuất từ KHO TỔNG (LO_VACCINE) đến 1 cơ sở nhận
        public int TaoPhieuXuatTuKhoTong(
    string maNV,
    DateTime ngayXuat,
    int maCoSoNhan,
    List<(string MaLo, int SoLuong)> chiTiet,
    decimal tongTien)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Tạo phiếu xuất (Trạng thái = 0: Chờ duyệt)
                        var cmdPhieu = new SqlCommand(@"
INSERT INTO PHIEU_XUAT (MaNV, NgayXuat, CoSoNhan, TongTien, TrangThai)
OUTPUT INSERTED.MaPX
VALUES (@MaNV, @NgayXuat, @CoSoNhan, @TongTien, N'Chờ duyệt');",
                        conn, tran);
                        cmdPhieu.Parameters.AddWithValue("@MaNV", maNV);
                        cmdPhieu.Parameters.AddWithValue("@NgayXuat", ngayXuat);
                        cmdPhieu.Parameters.AddWithValue("@CoSoNhan", maCoSoNhan);
                        cmdPhieu.Parameters.AddWithValue("@TongTien", tongTien);

                        int maPX = (int)cmdPhieu.ExecuteScalar();

                        // 2. Ghi chi tiết phiếu xuất
                        foreach (var ct in chiTiet)
                        {
                            // 2.1 Kiểm tra lô có tồn tại & đủ số lượng (validate thôi, CHƯA trừ kho)
                            int soNhap = 0, daSuDung = 0;
                            using (var cmdCheck = new SqlCommand(@"
SELECT SoLuongNhap, DaSuDung 
FROM LO_VACCINE 
WHERE MaLo = @MaLo;", conn, tran))
                            {
                                cmdCheck.Parameters.AddWithValue("@MaLo", ct.MaLo);
                                using (var dr = cmdCheck.ExecuteReader())
                                {
                                    if (!dr.Read())
                                        throw new Exception("Không tìm thấy lô " + ct.MaLo);

                                    soNhap = Convert.ToInt32(dr["SoLuongNhap"]);
                                    daSuDung = Convert.ToInt32(dr["DaSuDung"]);
                                }
                            }

                            if (daSuDung + ct.SoLuong > soNhap)
                                throw new Exception($"Lô {ct.MaLo} không đủ số lượng trong kho tổng.");

                            // 2.2. Lưu chi tiết phiếu xuất
                            using (var cmdCT = new SqlCommand(@"
INSERT INTO CT_PHIEU_XUAT (MaPX, MaLo, SoLuongXuat)
VALUES (@MaPX, @MaLo, @SoLuongXuat);", conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaPX", maPX);
                                cmdCT.Parameters.AddWithValue("@MaLo", ct.MaLo);
                                cmdCT.Parameters.AddWithValue("@SoLuongXuat", ct.SoLuong);
                                cmdCT.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return maPX;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        public void DuyetPhieuXuatKhoTong(int maPX)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int maCoSoNhan = 0;
                        int trangThai = 0;

                        // 1. Lấy header phiếu xuất
                        using (var cmd = new SqlCommand(@"
SELECT CoSoNhan, TrangThai
FROM PHIEU_XUAT
WHERE MaPX = @MaPX;", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPX", maPX);
                            using (var dr = cmd.ExecuteReader())
                            {
                                if (!dr.Read())
                                    throw new Exception("Không tìm thấy phiếu xuất.");

                                maCoSoNhan = Convert.ToInt32(dr["CoSoNhan"]);
                                trangThai = MapTrangThaiXuatToInt(dr["TrangThai"]);
                            }
                        }

                        // Chỉ cho phép duyệt khi đang "Chờ duyệt"
                        if (trangThai != 0)
                            throw new Exception("Phiếu xuất đã được xử lý (đã duyệt hoặc từ chối).");

                        // 2. Lấy chi tiết phiếu xuất
                        var chiTiet = new List<(string MaLo, int SoLuongXuat)>();
                        using (var cmdCT = new SqlCommand(@"
SELECT MaLo, SoLuongXuat
FROM CT_PHIEU_XUAT
WHERE MaPX = @MaPX;", conn, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@MaPX", maPX);
                            using (var dr = cmdCT.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    chiTiet.Add((
                                        dr["MaLo"].ToString().Trim(),
                                        Convert.ToInt32(dr["SoLuongXuat"])
                                    ));
                                }
                            }
                        }

                        if (chiTiet.Count == 0)
                            throw new Exception("Phiếu xuất không có chi tiết, không thể duyệt.");

                        // 3. Cập nhật tồn kho: trừ kho tổng, cộng kho cơ sở nhận
                        foreach (var ct in chiTiet)
                        {
                            int soNhap = 0, daSuDung = 0;

                            // 3.1 Kiểm tra tồn kho tổng (LO_VACCINE)
                            using (var cmdCheck = new SqlCommand(@"
SELECT SoLuongNhap, DaSuDung
FROM LO_VACCINE
WHERE MaLo = @MaLo;", conn, tran))
                            {
                                cmdCheck.Parameters.AddWithValue("@MaLo", ct.MaLo);
                                using (var dr = cmdCheck.ExecuteReader())
                                {
                                    if (!dr.Read())
                                        throw new Exception("Không tìm thấy lô " + ct.MaLo);

                                    soNhap = Convert.ToInt32(dr["SoLuongNhap"]);
                                    daSuDung = Convert.ToInt32(dr["DaSuDung"]);
                                }
                            }

                            if (daSuDung + ct.SoLuongXuat > soNhap)
                                throw new Exception($"Lô {ct.MaLo} không đủ số lượng trong kho tổng.");

                            // 3.2 TRỪ kho tổng: tăng DaSuDung
                            using (var cmdUpLo = new SqlCommand(@"
UPDATE LO_VACCINE
SET DaSuDung = DaSuDung + @SL
WHERE MaLo = @MaLo;", conn, tran))
                            {
                                cmdUpLo.Parameters.AddWithValue("@MaLo", ct.MaLo);
                                cmdUpLo.Parameters.AddWithValue("@SL", ct.SoLuongXuat);
                                cmdUpLo.ExecuteNonQuery();
                            }

                            // 3.3 CỘNG tồn kho cho cơ sở nhận (TONKHO_COSO)
                            // delta > 0 là cộng, < 0 là trừ (hàm này bạn đã có sẵn)
                            CapNhatTonKho(maCoSoNhan, ct.MaLo, ct.SoLuongXuat, conn, tran);
                        }

                        // 4. Cập nhật trạng thái phiếu xuất = 'Đã duyệt'
                        using (var cmdUp = new SqlCommand(@"
UPDATE PHIEU_XUAT
SET TrangThai = N'Đã duyệt', GhiChu = NULL
WHERE MaPX = @MaPX;", conn, tran))
                        {
                            cmdUp.Parameters.AddWithValue("@MaPX", maPX);
                            cmdUp.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        public int TaoPhieuNhapVaNhapKhoTong(
    string maNV,
    DateTime ngayNhap,
    int maNSX,
    List<LoMoiInput> loMoi)
        {
            using (var conn = new SqlConnection(connectStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Chuẩn bị chi tiết lô + tính tổng tiền
                        var chiTiet = new List<Tuple<string, int, decimal>>();
                        decimal tongTien = 0m;

                        foreach (var lo in loMoi)
                        {
                            if (string.IsNullOrWhiteSpace(lo.MaVaccine) || lo.SoLuongNhap <= 0)
                                continue;

                            // 1.1. Lấy giá 1 liều
                            decimal donGia1Lieu;
                            if (lo.DonGia1Lieu.HasValue)
                            {
                                donGia1Lieu = lo.DonGia1Lieu.Value;
                            }
                            else
                            {
                                using (var cmdGiaVac = new SqlCommand(@"
                            SELECT Gia FROM VACCINE WHERE MaVaccine = @MaVaccine;", conn, tran))
                                {
                                    cmdGiaVac.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                                    var obj = cmdGiaVac.ExecuteScalar();
                                    if (obj == null || obj == DBNull.Value)
                                        throw new Exception("Không tìm thấy giá vaccine " + lo.MaVaccine);

                                    donGia1Lieu = Convert.ToDecimal(obj);
                                }
                            }

                            // 1.2. Sinh HSD nếu chưa có
                            DateTime hanSuDung = lo.HanSuDung ?? DateTime.Today.AddYears(1);

                            // 1.3. Sinh mã lô nếu chưa có
                            var maLoMoi = string.IsNullOrWhiteSpace(lo.MaLo)
                                ? TaoMaLoTuDong(conn, tran)
                                : lo.MaLo.Trim();

                            // 1.4. Tổng tiền của lô
                            var tongTienLo = donGia1Lieu * lo.SoLuongNhap;

                            // 2. Insert vào LO_VACCINE (kho tổng)
                            using (var cmdLo = new SqlCommand(@"
                        INSERT INTO LO_VACCINE
                            (MaLo, MaVaccine, TinhTrang, HanSuDung, SoLuongNhap, DaSuDung, DonGia)
                        VALUES
                            (@MaLo, @MaVaccine, N'Thành công', @HanSuDung, @SoLuongNhap, 0, @DonGia);",
                                conn, tran))
                            {
                                cmdLo.Parameters.AddWithValue("@MaLo", maLoMoi);
                                cmdLo.Parameters.AddWithValue("@MaVaccine", lo.MaVaccine);
                                cmdLo.Parameters.AddWithValue("@HanSuDung", hanSuDung);
                                cmdLo.Parameters.AddWithValue("@SoLuongNhap", lo.SoLuongNhap);
                                cmdLo.Parameters.AddWithValue("@DonGia", tongTienLo);
                                cmdLo.ExecuteNonQuery();
                            }

                            // Lưu lại để insert CT_PHIEU_NHAP
                            chiTiet.Add(Tuple.Create(maLoMoi, lo.SoLuongNhap, donGia1Lieu));
                            tongTien += tongTienLo;
                        }

                        if (chiTiet.Count == 0)
                            throw new Exception("Không có lô nào hợp lệ để tạo phiếu nhập.");

                        // 3. INSERT PHIEU_NHAP (theo schema anh đưa)
                        int maPN;
                        using (var cmdPN = new SqlCommand(@"
                    INSERT INTO PHIEU_NHAP (NgayNhap, TongTien, MaNV)
                    VALUES (@NgayNhap, @TongTien, @MaNV);
                    SELECT SCOPE_IDENTITY();", conn, tran))
                        {
                            cmdPN.Parameters.AddWithValue("@NgayNhap", ngayNhap.Date);
                            cmdPN.Parameters.AddWithValue("@TongTien", tongTien);
                            cmdPN.Parameters.AddWithValue("@MaNV", maNV);

                            maPN = Convert.ToInt32(cmdPN.ExecuteScalar());
                        }

                        // 4. INSERT CT_PHIEU_NHAP (MaPN, MaLo, DonGia 1 liều)
                        foreach (var ct in chiTiet)
                        {
                            using (var cmdCT = new SqlCommand(@"
                        INSERT INTO CT_PHIEU_NHAP (MaPN, MaLo, DonGia)
                        VALUES (@MaPN, @MaLo, @DonGia);", conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaPN", maPN);
                                cmdCT.Parameters.AddWithValue("@MaLo", ct.Item1);
                                cmdCT.Parameters.AddWithValue("@DonGia", ct.Item3); // đơn giá 1 liều
                                cmdCT.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return maPN;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

    }
}
