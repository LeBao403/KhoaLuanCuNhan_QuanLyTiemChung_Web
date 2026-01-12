using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace QLTiemChung_Web.Areas.Admin.Controllers
{
    public class VaccineController : BaseAdminController
    {
        private readonly VaccineDB db = new VaccineDB();

        // --- DANH SÁCH GÓI ---
        public ActionResult DanhSachGoiTiem(int page = 1)
        {
            int pageSize = 12;
            try
            {
                var allItems = db.GetDanhSachGoiTiem();
                int totalCount = allItems.Count();
                var dsgoi = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalCount = totalCount;

                return View(dsgoi);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi khi tải danh sách gói vaccine: " + ex.Message;
                return View("Error");
            }
        }

        // --- CHI TIẾT GÓI ---
        public ActionResult ChiTietGoiTiem(int id)
        {
            var goi = db.GetGoiVaccineById(id);

            if (goi == null)
            {
                ViewBag.ErrorMessage = "Không tìm thấy gói vaccine.";
                return View("Error");
            }

            return View(goi);
        }


        // --- DANH SÁCH VACCINE RIÊNG LẺ (tùy chọn) ---
        public ActionResult DanhSachVaccine(int page = 1, string keyword = "", int? maLoai = null, int? maNSX = null)
        {
            int pageSize = 12; // Có thể chỉnh số lượng card mỗi trang
            try
            {
                // Lấy danh sách cho dropdown lọc
                ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
                ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();

                // Lấy danh sách vaccine đã lọc VÀ tìm kiếm
                // Sử dụng hàm SearchAllVaccines vì nó xử lý cả keyword và filter
                var allItems = db.SearchAllVaccines(keyword, maLoai, maNSX);

                int totalCount = allItems.Count();
                var dsVaccine = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                // Truyền thông tin phân trang và bộ lọc/tìm kiếm hiện tại
                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalCount = totalCount;
                ViewBag.CurrentKeyword = keyword; // Giữ lại keyword
                ViewBag.CurrentMaLoai = maLoai;   // Giữ lại bộ lọc
                ViewBag.CurrentMaNSX = maNSX;     // Giữ lại bộ lọc

                return View(dsVaccine); // Trả về View chính (card view)
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi khi tải danh sách vaccine: " + ex.Message;
                // Lấy lại list lọc cho ViewBag để hiển thị lại form lỗi
                ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
                ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();
                return View("Error");
            }
        }

        public ActionResult SearchGoiTiem(string q = "")
        {
            int pageSize = 12;
            try
            {
                if (string.IsNullOrEmpty(q))
                {
                    var allItems = db.GetDanhSachGoiTiem();
                    var pagedList = allItems.Skip(0).Take(pageSize).ToList();
                    return PartialView("_DanhSachGoiTiemTable", pagedList);
                }
                else
                {
                    var searchResults = db.SearchDanhSachGoiTiem(q);
                    return PartialView("_DanhSachGoiTiemTable", searchResults);
                }
            }
            catch (Exception)
            {
                return Content("<p class='text-danger text-center'>Đã xảy ra lỗi khi tìm kiếm.</p>");
            }
        }


        [HttpGet]
        public ActionResult CreateGoiTiem()
        {
            // Sử dụng tên model của bạn
            var model = new GoiVaccineManageModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Sử dụng tên model của bạn
        public ActionResult CreateGoiTiem(GoiVaccineManageModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TenGoi))
            {
                ModelState.AddModelError("TenGoi", "Vui lòng nhập tên gói.");
            }
            if (model.Gia <= 0)
            {
                ModelState.AddModelError("Gia", "Vui lòng nhập giá hợp lệ.");
            }
            if (model.SelectedVaccineIds == null || !model.SelectedVaccineIds.Any())
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất một vaccine cho gói.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                bool result = db.CreateGoiVaccine(model);
                if (result)
                {
                    TempData["SuccessMessage"] = "Thêm gói vaccine thành công!";
                    return RedirectToAction("DanhSachGoiTiem");
                }
                else
                {
                    ViewBag.ErrorMessage = "Đã xảy ra lỗi khi tạo gói. Vui lòng thử lại.";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi hệ thống: " + ex.Message;
                return View(model);
            }
        }


        [HttpGet]
        public ActionResult EditGoiTiem(int id)
        {
            var model = db.GetGoiVaccineForEdit(id);
            if (model == null)
            {
                ViewBag.ErrorMessage = "Không tìm thấy gói vaccine để chỉnh sửa.";
                return View("Error");
            }

            // === DÒNG NÀY QUAN TRỌNG ===
            // Đây là lý do danh sách của bạn bị rỗng (vì bạn thiếu dòng này)
            ViewBag.ExistingVaccines = db.GetChiTietGoiTiem(id);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Sử dụng tên model của bạn
        public ActionResult EditGoiTiem(GoiVaccineManageModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TenGoi))
            {
                ModelState.AddModelError("TenGoi", "Vui lòng nhập tên gói.");
            }
            if (model.Gia <= 0)
            {
                ModelState.AddModelError("Gia", "Vui lòng nhập giá hợp lệ.");
            }
            if (model.SelectedVaccineIds == null || !model.SelectedVaccineIds.Any())
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất một vaccine cho gói.");
            }

            if (!ModelState.IsValid)
            {
                // === DÒNG NÀY CŨNG QUAN TRỌNG ===
                // Phải tải lại ViewBag để hiển thị list khi validation thất bại
                ViewBag.ExistingVaccines = db.GetChiTietGoiTiem(model.MaGoi);
                ViewBag.ErrorMessage = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại.";
                return View("EditGoiTiem", model);
            }

            try
            {
                bool result = db.UpdateGoiVaccine(model);
                if (result)
                {
                    TempData["SuccessMessage"] = "Cập nhật gói vaccine thành công!";
                    return RedirectToAction("ChiTietGoiTiem", new { id = model.MaGoi });
                }
                else
                {
                    ViewBag.ErrorMessage = "Đã xảy ra lỗi khi cập nhật gói. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi hệ thống: " + ex.Message;
            }

            // === DÒNG NÀY CŨNG QUAN TRỌNG ===
            // Phải tải lại ViewBag khi lưu thất bại
            ViewBag.ExistingVaccines = db.GetChiTietGoiTiem(model.MaGoi);
            return View("EditGoiTiem", model);
        }


        [HttpGet]
        public ActionResult DeleteGoiTiem(int id)
        {
            try
            {
                bool result = db.DeleteGoiVaccine(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Đã xóa gói vaccine thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không thể xóa gói vaccine. Đã có lỗi xảy ra.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
            }

            return RedirectToAction("DanhSachGoiTiem");
        }


        [HttpGet]
        public ActionResult AjaxSearchVaccine(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return PartialView("_VaccineSearchResults", new List<VaccineSearchViewModel>());
            }

            var results = db.SearchVaccine(searchTerm);
            return PartialView("_VaccineSearchResults", results);
        }

        [HttpGet]
        public ActionResult ChiTietVaccine(string id) // id is MaVaccine (string)
        {
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.ErrorMessage = "Mã vaccine không hợp lệ.";
                return View("Error");
            }

            try
            {
                Vaccine vaccine = db.GetVaccineById(id);

                if (vaccine == null)
                {
                    ViewBag.ErrorMessage = "Không tìm thấy vaccine với mã: " + id;
                    return View("Error");
                }

                return View(vaccine); // Pass the Vaccine object to the view
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi khi tải chi tiết vaccine: " + ex.Message;
                return View("Error");
            }
        }

        [HttpGet]
        public ActionResult CreateVaccine()
        {
            ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
            ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();

            var model = new VaccineManageModel();
            // === GỌI HÀM ĐÃ SỬA ===
            model.MaVaccine = db.GetNextMaVaccine();

            return View(model);
        }


        // === SỬA ACTION POST ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateVaccine(VaccineManageModel model)
        {
            // === VALIDATION: CHỈ CẦN CHẮC CHẮN Mã Vaccine KHÔNG BỊ TRỐNG (dù nó là readonly) ===
            if (string.IsNullOrWhiteSpace(model.MaVaccine))
            {
                ModelState.AddModelError("MaVaccine", "Lỗi tạo mã Vaccine.");
            }
            // ... (Các validation khác giữ nguyên) ...

            if (!ModelState.IsValid)
            {
                // Khi validation thất bại, phải đảm bảo ViewBag vẫn có dữ liệu dropdown
                ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
                ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();
                return View(model);
            }

            try
            {
                // === GỌI HÀM DB ĐÃ SỬA ===
                bool result = db.CreateVaccine(model);
                if (result)
                {
                    TempData["SuccessMessage"] = $"Thêm vaccine thành công! Mã: {model.MaVaccine}";
                    return RedirectToAction("DanhSachVaccine");
                }
                else
                {
                    // Nếu hàm CreateVaccine trả về false, có nghĩa là mã bị trùng (dù đã tạo tự động, vẫn có thể xảy ra race condition)
                    ModelState.AddModelError("MaVaccine", $"Mã Vaccine {model.MaVaccine} đã tồn tại hoặc lỗi lưu dữ liệu.");
                    ViewBag.ErrorMessage = "Không thể thêm vaccine. Vui lòng kiểm tra lại.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi hệ thống: " + ex.Message;
            }

            ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
            ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();
            return View(model);
        }

        // === THÊM ACTION MỚI (GET): SHOW EDIT FORM ===
        [HttpGet]
        public ActionResult EditVaccine(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.ErrorMessage = "Mã vaccine không hợp lệ.";
                return View("Error");
            }

            // Lấy model đầy đủ thông tin cũ
            VaccineManageModel model = db.GetVaccineForEdit(id);

            if (model == null)
            {
                ViewBag.ErrorMessage = "Không tìm thấy vaccine để sửa.";
                return View("Error");
            }

            // Load lists cho dropdowns
            ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
            ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();

            return View(model);
        }


        // === THÊM ACTION MỚI (POST): XỬ LÝ LƯU THAY ĐỔI ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditVaccine(VaccineManageModel model)
        {
            // 1. Validation (Giữ nguyên như Create, chỉ khác MaVaccine là readonly)
            if (string.IsNullOrWhiteSpace(model.MaVaccine))
            {
                ModelState.AddModelError("MaVaccine", "Lỗi mã Vaccine."); // Mã không được mất
            }
            if (string.IsNullOrWhiteSpace(model.TenVacXin))
            {
                ModelState.AddModelError("TenVacXin", "Vui lòng nhập Tên Vaccine.");
            }
            // ... (Các validation khác giữ nguyên) ...

            if (!ModelState.IsValid)
            {
                // Nếu Validation thất bại, tải lại ViewBag và trở về View
                ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
                ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();
                return View(model);
            }

            try
            {
                bool result = db.UpdateVaccine(model); // Gọi hàm cập nhật
                if (result)
                {
                    TempData["SuccessMessage"] = $"Cập nhật vaccine {model.MaVaccine} thành công!";
                    return RedirectToAction("ChiTietVaccine", new { id = model.MaVaccine }); // Về trang chi tiết
                }
                else
                {
                    ViewBag.ErrorMessage = "Không thể cập nhật vaccine. Đã xảy ra lỗi hệ thống hoặc dữ liệu.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi hệ thống: " + ex.Message;
            }

            // Nếu thất bại, tải lại ViewBag và trở về View
            ViewBag.LoaiVaccineList = db.GetAllLoaiVaccine();
            ViewBag.NhaSanXuatList = db.GetAllNhaSanXuat();
            return View(model);
        }

        [HttpGet] // Sử dụng GET vì link xóa trong View đang dùng href
        public ActionResult DeleteVaccine(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ErrorMessage"] = "Mã vaccine không hợp lệ.";
                return RedirectToAction("DanhSachVaccine");
            }

            try
            {
                bool success = db.DeleteVaccine(id); // Gọi hàm DB đã xóa Phác đồ tiêm

                if (success)
                {
                    TempData["SuccessMessage"] = $"Đã xóa vaccine {id} thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Không thể xóa vaccine {id}. Vui lòng kiểm tra ràng buộc dữ liệu.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi xóa vaccine: " + ex.Message;
            }

            return RedirectToAction("DanhSachVaccine");
        }

    }
}