function initializeKhamSangLoc(config) {
    const urls = config.urls;
    const currentDoctorId = config.maBacSi;

    $(document).ready(function () {
        console.log("--- KSL Script: FINAL FIXED (No Scroll & Smooth) ---");

        const els = {
            searchBtn: document.getElementById('searchBtn'),
            searchPhone: document.getElementById('searchPhone'),
            searchNgayHen: document.getElementById('searchNgayHen'),
            listSection: document.getElementById('patientListSection'),
            listContainer: document.getElementById('patientListContainer'),
            spinner: document.getElementById('searchSpinner'),
            noMsg: document.getElementById('noPatientsMessage'),
            dateDisplay: document.getElementById('listDateDisplay'),
            infoContainer: document.getElementById('patientInfoContainer'),
            formContainer: document.getElementById('screeningFormContainer'),
            form: document.getElementById('screeningForm'),
            checklist: document.getElementById('medicalHistoryChecklist'),
            historyInput: document.getElementById('historySearchInput'),
            conclusion: document.getElementById('KetLuan'),
            hiddenMaPhieu: document.getElementById('maPhieu'),
            hiddenMaKH: document.getElementById('maKH_hidden'),
            hiddenMaBacSi: document.getElementById('maBacSiKham'),
            vacSection: document.getElementById('vaccineIndicationSection'),
            vacInput: document.getElementById('vaccineSearchInput'),
            vacResults: document.getElementById('vaccineSearchResults'),
            vacTable: document.getElementById('assignedVaccineTableBody'),
            vacEmptyMsg: document.getElementById('emptyVaccineMsg')
        };

        // 1. KHỞI TẠO LỊCH (FLATPICKR)
        if (els.searchNgayHen) {
            flatpickr(els.searchNgayHen, { locale: "vn", dateFormat: "Y-m-d", defaultDate: "today", altInput: true, altFormat: "d/m/Y" });
        }

        // Lịch ngày khám: Cấu hình allowInput để tránh mobile keyboard nhảy lên
        const fpNgayKham = flatpickr("#ngayKham", {
            locale: "vn",
            dateFormat: "Y-m-d",
            defaultDate: new Date(),
            allowInput: true
        });

        // Load danh sách lần đầu
        filterAndRenderAppointments();

        if (els.searchBtn) els.searchBtn.addEventListener('click', filterAndRenderAppointments);

        // --- 2. XỬ LÝ CLICK CHỌN BỆNH NHÂN (FIX CUỘN & HIỆU ỨNG) ---
        if (els.listContainer) {
            els.listContainer.addEventListener('click', function (e) {
                // Ngăn chặn hành vi mặc định của trình duyệt (tránh nhảy anchor)
                e.preventDefault();

                const btn = e.target.closest('.select-patient-btn');
                if (!btn) return;

                // UI Active
                els.listContainer.querySelectorAll('.select-patient-btn').forEach(b => b.classList.remove('active'));
                btn.classList.add('active');

                const d = btn.dataset;

                // Reset Form
                if (els.form) els.form.reset();
                if (els.conclusion) { els.conclusion.value = ""; els.conclusion.className = 'form-select'; }

                // FIX QUAN TRỌNG: setDate tham số thứ 2 là 'false' để KHÔNG trigger sự kiện onChange (tránh focus & cuộn)
                if (fpNgayKham) {
                    fpNgayKham.setDate(new Date(), false);
                } else {
                    document.getElementById('ngayKham').value = new Date().toISOString().split('T')[0];
                }

                // Điền Hidden Inputs & Info text
                if (els.hiddenMaPhieu) els.hiddenMaPhieu.value = d.maphieu;
                if (els.hiddenMaKH) els.hiddenMaKH.value = d.makh;
                if (els.hiddenMaBacSi) els.hiddenMaBacSi.value = currentDoctorId;

                setText('patientName', d.hoten);
                setText('patientMaKH', d.makh);
                setText('patientDob', formatDateVN(d.ngaysinh));
                setText('patientGender', d.gioitinh);

                // --- HIỆU ỨNG MƯỢT MÀ ---

                // 1. Ẩn form cũ ngay lập tức
                $(els.infoContainer).hide();
                $(els.formContainer).hide();

                // 2. Hiện Info (Fade In)
                $(els.infoContainer).fadeIn(300);

                // 3. Hiện Form (Slide Down - Trượt xuống)
                // Dùng setTimeout nhẹ để Info hiện xong thì Form mới trượt ra -> Đẹp hơn
                setTimeout(() => {
                    $(els.formContainer).slideDown(600, "swing");
                    // TUYỆT ĐỐI KHÔNG DÙNG scrollIntoView Ở ĐÂY
                }, 100);

                // Hiện phần Vaccine
                if (els.vacSection) {
                    $(els.vacSection).show();
                    loadAssignedVaccines(d.maphieu);
                }

                populatePatientHistory(d.makh);
                loadOldScreeningData(d.maphieu);

                // Return false để chắc chắn không cuộn
                return false;
            });
        }

        // --- CÁC PHẦN LOGIC KHÁC GIỮ NGUYÊN ---

        if (els.conclusion) {
            els.conclusion.addEventListener('change', function () {
                this.classList.remove('text-success', 'text-danger');
                if (this.value === 'Đủ điều kiện') this.classList.add('text-success');
                else if (this.value === 'Không đủ điều kiện') this.classList.add('text-danger');
            });
        }

        if (els.historyInput && els.checklist) {
            els.historyInput.addEventListener('input', function () {
                const val = this.value.toLowerCase().trim();
                els.checklist.querySelectorAll('li').forEach(li => {
                    if (li.textContent.toLowerCase().includes(val)) $(li).slideDown(150);
                    else $(li).slideUp(150);
                });
            });
        }

        // Vaccine Search Dropdown Slide
        let searchTimeout;
        if (els.vacInput) {
            els.vacInput.addEventListener('keydown', e => { if (e.key === 'Enter') { e.preventDefault(); return false; } });
            els.vacInput.addEventListener('input', function () {
                const kw = this.value.trim();
                clearTimeout(searchTimeout);
                if (kw.length < 2) { $(els.vacResults).slideUp(200); return; }
                searchTimeout = setTimeout(() => {
                    $.get(urls.searchVaccine, { kw: kw }, res => { if (res.success) renderVaccineSearchResults(res.data); });
                }, 300);
            });
        }
        document.addEventListener('click', e => {
            if (els.vacInput && els.vacResults && !els.vacInput.contains(e.target) && !els.vacResults.contains(e.target))
                $(els.vacResults).slideUp(200);
        });

        // Load Vaccine
        function loadAssignedVaccines(maPhieu) {
            if (!els.vacTable) return;
            $(els.vacTable).css('opacity', 0.5); // Mờ đi khi đang load
            $.get(urls.getDanhSachMuiTiem, { maPhieu: maPhieu }, function (res) {
                $(els.vacTable).css('opacity', 1);
                els.vacTable.innerHTML = '';
                if (res.success && res.data && res.data.length > 0) {
                    hide(els.vacEmptyMsg);
                    res.data.forEach(v => {
                        const tr = document.createElement('tr');
                        tr.style.animation = "fadeIn 0.5s"; // Animation dòng mới
                        const price = new Intl.NumberFormat('vi-VN').format(v.Gia);
                        const tenVac = v.MaLo ? v.TenVacXin : '<span class="text-muted fst-italic small">Chưa chọn vắc xin</span>';
                        const maLoDisp = v.MaLo ? v.MaLo : '-';
                        let btnDel = '';
                        if (v.DaTiem) btnDel = '<span class="badge bg-secondary">Đã tiêm</span>';
                        else if (!v.MaLo) btnDel = '<span class="text-muted small">---</span>';
                        else btnDel = `<button type="button" class="btn btn-sm btn-outline-danger btn-del-vaccine" data-id="${v.MaChiTiet}"><i class="bi bi-trash"></i></button>`;

                        tr.innerHTML = `<td class="fw-bold text-primary">${tenVac}</td><td>${maLoDisp}</td><td>${price}</td><td class="text-center">${btnDel}</td>`;
                        els.vacTable.appendChild(tr);
                    });
                    $(els.vacTable).find('.btn-del-vaccine').off('click').on('click', function (e) {
                        e.preventDefault(); e.stopPropagation();
                        if (confirm('Xóa mũi tiêm này?')) removeVaccine($(this).data('id'), maPhieu);
                    });
                } else {
                    show(els.vacEmptyMsg);
                }
            });
        }

        function renderVaccineSearchResults(data) {
            if (!els.vacResults) return;
            els.vacResults.innerHTML = '';
            if (!data || data.length === 0) {
                els.vacResults.innerHTML = '<div class="p-2 text-muted text-center">Không tìm thấy.</div>';
            } else {
                const listGroup = document.createElement('div');
                listGroup.className = 'list-group list-group-flush';
                data.forEach(v => {
                    const item = document.createElement('div');
                    item.className = 'list-group-item d-flex justify-content-between align-items-center list-group-item-action';
                    item.style.cursor = 'pointer';
                    item.innerHTML = `<div><div class="fw-bold text-dark">${v.TenVacXin}</div><small class="text-muted">Lô: <strong>${v.MaLoGoiY}</strong> | Tồn: ${v.TonKho}</small></div><div><span class="badge bg-light text-dark border me-2">${new Intl.NumberFormat('vi-VN').format(v.Gia)}</span><button type="button" class="btn btn-primary btn-sm btn-add-vaccine"><i class="bi bi-plus-lg"></i> Chọn</button></div>`;
                    item.addEventListener('click', function (e) {
                        e.preventDefault(); e.stopPropagation();
                        addVaccine(v.MaLoGoiY);
                        $(els.vacResults).slideUp(200);
                        if (els.vacInput) els.vacInput.value = '';
                    });
                    listGroup.appendChild(item);
                });
                els.vacResults.appendChild(listGroup);
            }
            $(els.vacResults).slideDown(200);
        }

        function addVaccine(maLo) {
            $.post(urls.addVaccine, { maPhieu: els.hiddenMaPhieu.value, maLo: maLo }, res => {
                if (res.success) loadAssignedVaccines(els.hiddenMaPhieu.value); else alert("Lỗi: " + res.msg);
            });
        }
        function removeVaccine(id, maPhieu) {
            $.post(urls.removeVaccine, { id: id }, res => {
                if (res.success) loadAssignedVaccines(maPhieu); else alert("Lỗi: " + res.msg);
            });
        }

        function filterAndRenderAppointments() {
            const sdt = els.searchPhone.value; const date = els.searchNgayHen.value;
            if (!date) return;
            $(els.listContainer).fadeOut(200, function () {
                show(els.listSection); show(els.spinner);
                if (els.listContainer) els.listContainer.innerHTML = '';
                hideDetails();
                $.get(urls.searchHenKham, { sdt: sdt, ngayHen: date }, res => {
                    hide(els.spinner);
                    if (els.dateDisplay) els.dateDisplay.textContent = formatDateVN(date);
                    if (res.success && res.data.length > 0) {
                        hide(els.noMsg);
                        renderList(res.data);
                        $(els.listContainer).fadeIn(300);
                    } else {
                        show(els.noMsg);
                    }
                });
            });
        }

        function renderList(data) {
            if (!els.listContainer) return;
            data.forEach(app => {
                const btn = document.createElement('button');
                btn.type = 'button';
                btn.className = 'list-group-item list-group-item-action select-patient-btn';
                Object.assign(btn.dataset, { maphieu: app.MaPhieu, makh: app.MaKH, hoten: app.HoTen, ngaysinh: app.NgaySinh, gioitinh: app.GioiTinh });
                let badge = app.KetLuanKham ? (app.KetLuanKham === 'Đủ điều kiện' ? '<span class="badge bg-success">Đủ ĐK</span>' : '<span class="badge bg-danger">KĐK</span>') : '';
                btn.innerHTML = `<div class="d-flex align-items-center"><span class="patient-stt me-3">${app.STT || '-'}</span><div><h6 class="mb-0 fw-bold">${app.HoTen} ${badge}</h6><small class="text-muted">#${app.MaPhieu}</small></div></div>`;
                els.listContainer.appendChild(btn);
            });
        }

        function hideDetails() {
            $(els.infoContainer).hide();
            $(els.formContainer).hide();
            $(els.vacSection).hide();
        }
        function populatePatientHistory(maKH) {
            if (!els.checklist) return;
            els.checklist.querySelectorAll('input').forEach(i => i.checked = false);
            $.get(urls.getTienSu, { maKH: maKH }, res => { if (res.success) res.data.forEach(id => { const c = document.getElementById(`tsyt-${id}`); if (c) c.checked = true; }); });
        }
        function loadOldScreeningData(maPhieu) {
            $.get(urls.getPhieuKham, { maPhieu: maPhieu }, res => {
                if (res.success && res.data) {
                    const d = res.data;
                    ['ChieuCao', 'CanNang', 'Mach', 'HuyetAp', 'NhipTho', 'GhiChu'].forEach(k => setValue(k, d[k]));
                    if (els.conclusion) { els.conclusion.value = d.KetLuan; els.conclusion.dispatchEvent(new Event('change')); }
                }
            });
        }
        function show(el) { if (el) el.style.display = 'block'; }
        function hide(el) { if (el) el.style.display = 'none'; }
        function setText(id, val) { const el = document.getElementById(id); if (el) el.textContent = val || ''; }
        function setValue(id, val) { const el = document.getElementById(id); if (el && val) el.value = val; }
        function formatDateVN(str) { if (!str) return ''; return str.includes("/Date") ? new Date(parseInt(str.match(/\d+/)[0])).toLocaleDateString('en-GB') : new Date(str).toLocaleDateString('en-GB'); }
    });
}