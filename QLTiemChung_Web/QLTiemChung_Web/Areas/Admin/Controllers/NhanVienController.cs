using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Admin.Controllers
{
    public class NhanVienController : BaseAdminController
    {
        private readonly NhanVienDB db = new NhanVienDB();

        public ActionResult DanhSachNhanVien(int page = 1, string keyword = "", int? maChucVu = null, int? maCoSo = null)
        {
            int pageSize = 15;
            try
            {
                // Tải danh sách lọc
                ViewBag.ChucVuList = db.GetAllChucVu();
                ViewBag.CoSoTiemList = db.GetAllCoSoTiem();

                // Lấy dữ liệu Nhân viên đã lọc
                var allItems = db.SearchNhanVien(keyword, maChucVu, maCoSo);

                int totalCount = allItems.Count();
                var dsNhanVien = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                // Truyền thông tin lọc/phân trang
                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalCount = totalCount;
                ViewBag.CurrentKeyword = keyword;
                ViewBag.CurrentMaChucVu = maChucVu;
                ViewBag.CurrentMaCoSo = maCoSo;

                return View(dsNhanVien);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi khi tải danh sách nhân viên: " + ex.Message;
                // Trả về View với danh sách lọc để tránh lỗi Null Reference
                ViewBag.ChucVuList = db.GetAllChucVu();
                ViewBag.CoSoTiemList = db.GetAllCoSoTiem();
                return View("Error");
            }
        }

        [HttpGet]
        public ActionResult LiveSearch(string keyword, int? maChucVu, int? maCoSo)
        {
            var list = db.SearchNhanVien(keyword, maChucVu, maCoSo);
            return PartialView("_NhanVienTable", list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.ChucVuList = new SelectList(db.GetAllChucVu(), "MaChucVu", "TenChucVu");
            ViewBag.CoSoTiemList = new SelectList(db.GetAllCoSoTiem(), "MaCoSo", "TenCoSo");
            ViewBag.PhongList = new List<SelectListItem>(); // ban đầu để trống

            var nv = new NhanVien
            {
                MaNV = db.GenerateMaNV(),
                TrangThai = true
            };
            return View(nv);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(NhanVien model, TaiKhoan taiKhoan)
        {
            ViewBag.ChucVuList = new SelectList(db.GetAllChucVu(), "MaChucVu", "TenChucVu");
            ViewBag.CoSoTiemList = new SelectList(db.GetAllCoSoTiem(), "MaCoSo", "TenCoSo");

            // Nếu đã chọn Cơ sở thì load sẵn phòng của cơ sở đó
            if (model.MaCoSo.HasValue)
            {
                var phongList = db.GetPhongByCoSo(model.MaCoSo.Value)
                                  .Select(p => new SelectListItem
                                  {
                                      Value = p.MaPhong.ToString(),
                                      Text = $"{p.TenPhong} ({p.LoaiPhong})"
                                  }).ToList();
                ViewBag.PhongList = phongList;
            }
            else
            {
                ViewBag.PhongList = new List<SelectListItem>();
            }

            try
            {
                // Username mặc định = SDT
                var username = model?.SDT;

                if (!string.IsNullOrWhiteSpace(taiKhoan?.PasswordHash))
                {
                    model.MaTK = db.CreateTaiKhoanNV(username, taiKhoan.PasswordHash, model.MaChucVu);
                }

                if (string.IsNullOrWhiteSpace(model.MaNV))
                    model.MaNV = db.GenerateMaNV();

                var ok = db.Insert(model);
                if (!ok)
                {
                    ModelState.AddModelError("", "Không thể lưu nhân viên.");
                    return View(model);
                }

                TempData["msg"] = "Thêm nhân viên thành công!";
                return RedirectToAction("DanhSachNhanVien");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ModelState.AddModelError("", "SĐT/Email/Username đã tồn tại.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi thêm nhân viên: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public ActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.ErrorMessage = "Mã nhân viên không hợp lệ.";
                return View("Error");
            }

            NhanVienManageViewModel model = db.GetNhanVienDetailsById(id);

            if (model == null)
            {
                ViewBag.ErrorMessage = "Không tìm thấy thông tin nhân viên.";
                return View("Error");
            }

            return View(model);
        }
        [HttpGet]
        public ActionResult Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return HttpNotFound();

            var nv = db.GetById(id);              // bạn đã có hàm này trong NhanVienDB
            if (nv == null)
                return HttpNotFound();

            ViewBag.ChucVuList = new SelectList(db.GetAllChucVu(), "MaChucVu", "TenChucVu");
            ViewBag.CoSoTiemList = new SelectList(db.GetAllCoSoTiem(), "MaCoSo", "TenCoSo");

            // Lấy Username nếu có tài khoản
            ViewBag.Username = db.GetUsernameByMaTK(nv.MaTK); // helper dưới (trả null nếu chưa có TK)

            return View(nv); // model = NhanVien
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(NhanVien model, string NewPassword, bool? CreateAccount, string NewUsername)
        {
            ViewBag.ChucVuList = new SelectList(db.GetAllChucVu(), "MaChucVu", "TenChucVu");
            ViewBag.CoSoTiemList = new SelectList(db.GetAllCoSoTiem(), "MaCoSo", "TenCoSo");
            ViewBag.Username = db.GetUsernameByMaTK(model.MaTK);

            if (!ModelState.IsValid) return View(model);

            try
            {
                // Giữ MaTK cũ nếu form không bind
                if (!model.MaTK.HasValue)
                {
                    var old = db.GetById(model.MaNV);
                    if (old != null) model.MaTK = old.MaTK;
                }

                // === 1) Đã có TK: đổi username và/hoặc mật khẩu nếu nhập ===
                if (model.MaTK.HasValue)
                {
                    var currentUsername = db.GetUsernameByMaTK(model.MaTK);
                    if (!string.IsNullOrWhiteSpace(NewUsername))
                    {
                        var newUser = NewUsername.Trim();
                        if (!string.Equals(newUser, currentUsername, StringComparison.OrdinalIgnoreCase))
                        {
                            db.UpdateTaiKhoanUsername(model.MaTK.Value, newUser);
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(NewPassword))
                    {
                        db.UpdateTaiKhoanPassword(model.MaTK.Value, NewPassword);
                    }
                }
                // === 2) Chưa có TK: tạo mới nếu tick + có mật khẩu ===
                else if ((CreateAccount ?? false) && !string.IsNullOrWhiteSpace(NewPassword))
                {
                    var newUser = string.IsNullOrWhiteSpace(NewUsername) ? model.SDT : NewUsername.Trim();
                    model.MaTK = db.CreateTaiKhoanNV(newUser, NewPassword, model.MaChucVu);
                }

                // 3) Cập nhật thông tin NV
                db.Update(model);

                TempData["msg"] = "Cập nhật nhân viên thành công!";
                return RedirectToAction("Details", new { id = model.MaNV.Trim() });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // trùng Username/SDT/Email
                ModelState.AddModelError("", "SĐT/Email/Username đã tồn tại.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi cập nhật: " + ex.Message);
                return View(model);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["msg"] = "Mã nhân viên không hợp lệ.";
                return RedirectToAction("DanhSachNhanVien");
            }

            try
            {
                var nv = db.GetById(id);
                if (nv == null)
                {
                    TempData["msg"] = "Không tìm thấy nhân viên cần xóa.";
                    return RedirectToAction("DanhSachNhanVien");
                }

                // Gọi hàm xóa trong NhanVienDB
                bool ok = db.Delete(id);

                if (ok)
                    TempData["msg"] = "Xóa nhân viên thành công!";
                else
                    TempData["msg"] = "Không thể xóa nhân viên (có thể do ràng buộc dữ liệu).";

                return RedirectToAction("DanhSachNhanVien");
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Lỗi khi xóa nhân viên: " + ex.Message;
                return RedirectToAction("DanhSachNhanVien");
            }
        }
        [HttpGet]
        public ActionResult GetPhongByCoSo(int maCoSo)
        {
            // Lấy danh sách phòng theo cơ sở, chỉ phòng đang hoạt động
            var list = db.GetPhongByCoSo(maCoSo) ?? new List<Phong>();

            var result = list.Select(p => new
            {
                MaPhong = p.MaPhong,
                TenPhong = p.TenPhong,
                LoaiPhong = p.LoaiPhong
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}