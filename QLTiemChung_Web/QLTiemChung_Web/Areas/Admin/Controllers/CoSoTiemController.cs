using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Admin.Controllers
{
    public class CoSoTiemController : BaseAdminController
    {
        private CoSoTiemDB db = new CoSoTiemDB();
        private NhanVienDB dbNV = new NhanVienDB();

        public ActionResult DanhSachCoSoTiem(int page = 1)
        {
            int pageSize = 10;
            try
            {
                var allItems = db.GetAll();

                int totalCount = allItems.Count();
                var pagedList = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();


                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalCount = totalCount;

                return View(pagedList);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi khi tải danh sách cơ sở tiêm: " + ex.Message;
                return View("Error");
            }
        }

        public ActionResult Search(string q)
        {
            // Lấy pageSize (phải giống hệt trong Action DanhSachCoSoTiem)
            int pageSize = 10;

            if (string.IsNullOrEmpty(q))
            {
                // Nếu tìm kiếm rỗng, trả về Trang 1
                var allItems = db.GetAll();
                var pagedList = allItems.Skip(0).Take(pageSize).ToList();
                return PartialView("_CoSoTiemTable", pagedList);
            }
            else
            {
                // Nếu có tìm kiếm, trả về TẤT CẢ kết quả khớp
                var list = db.Search(q);
                return PartialView("_CoSoTiemTable", list);
            }
        }


        // GET: Admin/CoSoTiem/Create
        public ActionResult Create()
        {
            // 1. Tạo ViewModel
            var viewModel = new CoSoTiemManageViewModel();

            // 2. Lấy danh sách nhân viên có sẵn (dùng hàm MỚI)
            // (Giả sử nv_db là đối tượng DAO nhân viên của bạn)
            viewModel.AvailableNhanVienList = db.GetAvailableNhanVienViewModels();

            // 3. (Không cần tạo MultiSelectList nữa)

            return View(viewModel);
        }

        // POST: Admin/CoSoTiem/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CoSoTiemManageViewModel viewModel)
        {
            // 1. Kiểm tra validation cho thông tin cơ sở
            if (!ModelState.IsValid)
            {
                // Nếu thất bại, TẢI LẠI danh sách nhân viên có sẵn
                viewModel.AvailableNhanVienList = db.GetAvailableNhanVienViewModels();
                return View(viewModel); // Trả về view với lỗi
            }

            // 2. Gọi hàm xử lý Transaction (hàm này không cần đổi)
            //    JavaScript ở View sẽ tự động điền ID vào 'viewModel.SelectedNhanVienIds'
            bool success = db.CreateCoSoAndAssignNhanVien(viewModel.CoSo, viewModel.SelectedNhanVienIds);

            if (success)
            {
                TempData["SuccessMessage"] = "Thêm cơ sở tiêm và gán nhân viên thành công!";
                return RedirectToAction("DanhSachCoSoTiem");
            }

            // 3. Nếu thất bại
            ModelState.AddModelError("", "Đã xảy ra lỗi trong quá trình thêm cơ sở hoặc gán nhân viên.");
            // Tải lại danh sách nhân viên
            viewModel.AvailableNhanVienList = db.GetAvailableNhanVienViewModels();
            return View(viewModel);
        }

        public ActionResult Edit(int id)
        {
            var cs = db.GetById(id);
            if (cs == null) return HttpNotFound();

            // 1. Tạo ViewModel CHUNG
            var viewModel = new CoSoTiemManageViewModel
            {
                CoSo = cs // Gán cơ sở vừa tìm được
            };

            // 2. Tải danh sách nhân viên ĐÃ CÓ 
            viewModel.AssignedNhanVienList = db.GetAssignedNhanVienViewModels(id);

            // 3. Tải danh sách nhân viên CÓ SẴN
            viewModel.AvailableNhanVienList = db.GetAvailableNhanVienViewModels();

            return View(viewModel);
        }

        // === POST: Admin/CoSoTiem/Edit ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CoSoTiemManageViewModel viewModel) // <-- Đổi VM
        {
            if (!ModelState.IsValid)
            {
                // Nếu validation thất bại, TẢI LẠI cả 2 danh sách
                viewModel.AssignedNhanVienList = db.GetAssignedNhanVienViewModels(viewModel.CoSo.MaCoSo);
                viewModel.AvailableNhanVienList = db.GetAvailableNhanVienViewModels();
                return View(viewModel);
            }

            // Gọi hàm DAO (không thay đổi)
            bool success = db.UpdateCoSoAndAssignNhanVien(viewModel.CoSo, viewModel.SelectedNhanVienIds);

            if (success)
            {
                TempData["SuccessMessage"] = "Cập nhật cơ sở và nhân viên thành công!";
                return RedirectToAction("DanhSachCoSoTiem");
            }

            ModelState.AddModelError("", "Đã xảy ra lỗi trong quá trình cập nhật.");
            viewModel.AssignedNhanVienList = db.GetAssignedNhanVienViewModels(viewModel.CoSo.MaCoSo);
            viewModel.AvailableNhanVienList = db.GetAvailableNhanVienViewModels();
            return View(viewModel);
        }

        public ActionResult Details(int id)
        {
            var cs = db.GetById(id);
            if (cs == null) return HttpNotFound();

            // Lấy TẤT CẢ tồn kho (không phân trang)
            var tonKho = db.GetTonKhoByCoSo(id);

            // Lấy danh sách nhân viên
            var nhanVien = db.GetNhanVienByCoSo(id);

            var model = new CoSoTiemDetailsViewModel
            {
                CoSo = cs,
                TonKhoList = tonKho,       // Gán TẤT CẢ danh sách tồn kho
                NhanVienList = nhanVien    // Gán danh sách nhân viên
            };

            return View(model);
        }
        public ActionResult ChiTietLoVaccine(string maLo)
        {
            if (string.IsNullOrEmpty(maLo))
                return HttpNotFound();

            var lo = db.GetChiTietLoVaccine(maLo);
            if (lo == null)
                return HttpNotFound();

            return View(lo);
        }

        [HttpPost]
        public ActionResult UpdateTonKho(TonKhoCoSo tk)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Số lượng tồn kho không hợp lệ!";
                return RedirectToAction("Details", new { id = tk.MaCoSo });
            }

            tk.NgayCapNhat = DateTime.Now;
            db.UpdateTonKho(tk);

            return RedirectToAction("Details", new { id = tk.MaCoSo });
        }

        public ActionResult Delete(int id)
        {
            // Kiểm tra tồn kho
            var tonKho = db.GetTonKhoByCoSo(id);
            if (tonKho.Any())
            {
                TempData["Error"] = "Không thể xóa cơ sở có tồn kho!";
                return RedirectToAction("DanhSachCoSoTiem");
            }

            // Kiểm tra nhân viên
            var nhanVienList = dbNV.GetByCoSo(id);
            if (nhanVienList.Any())
            {
                TempData["Error"] = "Không thể xóa cơ sở có nhân viên đang làm việc!";
                return RedirectToAction("DanhSachCoSoTiem");
            }

            bool success = db.Delete(id);
            if (!success) TempData["Error"] = "Xóa thất bại!";

            return RedirectToAction("DanhSachCoSoTiem");
        }

    }
}