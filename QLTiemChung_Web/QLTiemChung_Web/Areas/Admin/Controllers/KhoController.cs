using QLTiemChung_Web.DBContext;
using QLTiemChung_Web.Models; // LoVaccine
using QLTiemChung_Web.Models.Kho; // LoSearchViewModel
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Admin.Controllers
{
    [Authorize] // tuỳ bạn
    public class KhoController : Controller
    {
        private readonly KhoDB db = new KhoDB();
        private readonly NhanVienDB nvDb = new NhanVienDB();

        // Helper kiểm tra admin (1 hoặc 20)
        private bool IsAdminRole()
        {
            try
            {
                var roleObj = Session["MaChucVu"];
                if (roleObj == null) return false;
                int maChucVu = Convert.ToInt32(roleObj);
                return maChucVu == 1 || maChucVu == 20;
            }
            catch
            {
                return false;
            }
        }

        // GET: Admin/Kho
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]  // Force no cache để UI luôn mới
        public ActionResult Index(string keyword, string tinhTrang, DateTime? hanTu, DateTime? hanDen, int page = 1)
        {
            int pageSize = 15;
            var vm = new LoSearchViewModel
            {
                Keyword = keyword,
                TinhTrang = tinhTrang,
                HanTu = hanTu,
                HanDen = hanDen
            };

            // Lấy toàn bộ danh sách theo filter (từ LO_VACCINE)
            var all = db.SearchLo(keyword, tinhTrang, hanTu, hanDen).ToList();

            // Loại bỏ các mã lô đang nằm trong các PHIẾU_NHẬP chưa được duyệt
            try
            {
                int totalPN;
                // Lấy danh sách phiếu nhập (tăng pageSize tạm để lấy nhiều phiếu; nếu DB lớn, tăng logic paging)
                var phieuList = db.GetDanhSachPhieuNhap(null, 1, 1000, out totalPN) ?? new List<PhieuNhapListItem>();

                // Lọc những phiếu đang ở trạng thái "Chờ duyệt" (giả sử TrangThai == 0)
                var pendingPNs = phieuList.Where(p => p.TrangThai == 0).Select(p => p.MaPN).ToList();

                if (pendingPNs.Any())
                {
                    var pendingLoSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    foreach (var maPN in pendingPNs)
                    {
                        var detail = db.GetChiTietPhieuNhap(maPN);
                        if (detail?.ChiTiet != null)
                        {
                            foreach (var ct in detail.ChiTiet)
                            {
                                if (!string.IsNullOrWhiteSpace(ct.MaLo))
                                    pendingLoSet.Add(ct.MaLo.Trim());
                            }
                        }
                    }

                    if (pendingLoSet.Any())
                    {
                        all = all.Where(l => !pendingLoSet.Contains((l.MaLo ?? "").Trim())).ToList();
                    }
                }
            }
            catch
            {
                // Nếu bất kỳ lỗi nào khi lấy danh sách PN xảy ra, fallback: không lọc.
                // (Không ném ra để tránh phá index page)
            }

            // ✨ SẮP XẾP: các lô "xấu" xuống cuối toàn bộ danh sách
            all = all
                .OrderBy(x =>
                    string.Equals(x.TinhTrang, "Hết hạn sử dụng", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(x.TinhTrang, "Đã hết vaccine", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(x.TinhTrang, "Lỗi", StringComparison.OrdinalIgnoreCase)
                        ? 1   // nhóm lỗi -> xuống cuối
                        : 0   // trạng thái bình thường -> lên trên
                )
                .ThenBy(x => x.HanSuDung)   // trong từng nhóm vẫn sort theo hạn sử dụng
                .ToList();

            int total = all.Count;

            // Phân trang SAU KHI đã sort
            var paged = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            vm.KetQua = paged;

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = total;

            return View(vm);
        }

        [HttpGet]
        public ActionResult LiveSearch(string q)
        {
            var result = db.SearchLo(q, null, null, null).ToList();

            // Tương tự: loại bỏ lô đang chờ duyệt (ít tốn kém nếu ít PN pending)
            try
            {
                int totalPN;
                var phieuList = db.GetDanhSachPhieuNhap(null, 1, 1000, out totalPN) ?? new List<PhieuNhapListItem>();
                var pendingPNs = phieuList.Where(p => p.TrangThai == 0).Select(p => p.MaPN).ToList();

                if (pendingPNs.Any())
                {
                    var pendingLoSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var maPN in pendingPNs)
                    {
                        var detail = db.GetChiTietPhieuNhap(maPN);
                        if (detail?.ChiTiet != null)
                        {
                            foreach (var ct in detail.ChiTiet)
                            {
                                if (!string.IsNullOrWhiteSpace(ct.MaLo))
                                    pendingLoSet.Add(ct.MaLo.Trim());
                            }
                        }
                    }
                    if (pendingLoSet.Any())
                        result = result.Where(l => !pendingLoSet.Contains((l.MaLo ?? "").Trim())).ToList();
                }
            }
            catch
            {
                // ignore and return results
            }

            result = result
                .OrderBy(x =>
                    string.Equals(x.TinhTrang, "Hết hạn sử dụng", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(x.TinhTrang, "Đã hết vaccine", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(x.TinhTrang, "Lỗi", StringComparison.OrdinalIgnoreCase)
                        ? 1 : 0
                )
                .ThenBy(x => x.HanSuDung)
                .ToList();

            return PartialView("_LoVaccineTable", result);
        }


        // ========== CHI TIẾT LÔ ==========
        [HttpGet]
        public ActionResult DetailsLo(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return Content("❌ Không tìm thấy: id null hoặc rỗng");

            var lo = db.GetLoById(id);
            if (lo == null)
                return Content("❌ Không tìm thấy lô trong DB với MaLo = " + id);

            return View(lo);
        }

        // ===== CRUD LÔ (tạo lô = nhập từ nhà sản xuất vào kho tổng) =====

        // GET: Admin/Kho/CreateLo
        [HttpGet]
        public ActionResult CreateLo(int? maNSX)
        {
            var dsNsx = db.GetDanhSachNhaSanXuat();
            ViewBag.NhaSanXuatList = new SelectList(dsNsx, "MaNSX", "TenNSX", maNSX);

            var dsVaccine = maNSX.HasValue
                ? db.GetVaccinesByNhaSanXuat(maNSX.Value)
                : db.GetAllVaccinesForLo();

            ViewBag.VaccineList = new SelectList(dsVaccine, "MaVaccine", "TenVacXin");

            var model = new LoVaccine
            {
                MaLo = db.GenerateMaLo(),
                TinhTrang = "Thành công",
                HanSuDung = DateTime.Today.AddMonths(6)
            };

            // nếu đã có ít nhất 1 vaccine, set sẵn vaccine đầu tiên + đơn giá
            if (dsVaccine.Any())
            {
                var first = dsVaccine.First();
                model.MaVaccine = first.MaVaccine;
                var gia = db.GetGiaVaccine(first.MaVaccine);
                model.DonGia = gia ?? 0;
            }

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CreateLo(LoVaccine model, int? maNSX)
        {
            // nạp lại dropdown NSX + vaccine (giống bạn đang làm)
            ViewBag.NhaSanXuatList = new SelectList(
                db.GetDanhSachNhaSanXuat(),
                "MaNSX", "TenNSX", maNSX
            );

            var dsVaccine = maNSX.HasValue
                ? db.GetVaccinesByNhaSanXuat(maNSX.Value)
                : db.GetAllVaccinesForLo();

            ViewBag.VaccineList = new SelectList(
                dsVaccine, "MaVaccine", "TenVacXin", model.MaVaccine
            );

            if (!ModelState.IsValid)
                return View(model);

            // Lấy giá 1 liều từ VACCINE
            var gia1Lieu = db.GetGiaVaccine(model.MaVaccine);
            if (gia1Lieu == null)
            {
                ModelState.AddModelError("MaVaccine",
                    "Vaccine này chưa cấu hình cột Gia trong bảng VACCINE.");
                return View(model);
            }

            // ✅ GIÁ CỦA LÔ = GIÁ 1 LIỀU * SỐ LƯỢNG NHẬP
            model.DonGia = gia1Lieu.Value * model.SoLuongNhap;
            model.DaSuDung = 0;

            try
            {
                db.InsertLo(model);
                TempData["msg"] = "Tạo lô vaccine mới thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi tạo lô: " + ex.Message);
                return View(model);
            }
        }

        // Sửa lô
        [HttpGet]
        public ActionResult EditLo(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return HttpNotFound();

            var lo = db.GetLoById(id);
            if (lo == null)
                return HttpNotFound();

            ViewBag.VaccineList = new SelectList(
                db.GetAllVaccinesForLo(),
                "MaVaccine",
                "TenVacXin",
                lo.MaVaccine
            );

            return View(lo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditLo(LoVaccine model)
        {
            ViewBag.VaccineList = new SelectList(
                db.GetAllVaccinesForLo(),
                "MaVaccine",
                "TenVacXin",
                model.MaVaccine
            );

            if (string.IsNullOrWhiteSpace(model.MaLo))
            {
                ModelState.AddModelError("", "Lỗi: MaLo bị NULL khi submit form. Thiếu HiddenFor(MaLo) ở View EditLo.");
                return View(model);
            }

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                db.UpdateLo(model);
                TempData["msg"] = "Cập nhật thành công!";
                return RedirectToAction("DetailsLo", new { id = model.MaLo.Trim() });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi cập nhật: " + ex.Message);
                return View(model);
            }
        }

        // Xoá lô
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteLo(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["msg"] = "Mã lô không hợp lệ.";
                return RedirectToAction("Index");
            }

            try
            {
                var maLo = id.Trim();
                var lo = db.GetLoById(maLo);
                if (lo == null)
                {
                    TempData["msg"] = $"Không tìm thấy lô {maLo}.";
                }
                else
                {
                    db.DeleteLo(maLo);
                    TempData["msg"] = $"Đã xóa lô {maLo}.";
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Lỗi khi xóa lô: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
        // =====NHẬP KHO =====
        [HttpGet]
        public ActionResult CreateNhap(int? maNSX)
        {
            // Lấy MaNV từ username hiện tại
            var username = User.Identity.Name;
            var maNv = nvDb.GetMaNVByUsername(username);

            var vm = new PhieuNhapCreateViewModel
            {
                NgayNhap = DateTime.Today,
                MaNV = maNv,
                MaNSX = maNSX
            };

            // DS nhà sản xuất
            ViewBag.NhaSanXuatList = new SelectList(
                db.GetDanhSachNhaSanXuat(), "MaNSX", "TenNSX", maNSX);

            // DS vaccine của NSX (dùng cho dropdown “Vaccine” ở phần lô mới)
            if (maNSX.HasValue)
            {
                var vList = db.GetVaccineByNhaSanXuat(maNSX.Value);
                ViewBag.VaccineOfNsx = new SelectList(vList, "MaVaccine", "TenVacXin");
            }
            else
            {
                ViewBag.VaccineOfNsx = new SelectList(Enumerable.Empty<SelectListItem>());
            }

            ViewBag.LastLoNumber = db.GetLastLoNumber();   // nếu bạn còn dùng

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateNhap(PhieuNhapCreateViewModel model, int? maNSX)
        {
            // Lấy lại MaNV cho chắc
            var username = User.Identity.Name;
            var maNv = nvDb.GetMaNVByUsername(username);
            model.MaNV = maNv;

            if (!maNSX.HasValue && model.MaNSX.HasValue)
                maNSX = model.MaNSX;

            ViewBag.NhaSanXuatList = new SelectList(
                db.GetDanhSachNhaSanXuat(), "MaNSX", "TenNSX", maNSX);

            if (maNSX.HasValue)
            {
                var vList = db.GetVaccineByNhaSanXuat(maNSX.Value);
                ViewBag.VaccineOfNsx = new SelectList(vList, "MaVaccine", "TenVacXin");
            }
            else
            {
                ViewBag.VaccineOfNsx = new SelectList(Enumerable.Empty<SelectListItem>());
            }

            // Gom các lô mới hợp lệ
            var loMoiHuuIch = new List<LoMoiInput>();
            if (model.LoMoi != null)
            {
                foreach (var lo in model.LoMoi)
                {
                    if (!string.IsNullOrWhiteSpace(lo.MaVaccine) &&
                        lo.SoLuongNhap > 0)
                    {
                        loMoiHuuIch.Add(lo);
                    }
                }
            }

            if (!maNSX.HasValue)
                ModelState.AddModelError("", "Vui lòng chọn nhà sản xuất.");

            if (loMoiHuuIch.Count == 0)
                ModelState.AddModelError("", "Vui lòng tạo ít nhất một lô và nhập số lượng.");

            if (!ModelState.IsValid)
                return View(model);

            var ngayNhap = model.NgayNhap ?? DateTime.Today;

            // ✅ Chỉ tạo PHIEU_NHAP + CT_PHIEU_NHAP, CHƯA ghi vào LO_VACCINE
            int maPN = db.TaoPhieuNhapVoiLoMoi(
                            maNv,
                            ngayNhap,
                            maNSX.Value,
                            loMoiHuuIch);

            TempData["msg"] = $"Đã tạo phiếu nhập #{maPN}, trạng thái: Chờ duyệt.";
            return RedirectToAction("DanhSachPhieuNhap");
        }

        [HttpGet]
        public ActionResult GetThongTinLoMoi(string maVaccine)
        {
            if (string.IsNullOrWhiteSpace(maVaccine))
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            var db = new KhoDB();
            try
            {
                var info = db.GenerateLoMoiInfo(maVaccine);
                // info gồm: MaLo, HanSuDung, DonGia1Lieu

                return Json(new
                {
                    success = true,
                    maLo = info.MaLo,
                    hanSuDung = info.HanSuDung.ToString("yyyy-MM-dd"),
                    donGia = info.DonGia1Lieu
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        // ===== DUYỆT PHIẾU NHẬP =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DuyetPhieuNhap(int id)
        {
            if (!IsAdminRole())
            {
                TempData["msg"] = "Bạn không có quyền duyệt phiếu này.";
                return RedirectToAction("DetailsPhieuNhap", new { id });
            }

            try
            {
                // 1 = Đã duyệt
                db.CapNhatTrangThaiPhieuNhap(id, 1, null);
                TempData["msg"] = $"Đã duyệt phiếu nhập #{id}.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Lỗi duyệt phiếu nhập: " + ex.Message;
            }

            return RedirectToAction("DetailsPhieuNhap", new { id });
        }

        // ===== TỪ CHỐI PHIẾU NHẬP =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoiPhieuNhap(int id, string ghiChu)
        {
            if (!IsAdminRole())
            {
                TempData["msg"] = "Bạn không có quyền từ chối phiếu này.";
                return RedirectToAction("DetailsPhieuNhap", new { id });
            }

            try
            {
                // 2 = Từ chối
                db.CapNhatTrangThaiPhieuNhap(id, 2, ghiChu);
                TempData["msg"] = $"Đã từ chối phiếu nhập #{id}.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Lỗi từ chối phiếu nhập: " + ex.Message;
            }

            return RedirectToAction("DetailsPhieuNhap", new { id });
        }

        
        // GET: Admin/Kho/DanhSachPhieuNhap?page=1
        public ActionResult DanhSachPhieuNhap(int page = 1)
        {
            const int pageSize = 10;

            int totalRows;
            var list = db.GetDanhSachPhieuNhap(null, page, pageSize, out totalRows);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalRows / (double)pageSize);

            return View(list);
        }

        // GET: Admin/Kho/TimPhieuNhap?q=...
        public ActionResult TimPhieuNhap(string q)
        {
            // Khi live search, không cần phân trang, lấy top 50 cho nhẹ
            int totalRows;
            var list = db.GetDanhSachPhieuNhap(q, 1, 50, out totalRows);

            return PartialView("_PhieuNhapTableBody", list);
        }

        public ActionResult DetailsPhieuNhap(int id)
        {
            var model = db.GetChiTietPhieuNhap(id); // trả về PhieuNhapDetailsViewModel
            if (model == null)
            {
                return HttpNotFound();
            }
            return View(model);
        }



        // ===== XUẤT KHO =====

        [HttpGet]
        public ActionResult CreateXuat(int? maCoSoNhan)
        {
            // Lấy MaNV theo username đăng nhập
            var username = User.Identity.Name;
            var maNv = nvDb.GetMaNVByUsername(username);

            var vm = new PhieuXuatCreateViewModel
            {
                NgayXuat = DateTime.Today,
                MaNV = maNv,
                MaCoSoNhan = maCoSoNhan ?? 0,
            };

            ViewBag.CoSoList = new SelectList(
                db.GetDanhSachCoSo(), "MaCoSo", "TenCoSo", maCoSoNhan);

            // Lấy lô từ KHO TỔNG
            vm.DanhSachLo = db.GetLoChoXuatTuKhoTong();

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CreateXuat(PhieuXuatCreateViewModel model)
        {
            // Lấy lại MaNV từ username cho chắc chắn đúng FK
            var username = User.Identity.Name;
            var maNv = nvDb.GetMaNVByUsername(username);
            model.MaNV = maNv;

            ViewBag.CoSoList = new SelectList(
                db.GetDanhSachCoSo(), "MaCoSo", "TenCoSo", model.MaCoSoNhan);

            // ==== VALIDATE CƠ SỞ NHẬN ====
            if (model.MaCoSoNhan <= 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn Cơ sở nhận.");
            }

            // ==== LẤY CÁC DÒNG ĐƯỢC CHỌN ====
            var chiTiet = new List<(string MaLo, int SoLuong)>();

            if (model.DanhSachLo != null)
            {
                foreach (var lo in model.DanhSachLo)
                {
                    if (lo.Chon && lo.SoLuongXuat > 0)
                    {
                        if (lo.SoLuongXuat > lo.TonKho)
                        {
                            ModelState.AddModelError("",
                                $"Lô {lo.MaLo}: số lượng xuất ({lo.SoLuongXuat}) vượt quá số lượng còn lại ({lo.TonKho}).");
                        }
                        chiTiet.Add((lo.MaLo, lo.SoLuongXuat));
                    }
                }
            }

            if (chiTiet.Count == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất một lô và nhập số lượng > 0.");
            }

            // Nếu lỗi -> nạp lại danh sách lô từ kho tổng rồi return view
            if (!ModelState.IsValid)
            {
                var listLo = db.GetLoChoXuatTuKhoTong();

                if (model.DanhSachLo != null && listLo != null)
                {
                    // ghép lại để giữ trạng thái check + số lượng user nhập
                    model.DanhSachLo = listLo.Select(x =>
                    {
                        var old = model.DanhSachLo.FirstOrDefault(o => o.MaLo == x.MaLo);
                        return new LoTonKhoXuatItem
                        {
                            MaLo = x.MaLo,
                            TenVacXin = x.TenVacXin,
                            HanSuDung = x.HanSuDung,
                            DonGia = x.DonGia,
                            TonKho = x.TonKho,
                            Chon = old?.Chon ?? false,
                            SoLuongXuat = old?.SoLuongXuat ?? 0
                        };
                    }).ToList();
                }
                else
                {
                    model.DanhSachLo = listLo;
                }

                return View(model);
            }

            // ==== TẠO PHIẾU ====
            try
            {
                decimal tongTien = 0m;

                // Tính tổng tiền từ DonGia (giá lô / hoặc giá 1 liều tuỳ cách bạn đang dùng)
                if (model.DanhSachLo != null)
                {
                    foreach (var lo in model.DanhSachLo.Where(x => x.Chon && x.SoLuongXuat > 0))
                    {
                        tongTien += lo.DonGia * lo.SoLuongXuat;
                    }
                }

                // Fallback nếu cần, có thể bỏ nếu không dùng nữa
                if (tongTien <= 0 && chiTiet.Count > 0)
                {
                    tongTien = db.TinhTongTien(chiTiet);
                }

                DateTime ngayXuat = model.NgayXuat.GetValueOrDefault(DateTime.Today);

                int maPX = db.TaoPhieuXuatTuKhoTong(
                    maNv,
                    ngayXuat,
                    model.MaCoSoNhan,
                    chiTiet,
                    tongTien
                );

                TempData["msg"] = $"Đã tạo phiếu xuất #{maPX}";
                return RedirectToAction("DanhSachPhieuXuat");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi tạo phiếu xuất: " + ex.Message);

                // nạp lại danh sách lô cho view
                var listLo = db.GetLoChoXuatTuKhoTong();
                model.DanhSachLo = listLo;

                return View(model);
            }
        }
        public ActionResult DanhSachPhieuXuat(int page = 1)
        {
            const int pageSize = 10;

            int totalRows;
            var list = db.GetDanhSachPhieuXuat(null, page, pageSize, out totalRows);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalRows / (double)pageSize);

            return View(list);
        }

        public ActionResult TimPhieuXuat(string q)
        {
            int totalRows;
            var list = db.GetDanhSachPhieuXuat(q, 1, 50, out totalRows);

            return PartialView("_PhieuXuatTableBody", list);
        }


        // ===== CHI TIẾT PHIẾU XUẤT =====
        [HttpGet]
        public ActionResult DetailsPhieuXuat(int id)
        {
            var vm = db.GetPhieuXuatDetails(id);
            if (vm == null)
                return HttpNotFound("Không tìm thấy phiếu xuất.");
            return View(vm);
        }

        // ===== CẬP NHẬT TRẠNG THÁI PHIẾU XUẤT =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateTrangThaiPhieuXuat(int id, int trangThaiMoi)
        {
            try
            {
                db.CapNhatTrangThaiPhieuXuat(id, trangThaiMoi);
                TempData["msg"] = "Cập nhật trạng thái phiếu xuất thành công!";
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Lỗi khi cập nhật trạng thái: " + ex.Message;
            }
            return RedirectToAction("DanhSachPhieuXuat");
        }

        // ===== DUYỆT PHIẾU XUẤT =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DuyetPhieuXuat(int id)
        {
            if (!IsAdminRole())
            {
                TempData["msg"] = "Bạn không có quyền duyệt phiếu này.";
                return RedirectToAction("DetailsPhieuXuat", new { id });
            }

            try
            {
                // Gọi hàm duyệt + cập nhật tồn kho
                db.DuyetPhieuXuatKhoTong(id);
                TempData["msg"] = $"Đã duyệt phiếu xuất #{id}. Tồn kho đã được cập nhật.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Lỗi duyệt phiếu xuất: " + ex.Message;
            }
            return RedirectToAction("DetailsPhieuXuat", new { id });
        }

        // ===== TỪ CHỐI PHIẾU XUẤT =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoiPhieuXuat(int id, string ghiChu)
        {
            if (!IsAdminRole())
            {
                TempData["msg"] = "Bạn không có quyền từ chối phiếu này.";
                return RedirectToAction("DetailsPhieuXuat", new { id });
            }

            try
            {
                db.CapNhatTrangThaiPhieuXuat(id, 2, ghiChu);
                TempData["msg"] = $"Đã từ chối phiếu xuất #{id}";
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Lỗi từ chối phiếu xuất: " + ex.Message;
            }
            return RedirectToAction("DetailsPhieuXuat", new { id });
        }
    }
}
