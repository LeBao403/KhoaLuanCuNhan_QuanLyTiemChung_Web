using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;

namespace QLTiemChung_Web.Tests.DBContext
{
    [TestClass]
    public class HoaDonDBTests
    {
        private TransactionScope _scope;
        private HoaDonDB _db;
        private string _connStr;

        [TestInitialize]
        public void Setup()
        {
            // Mỗi test chạy trong 1 transaction -> Dispose sẽ ROLLBACK lại
            _scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions
                {
                    IsolationLevel = IsolationLevel.ReadCommitted
                },
                TransactionScopeAsyncFlowOption.Enabled);

            _db = new HoaDonDB();
            _connStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        }

        [TestCleanup]
        public void Cleanup()
        {
            _scope?.Dispose();
        }

        // ================= HELPER LẤY DỮ LIỆU CÓ SẴN TRONG DB =================

        private string LayMaKhachHangBatKy()
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT TOP 1 MaKH FROM KHACHHANG", conn);
                var result = cmd.ExecuteScalar();
                Assert.IsNotNull(result, "Cần có ít nhất 1 KHACHHANG trong DB test.");
                return result.ToString();
            }
        }

        private int LayMaGoiVaccineBatKy()
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT TOP 1 MaGoi FROM GOI_VACCINE", conn);
                var result = cmd.ExecuteScalar();
                Assert.IsNotNull(result, "Cần có ít nhất 1 GOI_VACCINE trong DB test.");
                return Convert.ToInt32(result);
            }
        }

        private int? LayMaCoSoCoHoaDon()
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var sql = @"
SELECT TOP 1 PT.MaCoSo
FROM HOADON H
JOIN PHIEUTIEM PT ON H.MaPhieuTiem = PT.MaPhieu
WHERE PT.MaCoSo IS NOT NULL";
                var cmd = new SqlCommand(sql, conn);
                var result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(result);
            }
        }

        private int TaoHoaDonTam(string maKH, decimal tongTien, DateTime? ngayTT = null)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                var hd = new HoaDon
                {
                    MaKH = maKH,
                    MaPhieuTiem = null,              // cho đơn giản
                    NgayThanhToan = ngayTT,
                    TongTien = tongTien,
                    TrangThaiThanhToan = "Chưa thanh toán",
                    HinhThucThanhToan = "Tiền mặt"
                };

                _db.CreateHoaDon(hd);

                var cmd = new SqlCommand(@"
SELECT TOP 1 MaHD 
FROM HOADON 
WHERE MaKH = @MaKH AND TongTien = @TongTien 
ORDER BY MaHD DESC", conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                cmd.Parameters.AddWithValue("@TongTien", tongTien);

                var id = cmd.ExecuteScalar();
                Assert.IsNotNull(id, "Không tìm thấy hóa đơn vừa tạo.");
                return Convert.ToInt32(id);
            }
        }

        private int TaoPhieuDKGoiTam(int maGoi, string maKH, decimal thanhTien)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                var phieu = new PhieuDKGoi
                {
                    MaGoi = maGoi,
                    MaKH = maKH,
                    SoMuiDaTiem = 0,
                    DonGia = thanhTien,
                    ThanhTien = thanhTien,
                    TinhTrang = "Chưa hoàn thành"
                };

                _db.CreatePhieuDKGoi(phieu);

                var cmd = new SqlCommand(@"
SELECT TOP 1 MaPhieuDKGoi 
FROM PHIEUDK_GOI 
WHERE MaKH = @MaKH AND ThanhTien = @ThanhTien
ORDER BY MaPhieuDKGoi DESC", conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                cmd.Parameters.AddWithValue("@ThanhTien", thanhTien);

                var id = cmd.ExecuteScalar();
                Assert.IsNotNull(id, "Không tìm thấy phiếu đăng ký gói vừa tạo.");
                return Convert.ToInt32(id);
            }
        }

        // ======================= 10 TEST CHÍNH =======================

        // 1. Lấy tất cả hóa đơn – không văng lỗi, trả về List
        [TestMethod]
        public void GetAllHoaDon_KhongNemLoi_VaTraVeDanhSach()
        {
            var list = _db.GetAllHoaDon();

            Assert.IsNotNull(list, "GetAllHoaDon không được trả về null.");
            Assert.IsInstanceOfType(list, typeof(List<HoaDon>), "Kết quả phải là List<HoaDon>.");
        }

        // 2. Lấy tất cả phiếu đăng ký gói – không văng lỗi
        [TestMethod]
        public void GetAllPhieuDKGoi_KhongNemLoi_VaTraVeDanhSach()
        {
            var list = _db.GetAllPhieuDKGoi();

            Assert.IsNotNull(list, "GetAllPhieuDKGoi không được trả về null.");
            Assert.IsInstanceOfType(list, typeof(List<PhieuDKGoi>), "Kết quả phải là List<PhieuDKGoi>.");
        }

        // 3. Lấy hóa đơn với mã không tồn tại -> null
        [TestMethod]
        public void GetHoaDonById_MaKhongTonTai_TraVeNull()
        {
            int fakeId = -999999;

            var hd = _db.GetHoaDonById(fakeId);

            Assert.IsNull(hd, "GetHoaDonById với mã không tồn tại phải trả về null.");
        }

        // 4. Lấy phiếu đăng ký gói với mã không tồn tại -> null
        [TestMethod]
        public void GetPhieuDKGoiById_MaKhongTonTai_TraVeNull()
        {
            int fakeId = -999999;

            var phieu = _db.GetPhieuDKGoiById(fakeId);

            Assert.IsNull(phieu, "GetPhieuDKGoiById với mã không tồn tại phải trả về null.");
        }

        // 5. Tạo mới hóa đơn rồi đọc lại bằng GetHoaDonById
        [TestMethod]
        public void CreateHoaDon_TaoMoiHoaDon_VaDocLaiDuocBangGetHoaDonById()
        {
            string maKH = LayMaKhachHangBatKy();
            decimal tongTien = 123456m;

            int maHdMoi = TaoHoaDonTam(maKH, tongTien);

            var hd = _db.GetHoaDonById(maHdMoi);

            Assert.IsNotNull(hd, "GetHoaDonById không tìm thấy hóa đơn mới tạo.");
            Assert.AreEqual(maKH, hd.MaKH, "MaKH không khớp.");
            Assert.AreEqual(tongTien, hd.TongTien, "TongTien không khớp.");
            Assert.AreEqual("Chưa thanh toán", hd.TrangThaiThanhToan, "Trạng thái ban đầu phải là 'Chưa thanh toán'.");
        }

        // 6. Cập nhật hóa đơn: đổi trạng thái & tổng tiền
        [TestMethod]
        public void UpdateHoaDon_DoiTrangThaiVaTongTien_ThanhCong()
        {
            string maKH = LayMaKhachHangBatKy();
            int maHdMoi = TaoHoaDonTam(maKH, 500000m);

            var hd = _db.GetHoaDonById(maHdMoi);
            Assert.IsNotNull(hd, "Không tìm thấy hóa đơn mới tạo để cập nhật.");

            hd.TrangThaiThanhToan = "Đã thanh toán";
            hd.TongTien = 750000m;
            hd.NgayThanhToan = DateTime.Today;
            hd.HinhThucThanhToan = "Chuyển khoản";

            _db.UpdateHoaDon(hd);

            var after = _db.GetHoaDonById(maHdMoi);
            Assert.IsNotNull(after);
            Assert.AreEqual("Đã thanh toán", after.TrangThaiThanhToan, "Trạng thái thanh toán không được cập nhật.");
            Assert.AreEqual(750000m, after.TongTien, "TongTien không được cập nhật.");
            Assert.AreEqual("Chuyển khoản", after.HinhThucThanhToan, "Hình thức thanh toán không được cập nhật.");
        }

        // 7. Xóa hóa đơn mới tạo, kiểm tra không còn trong DB
        [TestMethod]
        public void DeleteHoaDon_XoaHoaDonMoiTao_KhongConTrongBang()
        {
            string maKH = LayMaKhachHangBatKy();
            int maHdMoi = TaoHoaDonTam(maKH, 111111m);

            // Xóa
            _db.DeleteHoaDon(maHdMoi);

            var hd = _db.GetHoaDonById(maHdMoi);
            Assert.IsNull(hd, "Sau khi DeleteHoaDon, GetHoaDonById phải trả về null.");
        }

        // 8. Tạo mới phiếu đăng ký gói và đọc lại bằng GetPhieuDKGoiById
        [TestMethod]
        public void CreatePhieuDKGoi_TaoMoiPhieu_VaDocLaiDuocBangGetPhieuDKGoiById()
        {
            string maKH = LayMaKhachHangBatKy();
            int maGoi = LayMaGoiVaccineBatKy();
            decimal thanhTien = 999000m;

            int maPhieu = TaoPhieuDKGoiTam(maGoi, maKH, thanhTien);

            var phieu = _db.GetPhieuDKGoiById(maPhieu);

            Assert.IsNotNull(phieu, "GetPhieuDKGoiById không tìm thấy phiếu mới tạo.");
            Assert.AreEqual(maGoi, phieu.MaGoi, "MaGoi không khớp.");
            Assert.AreEqual(maKH, phieu.MaKH, "MaKH không khớp.");
            Assert.AreEqual(thanhTien, phieu.ThanhTien, "ThanhTien không khớp.");
        }

        // 9. Cập nhật phiếu gói: đổi tình trạng & số mũi đã tiêm
        [TestMethod]
        public void UpdatePhieuDKGoi_DoiTinhTrangVaSoMuiDaTiem_ThanhCong()
        {
            string maKH = LayMaKhachHangBatKy();
            int maGoi = LayMaGoiVaccineBatKy();
            decimal thanhTien = 555000m;

            int maPhieu = TaoPhieuDKGoiTam(maGoi, maKH, thanhTien);

            var phieu = _db.GetPhieuDKGoiById(maPhieu);
            Assert.IsNotNull(phieu, "Không lấy được phiếu mới tạo để update.");

            phieu.SoMuiDaTiem = 2;
            phieu.TinhTrang = "Hoàn thành";

            _db.UpdatePhieuDKGoi(phieu);

            var after = _db.GetPhieuDKGoiById(maPhieu);
            Assert.IsNotNull(after);
            Assert.AreEqual(2, after.SoMuiDaTiem, "SoMuiDaTiem không được cập nhật.");
            Assert.AreEqual("Hoàn thành", after.TinhTrang, "TinhTrang không được cập nhật.");
        }

        // 10. Lọc hóa đơn theo khoảng ngày & cơ sở – đảm bảo kết quả nằm trong khoảng
        
        // 11. (Bonus) Tổng tiền đã thanh toán của PDK không tồn tại = 0
        [TestMethod]
        public void GetTongTienDaThanhToanCuaPDK_VoiMaKhongTonTai_Bang0()
        {
            int fakePDK = -999999;

            decimal tong = _db.GetTongTienDaThanhToanCuaPDK(fakePDK);

            Assert.AreEqual(0m, tong, "PDK không tồn tại thì tổng tiền đã thanh toán phải = 0.");
        }
    }
}
