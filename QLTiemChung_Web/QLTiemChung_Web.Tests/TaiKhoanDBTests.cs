using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Transactions;

namespace QLTiemChung_Web.Tests.DBContext
{
    [TestClass]
    public class TaiKhoanDBTests
    {
        private TransactionScope _scope;
        private TaiKhoanDB _db = new TaiKhoanDB();

        [TestInitialize]
        public void Setup()
        {
            _scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
                TransactionScopeAsyncFlowOption.Enabled);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _scope.Dispose();
        }

        // ============================================================
        // 1. Tạo tài khoản + KH thành công
        // ============================================================
        [TestMethod]
        public void RegisterKhachHang_TaoMoiThanhCong()
        {
            var model = new KhachHangRegisterModel
            {
                HoTen = "Test KH",
                SDT = "09" + new Random().Next(10000000, 99999999),
                Email = "test" + Guid.NewGuid().ToString("N").Substring(0, 6) + "@gmail.com",
                Password = "123456"
            };

            bool ok = _db.RegisterKhachHang(model);
            Assert.IsTrue(ok, "Đăng ký khách hàng thất bại.");
        }

        // ============================================================
        // 2. Đăng ký trùng SĐT → phải báo lỗi
        // ============================================================
        [TestMethod]
        public void RegisterKhachHang_SDTTrung_Fail()
        {
            var phone = "091" + new Random().Next(1000000, 9999999);

            var m1 = new KhachHangRegisterModel
            {
                HoTen = "KH1",
                SDT = phone,
                Email = "a" + Guid.NewGuid().ToString("N").Substring(0, 5) + "@gmail.com",
                Password = "111111"
            };
            var m2 = new KhachHangRegisterModel
            {
                HoTen = "KH2",
                SDT = phone,     // trùng SDT
                Email = "b" + Guid.NewGuid().ToString("N").Substring(0, 5) + "@gmail.com",
                Password = "222222"
            };

            _db.RegisterKhachHang(m1);
            Assert.ThrowsException<Exception>(() => _db.RegisterKhachHang(m2));
        }

        // ============================================================
        // 3. IsEmployeePhone – trả về false khi số mới
        // ============================================================
        [TestMethod]
        public void IsEmployeePhone_SDTMoi_TraVeFalse()
        {
            string sdt = "097" + new Random().Next(1000000, 9999999);
            bool result = _db.IsEmployeePhone(sdt);
            Assert.IsFalse(result);
        }

        // ============================================================
        // 4. AuthenticateUser – đăng nhập KH thành công
        // ============================================================
        [TestMethod]
        public void AuthenticateUser_KhachHangThanhCong()
        {
            var model = new KhachHangRegisterModel
            {
                HoTen = "KH Login Test",
                SDT = "098" + new Random().Next(1000000, 9999999),
                Email = "login" + Guid.NewGuid().ToString("N").Substring(0, 5) + "@gmail.com",
                Password = "abc123"
            };

            _db.RegisterKhachHang(model);

            var user = _db.AuthenticateUser(model.SDT, model.Password);

            Assert.IsNotNull(user, "Đăng nhập thất bại.");
            Assert.IsInstanceOfType(user, typeof(KhachHangAuthInfo));
        }

        // ============================================================
        // 5. AuthenticateUser – sai mật khẩu → null
        // ============================================================
        [TestMethod]
        public void AuthenticateUser_SaiMatKhau_TraVeNull()
        {
            var model = new KhachHangRegisterModel
            {
                HoTen = "KH Wrong Pass",
                SDT = "090" + new Random().Next(1000000, 9999999),
                Email = "wrong" + Guid.NewGuid().ToString("N").Substring(0, 5) + "@gmail.com",
                Password = "abc456"
            };

            _db.RegisterKhachHang(model);

            var user = _db.AuthenticateUser(model.SDT, "matkhau_sai");

            Assert.IsNull(user, "Sai mật khẩu nhưng Authenticate trả về user.");
        }

        // ============================================================
        // 6. IsRegistrationInfoExists kiểm tra đúng khi thông tin mới
        // ============================================================
        [TestMethod]
        public void IsRegistrationInfoExists_ThongTinMoi_TraVeFalse()
        {
            string sdt = "093" + new Random().Next(1000000, 9999999);
            string email = "info" + Guid.NewGuid().ToString("N").Substring(0, 5) + "@gmail.com";

            bool exists = _db.IsRegistrationInfoExists(sdt, email);
            Assert.IsFalse(exists);
        }

        // ============================================================
        // 7. IsRegistrationInfoExists – sau khi đăng ký phải trả về true
        // ============================================================
        [TestMethod]
        public void IsRegistrationInfoExists_SauDangKy_TraVeTrue()
        {
            var model = new KhachHangRegisterModel
            {
                HoTen = "KH Exists",
                SDT = "094" + new Random().Next(1000000, 9999999),
                Email = "ex" + Guid.NewGuid().ToString("N").Substring(0, 5) + "@gmail.com",
                Password = "999999"
            };

            _db.RegisterKhachHang(model);

            bool exists = _db.IsRegistrationInfoExists(model.SDT, model.Email);
            Assert.IsTrue(exists);
        }

        // ============================================================
        // 8. AuthenticateUser – username không tồn tại → null
        // ============================================================
        [TestMethod]
        public void AuthenticateUser_UsernameKhongTonTai_TraVeNull()
        {
            var user = _db.AuthenticateUser("khong_ton_tai", "123");
            Assert.IsNull(user);
        }
    }
}
