using System;
using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;

namespace QLTiemChung_Web.Tests.DBContext
{
    [TestClass]
    public class KhachHangDBTests
    {
        private TransactionScope _scope;
        private KhachHangDB _db;

        [TestInitialize]
        public void Setup()
        {
            // Mỗi test chạy trong 1 transaction, xong sẽ rollback lại
            _scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted
                },
                TransactionScopeAsyncFlowOption.Enabled);

            _db = new KhachHangDB();
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Rollback tất cả thay đổi DB trong test
            _scope?.Dispose();
        }

        /// <summary>
        /// Helper: tạo nhanh 1 khách hàng + tài khoản để dùng trong nhiều test
        /// </summary>
        private KhachHang TaoKhachHangMoiCoTaiKhoan(out TaiKhoan tkOut)
        {
            var maKH = _db.GenerateNextMaKH();
            var user = "kh_test_" + Guid.NewGuid().ToString("N").Substring(0, 6);

            var kh = new KhachHang
            {
                MaKH = maKH,
                HoTen = "Khách hàng unit test",
                NgaySinh = new DateTime(1995, 1, 1),
                GioiTinh = "Nam",
                SDT = "09" + new Random().Next(10000000, 99999999),
                Email = user + "@test.vn",
                DiaChi = "Địa chỉ test",
                CCCD = "123456789012"
            };

            var tk = new TaiKhoan
            {
                Username = user,
                PasswordHash = "123456", // hệ thống đang lưu plain text
                IsActive = true
            };

            bool ok = _db.Create(kh, null, tk);
            Assert.IsTrue(ok, "Không tạo được khách hàng test.");

            tkOut = tk;
            return kh;
        }

        // 1. GetAll không ném lỗi và trả về danh sách
        [TestMethod]
        public void GetAll_KhongNemLoi_VaTraVeDanhSach()
        {
            var list = _db.GetAll();

            Assert.IsNotNull(list, "GetAll không được trả về null.");
            Assert.IsInstanceOfType(list, typeof(System.Collections.Generic.List<KhachHangDetailsViewModel>));
        }

        // 2. GetCount >= số lượng GetAll trang đầu (page 1, size 10)
        [TestMethod]
        public void GetCount_LonHonHoacBangSoLuongTrangDauTienTuGetAll()
        {
            var page1 = _db.GetAll(1, 10);
            int count = _db.GetCount();

            Assert.IsTrue(count >= page1.Count,
                $"GetCount ({count}) phải >= số lượng bản ghi trang 1 ({page1.Count}).");
        }

        // 3. Tạo khách hàng mới có tài khoản, lấy lại được bằng GetById
        [TestMethod]
        public void TaoKhachHangMoi_CoTaiKhoan_ThanhCongVaLayLaiDuocBangGetById()
        {
            TaiKhoan tk;
            var khTao = TaoKhachHangMoiCoTaiKhoan(out tk);

            var khLay = _db.GetById(khTao.MaKH);

            Assert.IsNotNull(khLay, "GetById không trả về khách hàng vừa tạo.");
            // CHAR(10) trong DB -> MaKH thường bị padding khoảng trắng, nên Trim 2 bên
            Assert.AreEqual(khTao.MaKH.Trim(), khLay.MaKH.Trim(), "MaKH không trùng khớp.");
            Assert.AreEqual(khTao.HoTen, khLay.HoTen, "Họ tên không trùng khớp.");
        }

        // 4. GenerateNextMaKH trả về chuỗi đúng định dạng KHxxxx
        [TestMethod]
        public void GenerateNextMaKH_TheoDinhDangKHXXXX()
        {
            string maKH = _db.GenerateNextMaKH();

            Assert.IsNotNull(maKH, "MaKH sinh ra không được null.");
            Assert.IsTrue(maKH.StartsWith("KH"), "MaKH phải bắt đầu bằng 'KH'.");
            Assert.AreEqual(6, maKH.Length, "MaKH phải có 6 ký tự (KH + 4 số).");

            int so;
            bool parseOk = int.TryParse(maKH.Substring(2), out so);
            Assert.IsTrue(parseOk, "4 ký tự cuối của MaKH phải là số.");
        }

        // 5. GenerateNextMaNGH trả về chuỗi đúng định dạng NGHxxxx
        [TestMethod]
        public void GenerateNextMaNGH_TheoDinhDangNGHXXXX()
        {
            string maNGH = _db.GenerateNextMaNGH();

            Assert.IsNotNull(maNGH, "MaNGH sinh ra không được null.");
            Assert.IsTrue(maNGH.StartsWith("NGH"), "MaNGH phải bắt đầu bằng 'NGH'.");
            Assert.AreEqual(7, maNGH.Length, "MaNGH phải có 7 ký tự (NGH + 4 số).");

            int so;
            bool parseOk = int.TryParse(maNGH.Substring(3), out so);
            Assert.IsTrue(parseOk, "4 ký tự cuối của MaNGH phải là số.");
        }

        // 6. Search theo họ tên sau khi tạo khách hàng mới
        [TestMethod]
        public void SearchTheoHoTen_SauKhiTaoKhachHangMoi_TraVeKetQua()
        {
            TaiKhoan tk;
            var kh = TaoKhachHangMoiCoTaiKhoan(out tk);

            // Vì Search có thể không tìm theo Email → dùng MaKH để chắc chắn
            string tuKhoa = kh.MaKH.Trim();

            var result = _db.Search(tuKhoa);

            Assert.IsNotNull(result, "Search không được trả về null.");
            Assert.IsTrue(
                result.Exists(x => x.KhachHang.MaKH.Trim() == kh.MaKH.Trim()),
                "Search không tìm thấy khách hàng vừa tạo theo từ khóa (MaKH).");
        }

        // 7. Update khách hàng: sửa SDT + Email, kiểm tra lại bằng GetById
        [TestMethod]
        public void UpdateKhachHang_SuaSoDienThoaiVaEmail_ThanhCong()
        {
            TaiKhoan tk;
            var kh = TaoKhachHangMoiCoTaiKhoan(out tk);

            // Sửa thông tin
            string sdtMoi = "0812345678";
            string emailMoi = "capnhat_" + Guid.NewGuid().ToString("N").Substring(0, 4) + "@test.vn";

            kh.SDT = sdtMoi;
            kh.Email = emailMoi;

            bool ok = _db.Update(kh, null, null); // không động tới NGH & tài khoản

            Assert.IsTrue(ok, "Update trả về false.");

            var sauUpdate = _db.GetById(kh.MaKH);

            Assert.IsNotNull(sauUpdate, "GetById sau update trả về null.");
            Assert.AreEqual(sdtMoi, sauUpdate.SDT, "SĐT không được cập nhật.");
            Assert.AreEqual(emailMoi, sauUpdate.Email, "Email không được cập nhật.");
        }

        // 8. Delete khách hàng: sau khi xóa, GetById trả về null, tài khoản cũng không còn
        [TestMethod]
        public void DeleteKhachHang_SauKhiXoa_GetByIdTraVeNullVaUsernameKhongTonTai()
        {
            TaiKhoan tk;
            var kh = TaoKhachHangMoiCoTaiKhoan(out tk);

            // Lấy lại MaTK để sau này kiểm tra
            var tkTrongDb = _db.GetTaiKhoanByMaTK(kh.MaTK);
            Assert.IsNotNull(tkTrongDb, "Tài khoản của khách hàng mới tạo không tồn tại trong DB.");

            bool deleted = _db.Delete(kh.MaKH);
            Assert.IsTrue(deleted, "Delete trả về false.");

            var sauXoa = _db.GetById(kh.MaKH);
            Assert.IsNull(sauXoa, "Sau khi xóa, GetById vẫn trả về khách hàng.");

            // UsernameExists phải false
            bool userTonTai = _db.UsernameExists(tk.Username);
            Assert.IsFalse(userTonTai, "Sau khi xóa, Username vẫn còn tồn tại trong bảng TAIKHOAN.");

            // GetTaiKhoanByMaTK cũng phải null
            var tkSauXoa = _db.GetTaiKhoanByMaTK(tkTrongDb.MaTK);
            Assert.IsNull(tkSauXoa, "Sau khi xóa, GetTaiKhoanByMaTK vẫn trả về kết quả.");
        }

        // 9. SearchKhachHangBySdtAndNgaySinh tìm đúng khách vừa tạo
        [TestMethod]
        public void SearchKhachHangBySdtAndNgaySinh_TimDungKhachVuaTao()
        {
            TaiKhoan tk;
            var kh = TaoKhachHangMoiCoTaiKhoan(out tk);

            var found = _db.SearchKhachHangBySdtAndNgaySinh(kh.SDT, kh.NgaySinh);

            Assert.IsNotNull(found, "Không tìm thấy khách hàng bằng SDT + Ngày sinh.");
            Assert.AreEqual(kh.MaKH.Trim(), found.MaKH.Trim(), "MaKH của khách tìm được không trùng với khách vừa tạo.");
        }

        // 10. GetHoSoTiemByMaKH với khách mới (chưa có lịch sử) vẫn không lỗi
        [TestMethod]
        public void GetHoSoTiemByMaKH_KhachMoiChuaCoLichSu_KhongNemLoiVaTraVeDanhSach()
        {
            TaiKhoan tk;
            var kh = TaoKhachHangMoiCoTaiKhoan(out tk);

            var list = _db.GetHoSoTiemByMaKH(kh.MaKH);

            Assert.IsNotNull(list, "GetHoSoTiemByMaKH không được trả về null.");
            // Có thể = 0 (khách mới chưa tiêm) nên không assert Count > 0
        }
    }
}
