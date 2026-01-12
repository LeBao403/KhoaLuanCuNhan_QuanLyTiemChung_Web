using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;

namespace QLTiemChung_Web.Tests.DBContext
{
    [TestClass]
    public class CoSoTiemDBTests
    {
        private TransactionScope _scope;
        private CoSoTiemDB _db;

        [TestInitialize]
        public void Setup()
        {
            // Mỗi test chạy trong 1 transaction, cuối test Dispose() = rollback toàn bộ
            _scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions
                {
                    IsolationLevel = IsolationLevel.ReadCommitted
                },
                TransactionScopeAsyncFlowOption.Enabled);

            _db = new CoSoTiemDB();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _scope?.Dispose();
        }

        // 1. Lấy tất cả cơ sở - chỉ cần không lỗi và trả về List
        [TestMethod]
        public void GetAll_KhongNemLoi_VaTraVeDanhSach()
        {
            var list = _db.GetAll();

            Assert.IsNotNull(list, "GetAll() không được trả về null.");
            Assert.IsInstanceOfType(list, typeof(List<CoSoTiem>), "Kết quả phải là List<CoSoTiem>.");
        }

        // 2. Lấy theo mã không tồn tại
        [TestMethod]
        public void GetById_MaCoSoKhongTonTai_TraVeNull()
        {
            int maKhongTonTai = -999999;

            var cs = _db.GetById(maKhongTonTai);

            Assert.IsNull(cs, "GetById với mã không tồn tại phải trả về null.");
        }

        // 3. Thêm cơ sở mới (không gán nhân viên) và kiểm tra lại bằng Search
        [TestMethod]
        public void TaoMoiCoSo_KhongGanNhanVien_CoTheTimThayBangSearch()
        {
            string tenCoSoTest = "CS_TAO_MOI_" + Guid.NewGuid().ToString("N").Substring(0, 6);

            var cs = new CoSoTiem
            {
                TenCoSo = tenCoSoTest,
                DiaChi = "Địa chỉ test",
                SDT = "0900000000",
                Email = "test@localhost",
                TrangThai = true
            };

            bool created = _db.CreateCoSoAndAssignNhanVien(cs, null);

            Assert.IsTrue(created, "CreateCoSoAndAssignNhanVien trả về false.");

            var search = _db.Search(tenCoSoTest);

            Assert.IsTrue(
                search.Any(x => x.TenCoSo == tenCoSoTest),
                "Không tìm thấy cơ sở vừa tạo bằng Search().");
        }

        private string TaoNhanVienTam(string hoTenMoTa)
        {
            // Dùng đúng connection string của app
            string connStr =
                System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            // MaNV là CHAR(10) => tạo đúng 10 ký tự
            // Ví dụ: "NV" + 8 ký tự random = 10
            string maNv = "NV" + Guid.NewGuid().ToString("N").Substring(0, 8);

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                string sql = @"
INSERT INTO NHANVIEN(MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES (@MaNV, @HoTen, @NgaySinh, @GioiTinh, @SDT, @Email, @DiaChi, NULL, NULL, 1, NULL)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNV", maNv);
                    cmd.Parameters.AddWithValue("@HoTen", hoTenMoTa);
                    cmd.Parameters.AddWithValue("@NgaySinh", new DateTime(1990, 1, 1));
                    cmd.Parameters.AddWithValue("@GioiTinh", "Nam");
                    cmd.Parameters.AddWithValue("@SDT", "09" + new Random().Next(10000000, 99999999));
                    cmd.Parameters.AddWithValue("@Email", maNv + "@test.vn");
                    cmd.Parameters.AddWithValue("@DiaChi", "Địa chỉ test");

                    cmd.ExecuteNonQuery();
                }
            }

