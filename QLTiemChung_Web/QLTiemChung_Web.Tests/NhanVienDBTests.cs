using System;
using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;

namespace QLTiemChung_Web.Tests.DBContext
{
    [TestClass]
    public class NhanVienDBTests
    {
        private TransactionScope _scope;
        private NhanVienDB _db;

        [TestInitialize]
        public void Setup()
        {
            // Mỗi test chạy trong 1 transaction, Dispose() = rollback hết
            _scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted
                },
                TransactionScopeAsyncFlowOption.Enabled);

            _db = new NhanVienDB();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _scope?.Dispose();
        }

        /// <summary>
        /// Helper: Tạo một nhân viên mới + tài khoản, dữ liệu “lạ” để dễ nhận ra.
        /// KHÔNG dùng GenerateMaNV để tránh lỗi cast với dữ liệu cũ trong DB.
        /// </summary>
        private NhanVien TaoNhanVienTest(out string username, out int maTK)
        {
            // MaNV: chuỗi 10 ký tự, prefix UT (Unit Test) + số ticks cho khó trùng
            var ticksStr = DateTime.Now.Ticks.ToString();
            var suffix = ticksStr.Substring(Math.Max(0, ticksStr.Length - 8)); // lấy 8 số cuối
            var maNV = "UT" + suffix; // tổng 10 ký tự

            username = "nv_test_" + Guid.NewGuid().ToString("N").Substring(0, 6);

            // Tạo tài khoản nhân viên
            maTK = _db.CreateTaiKhoanNV(username, "123456", null);

            var rand = new Random();
            var nv = new NhanVien
            {
                MaNV = maNV,
                HoTen = "Nhân viên unit test",
                NgaySinh = new DateTime(1990, 1, 1),
                GioiTinh = "Nam",
                SDT = "09" + rand.Next(10000000, 99999999),
                Email = username + "@test.vn",
                DiaChi = "Địa chỉ unit test",
                MaChucVu = null,        // cho phép null
                MaCoSo = null,          // cho phép null
                MaPhong = null,         // cho phép null
                TrangThai = true,
                MaTK = maTK
            };

            var ok = _db.Insert(nv);
            Assert.IsTrue(ok, "Không insert được nhân viên test.");

            return nv;
        }

        // 1. GetAll không ném lỗi và trả về danh sách
        [TestMethod]
        public void GetAll_KhongNemLoi_VaTraVeDanhSach()
        {
            var list = _db.GetAll();

            Assert.IsNotNull(list, "GetAll không được trả về null.");
            Assert.IsInstanceOfType(list, typeof(System.Collections.Generic.List<NhanVien>));
        }

        // 2. Thêm nhân viên mới + tài khoản, lấy lại được bằng GetById
        [TestMethod]
        public void InsertNhanVienMoi_CoTaiKhoan_ThanhCongVaLayDuocBangGetById()
        {
            string username;
            int maTK;
            var nvTao = TaoNhanVienTest(out username, out maTK);

            var nvLay = _db.GetById(nvTao.MaNV);

            Assert.IsNotNull(nvLay, "GetById không trả về nhân viên vừa tạo.");
            Assert.AreEqual(nvTao.MaNV.Trim(), nvLay.MaNV.Trim(), "MaNV không trùng khớp.");
            Assert.AreEqual(nvTao.HoTen, nvLay.HoTen, "Họ tên không trùng khớp.");
            Assert.AreEqual(nvTao.Email, nvLay.Email, "Email không trùng khớp.");
        }

        // 3. Cập nhật nhân viên: đổi số điện thoại + email
        [TestMethod]
        public void UpdateNhanVien_DoiSoDienThoaiVaEmail_ThanhCong()
        {
            string username;
            int maTK;
            var nv = TaoNhanVienTest(out username, out maTK);

            string sdtMoi = "0812345678";
            string emailMoi = "update_" + Guid.NewGuid().ToString("N").Substring(0, 4) + "@test.vn";

            nv.SDT = sdtMoi;
            nv.Email = emailMoi;

            var ok = _db.Update(nv);

            Assert.IsTrue(ok, "Update trả về false.");

            var sauUpdate = _db.GetById(nv.MaNV);

            Assert.IsNotNull(sauUpdate, "GetById sau update trả về null.");
            Assert.AreEqual(sdtMoi, sauUpdate.SDT, "SĐT không được cập nhật.");
            Assert.AreEqual(emailMoi, sauUpdate.Email, "Email không được cập nhật.");
        }

        // 4. Xóa nhân viên: sau khi xóa, GetById trả về null
        [TestMethod]
        public void DeleteNhanVien_SauKhiXoa_GetByIdTraVeNull()
        {
            string username;
            int maTK;
            var nv = TaoNhanVienTest(out username, out maTK);

            var deleted = _db.Delete(nv.MaNV);

            Assert.IsTrue(deleted, "Delete trả về false.");

            var sauXoa = _db.GetById(nv.MaNV);
            Assert.IsNull(sauXoa, "Sau khi xóa, GetById vẫn trả về nhân viên.");
        }

        // 5. SearchNhanVien theo họ tên phải tìm thấy nhân viên vừa tạo
        [TestMethod]
        public void SearchNhanVien_TheoHoTen_TraVeNhanVienMoiTao()
        {
            string username;
            int maTK;
            var nv = TaoNhanVienTest(out username, out maTK);

            var ketQua = _db.SearchNhanVien("unit test", null, null);

            Assert.IsNotNull(ketQua, "SearchNhanVien không được trả về null.");
            Assert.IsTrue(
                ketQua.Exists(x => x.MaNV.Trim() == nv.MaNV.Trim()),
                "SearchNhanVien không tìm thấy nhân viên vừa tạo theo từ khóa."
            );
        }

        // 6. EmailExists sau khi tạo nhân viên mới phải trả về true
        [TestMethod]
        public void EmailExists_SauKhiTaoNhanVienMoi_TraVeTrue()
        {
            string username;
            int maTK;
            var nv = TaoNhanVienTest(out username, out maTK);

            var exists = _db.EmailExists(nv.Email);

            Assert.IsTrue(exists, "EmailExists phải trả về true cho email của nhân viên vừa tạo.");
        }

        // 7. SDTExists sau khi tạo nhân viên mới phải trả về true
        [TestMethod]
        public void SDTExists_SauKhiTaoNhanVienMoi_TraVeTrue()
        {
            string username;
            int maTK;
            var nv = TaoNhanVienTest(out username, out maTK);

            var exists = _db.SDTExists(nv.SDT);

            Assert.IsTrue(exists, "SDTExists phải trả về true cho SĐT của nhân viên vừa tạo.");
        }

        // 8. GetMaNVByUsername sau khi tạo NV + TK phải trả về đúng MaNV
        [TestMethod]
        public void GetMaNVByUsername_SauKhiTaoNhanVienCoTaiKhoan_TraVeDungMaNV()
        {
            string username;
            int maTK;
            var nv = TaoNhanVienTest(out username, out maTK);

            var maNVLay = _db.GetMaNVByUsername(username);

            Assert.IsNotNull(maNVLay, "GetMaNVByUsername trả về null.");
            Assert.AreEqual(nv.MaNV.Trim(), maNVLay.Trim(), "MaNV trả về không trùng nhân viên vừa tạo.");
        }

        // 9. GetAllChucVu không ném lỗi, trả về list (có thể rỗng nếu DB chưa có)
        [TestMethod]
        public void GetAllChucVu_KhongNemLoi_TraVeDanhSach()
        {
            var list = _db.GetAllChucVu();

            Assert.IsNotNull(list, "GetAllChucVu không được trả về null.");
            // Không assert Count > 0 vì phụ thuộc dữ liệu thực tế
        }

        // 10. GetAllCoSoTiem không ném lỗi, trả về list (có thể rỗng nếu DB chưa có)
        [TestMethod]
        public void GetAllCoSoTiem_KhongNemLoi_TraVeDanhSach()
        {
            var list = _db.GetAllCoSoTiem();

            Assert.IsNotNull(list, "GetAllCoSoTiem không được trả về null.");
            // Không assert Count > 0 vì phụ thuộc dữ liệu thực tế
        }
    }
}