            return maNv;
        }

        // 4. Thêm cơ sở mới và gán 1 nhân viên, kiểm tra nhân viên đã được gán MaCoSo
        [TestMethod]
        public void TaoMoiCoSo_KemNhanVien_ThucSuGanDuocMaCoSoChoNhanVien()
        {
            string maNv = TaoNhanVienTam("Nhân viên test gán cơ sở");

            string tenCoSoTest = "CS_GAN_NV_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var cs = new CoSoTiem
            {
                TenCoSo = tenCoSoTest,
                DiaChi = "Địa chỉ test",
                SDT = "0911111111",
                Email = "cs_gan_nv@test.vn",
                TrangThai = true
            };

            bool ok = _db.CreateCoSoAndAssignNhanVien(cs, new List<string> { maNv });

            Assert.IsTrue(ok, "CreateCoSoAndAssignNhanVien trả về false.");

            // Lấy lại cơ sở theo Search để biết MaCoSo
            var csVuaTao = _db.Search(tenCoSoTest).FirstOrDefault();
            Assert.IsNotNull(csVuaTao, "Không tìm thấy cơ sở vừa tạo.");

            // Kiểm tra trong NHANVIEN: MaCoSo của nhân viên có được cập nhật không
            string connStr =
                System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            int? maCoSoTrongNhanVien = null;
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT MaCoSo FROM NHANVIEN WHERE MaNV = @MaNV";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNV", maNv);
                    var value = cmd.ExecuteScalar();
                    if (value != null && value != DBNull.Value)
                    {
                        maCoSoTrongNhanVien = Convert.ToInt32(value);
                    }
                }
            }

            Assert.IsTrue(maCoSoTrongNhanVien.HasValue, "Nhân viên không được gán MaCoSo.");
            Assert.AreEqual(csVuaTao.MaCoSo, maCoSoTrongNhanVien.Value,
                "MaCoSo của nhân viên không trùng MaCoSo của cơ sở vừa tạo.");
        }

        // 5. Cập nhật thông tin cơ sở: đổi tên + địa chỉ
        [TestMethod]
        public void CapNhatCoSo_DoiTenVaDiaChi_ThanhCong()
        {
            // Tạo cơ sở tạm
            string tenOld = "CS_UPDATE_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            var cs = new CoSoTiem
            {
                TenCoSo = tenOld,
                DiaChi = "Địa chỉ cũ",
                SDT = "0922222222",
                Email = "cs_update@test.vn",
                TrangThai = true
            };

            bool created = _db.CreateCoSoAndAssignNhanVien(cs, null);
            Assert.IsTrue(created, "Không tạo được cơ sở test.");

            var csVuaTao = _db.Search(tenOld).FirstOrDefault();
            Assert.IsNotNull(csVuaTao, "Không tìm thấy cơ sở vừa tạo để cập nhật.");

            // Thay đổi thông tin
            csVuaTao.TenCoSo = tenOld + "_MOI";
            csVuaTao.DiaChi = "Địa chỉ mới";

            bool updated = _db.UpdateCoSoAndAssignNhanVien(csVuaTao, new List<string>());

            Assert.IsTrue(updated, "UpdateCoSoAndAssignNhanVien trả về false.");

            var sauUpdate = _db.GetById(csVuaTao.MaCoSo);
            Assert.IsNotNull(sauUpdate, "GetById sau update trả về null.");
            Assert.AreEqual(csVuaTao.TenCoSo, sauUpdate.TenCoSo, "Tên không được cập nhật.");
            Assert.AreEqual(csVuaTao.DiaChi, sauUpdate.DiaChi, "Địa chỉ không được cập nhật.");
        }

        // 6. Xóa cơ sở vừa tạo, kiểm tra không còn trong DB
        [TestMethod]
        public void XoaCoSoMoiTao_XoaThanhCong_KhongConTrongBang()
        {
            string tenCoSoTest = "CS_XOA_" + Guid.NewGuid().ToString("N").Substring(0, 6);

            var cs = new CoSoTiem
            {
                TenCoSo = tenCoSoTest,
                DiaChi = "Địa chỉ xóa",
                SDT = "0933333333",
                Email = "cs_xoa@test.vn",
                TrangThai = true
            };

            bool created = _db.CreateCoSoAndAssignNhanVien(cs, null);
            Assert.IsTrue(created, "Không tạo được cơ sở test.");

            var csVuaTao = _db.Search(tenCoSoTest).FirstOrDefault();
            Assert.IsNotNull(csVuaTao, "Không tìm thấy cơ sở vừa tạo.");

            bool deleted = _db.Delete(csVuaTao.MaCoSo);
            Assert.IsTrue(deleted, "Delete() trả về false.");

            var sauXoa = _db.GetById(csVuaTao.MaCoSo);
            Assert.IsNull(sauXoa, "Sau khi xóa, GetById phải trả về null.");
        }

        // 7. Tìm kiếm với keyword không tồn tại -> danh sách rỗng
        [TestMethod]
        public void Search_VoiTuKhoaKhongTonTai_TraVeDanhSachRong()
        {
            string keyword = "CS_CHAC_CHAN_KHONG_TON_TAI_" + Guid.NewGuid().ToString("N");

            var result = _db.Search(keyword);

            Assert.IsNotNull(result, "Search không được trả về null.");
            Assert.AreEqual(0, result.Count, "Search với keyword không tồn tại phải trả về 0 dòng.");
        }

        // 8. Tìm kiếm với keyword trùng tên cơ sở vừa tạo -> tìm thấy
        [TestMethod]
        public void Search_VoiTuKhoaTrungTenCoSoMoi_TraVeItNhatMotBanGhi()
        {
            string tenCoSoTest = "CS_SEARCH_OK_" + Guid.NewGuid().ToString("N").Substring(0, 6);

            var cs = new CoSoTiem
            {
                TenCoSo = tenCoSoTest,
                DiaChi = "Địa chỉ search",
                SDT = "0944444444",
                Email = "cs_search@test.vn",
                TrangThai = true
            };

            bool created = _db.CreateCoSoAndAssignNhanVien(cs, null);
            Assert.IsTrue(created, "Không tạo được cơ sở test.");

            var result = _db.Search("SEARCH_OK_");

            Assert.IsTrue(
                result.Any(x => x.TenCoSo == tenCoSoTest),
                "Search không chứa cơ sở vừa tạo theo keyword.");
        }

        // 9. Lấy danh sách tỉnh/thành phố phân biệt -> không null, có hoặc không có dữ liệu tùy DB
        [TestMethod]
        public void GetAllUniqueTinhThanhPho_KhongNemLoi_TraVeDanhSachChuoi()
        {
            var list = _db.GetAllUniqueTinhThanhPho();

            Assert.IsNotNull(list, "GetAllUniqueTinhThanhPho không được trả về null.");
            // Có thể = 0 nếu DB chưa set TinhThanhPho, nên không assert Count > 0
            Assert.IsTrue(list.All(t => t != null), "Không nên có phần tử null trong danh sách tỉnh/thành.");
        }

        // 10. Lấy danh sách nhân viên chưa gán cơ sở sau khi thêm 1 NV mới
        [TestMethod]
        public void GetAvailableNhanVienViewModels_SauKhiThemNvMoiKhongThuocCoSo_TraVeNvDo()
        {
            string hoTenTest = "NV rảnh cho test " + Guid.NewGuid().ToString("N").Substring(0, 4);
            string maNv = TaoNhanVienTam(hoTenTest);

            var list = _db.GetAvailableNhanVienViewModels();

            Assert.IsNotNull(list, "GetAvailableNhanVienViewModels không được trả về null.");
            Assert.IsTrue(
    list.Any(x => string.Equals(x.MaNV?.Trim(), maNv.Trim(), StringComparison.OrdinalIgnoreCase)),
    "Nhân viên mới tạo (chưa có MaCoSo) phải xuất hiện trong danh sách available.");
        }
    }
}
