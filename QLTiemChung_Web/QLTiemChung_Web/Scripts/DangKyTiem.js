$(document).ready(function () {
    // Lấy cấu hình từ Razor (nếu có)
    const isStaff = (typeof AppConfig !== 'undefined') ? AppConfig.isStaff : false;
    const nameForGioiTinh = (typeof AppConfig !== 'undefined') ? AppConfig.nameForGioiTinh : "GioiTinh";

    // --- STATE ---
    let patientList = [];
    const MAX_PATIENTS = 5;
    let currentSelectedCustomer = null;

    // --- DOM ELEMENTS ---
    const patientListDiv = $('#patientList');
    const noPatientsMsg = $('#noPatientsMsg');
    const patientCountBadge = $('#patientCountBadge');
    const searchCustomerTab = $('#search-customer-tab');
    const newCustomerTab = $('#new-customer-tab');
    const searchCustomerBtn = $('#searchCustomerBtn');
    const searchResultsWrapper = $('#customerSearchResultsWrapper');
    const searchResultsDiv = $('#customerSearchResults');
    const searchError = $('#searchError');

    const finalSubmitBtn = $('#finalSubmitBtn');
    const vaccineSelect = $('#vaccineSearchSelect');
    const centerSelect = $('#centerSelect');
    const appointmentDateInput = $('#appointmentDateFlatpickr');

    const addPatientToListBtn = $('#addPatientToListBtn');
    const saveNewCustomerBtn = $('#saveNewCustomerBtn');

    const newGuardianCheck = $('#newGuardianCheck');
    const newGuardianFields = $('#newGuardianFields');
    const antiForgeryToken = $('input[name="__RequestVerificationToken"]').val();

    // --- HELPER FUNCTIONS ---
    const formatDateVN = (dateString) => {
        if (!dateString) return 'N/A';
        try {
            // Xử lý định dạng /Date(xxx)/
            if (dateString.includes('/Date(')) {
                const timestamp = parseInt(dateString.match(/\/Date\((\d+)\)\//)[1]);
                const date = new Date(timestamp);
                return date.toLocaleDateString('en-GB'); // dd/mm/yyyy
            }
            // Xử lý ISO string hoặc yyyy-MM-dd
            if (dateString.includes('T') || dateString.includes('-')) {
                const d = new Date(dateString);
                if (!isNaN(d.getTime())) {
                    const day = d.getDate().toString().padStart(2, '0');
                    const month = (d.getMonth() + 1).toString().padStart(2, '0');
                    const year = d.getFullYear();
                    return `${day}/${month}/${year}`;
                }
            }
            return dateString;
        } catch (e) { return dateString; }
    };

    function resetAppointmentFields() {
        if (!isStaff) centerSelect.val('');
        // Reset Flatpickr
        if (document.querySelector("#appointmentDateFlatpickr")._flatpickr)
            document.querySelector("#appointmentDateFlatpickr")._flatpickr.clear();

        vaccineSelect.val(null).trigger('change');
    }

    // --- RENDER FUNCTION ---
    function renderPatientList() {
        patientListDiv.empty();
        const uniquePeople = new Set(patientList.map(p => p.MaKH));
        const uniquePeopleCount = uniquePeople.size;

        if (patientList.length === 0) {
            noPatientsMsg.show();
        } else {
            noPatientsMsg.hide();
            patientList.forEach((appointment, index) => {

                // LOGIC HIỂN THỊ VẮC XIN (SỬA)
                let vaccineHtml = '';
                if (appointment.vaccines && appointment.vaccines.length > 0) {
                    vaccineHtml = appointment.vaccines.map(v =>
                        `<span class="badge bg-info text-dark me-1 mb-1 border">${v.text}</span>`
                    ).join('');
                } else {
                    // Nếu không chọn vắc xin -> Hiển thị Badge khác
                    vaccineHtml = `<span class="badge bg-secondary text-white mb-1"><i class="bi bi-chat-square-text"></i> Khám tư vấn (Chưa chọn vắc xin)</span>`;
                }

                const cardKey = `${appointment.MaKH}-${appointment.MaCoSo}-${appointment.NgayHen}`;

                const cardHtml = `
                    <div class="card mb-3 border-start border-4 border-primary shadow-sm patient-card" data-key="${cardKey}">
                        <div class="card-body">
                            <div class="d-flex justify-content-between align-items-start">
                                <div>
                                    <h6 class="fw-bold text-primary mb-1"><i class="bi bi-person-circle me-2"></i>${appointment.HoTen}</h6>
                                    <div class="text-muted small mb-2">Mã KH: ${appointment.MaKH} | Ngày sinh: ${formatDateVN(appointment.NgaySinh)}</div>
                                    
                                    <div class="mb-1"><i class="bi bi-hospital me-1"></i> <strong>${appointment.TenCoSo}</strong></div>
                                    <div class="mb-2"><i class="bi bi-calendar-event me-1"></i> <strong>${formatDateVN(appointment.NgayHen)}</strong></div>
                                    
                                    <div class="mt-2">
                                        <small class="fw-bold text-secondary d-block mb-1">Dịch vụ đăng ký:</small>
                                        ${vaccineHtml}
                                    </div>
                                </div>
                                <button type="button" class="btn-close remove-patient-btn" aria-label="Xóa"></button>
                            </div>
                        </div>
                    </div>`;
                patientListDiv.append(cardHtml);
            });
        }

        patientCountBadge.text(`${uniquePeopleCount} / ${MAX_PATIENTS} Người`);

        const canAddMorePeople = uniquePeopleCount < MAX_PATIENTS;
        newCustomerTab.prop('disabled', !canAddMorePeople);
        if (!canAddMorePeople && newCustomerTab.hasClass('active')) {
            searchCustomerTab.click();
        }
    }

    // --- EVENT HANDLERS ---

    // Chặn Enter submit form
    $('#mainRegistrationForm').on('keydown', 'input', function (e) {
        if (e.keyCode === 13) {
            e.preventDefault();
            // Nếu đang ở ô tìm kiếm thì trigger tìm kiếm
            if ($(this).attr('id') === 'searchPhone') searchCustomerBtn.click();
            return false;
        }
    });

    // 1. Tìm kiếm khách hàng
    searchCustomerBtn.on('click', () => {
        const phone = $('#searchPhone').val();
        const dob = $('#searchDob').val();
        if (!phone || !dob) return;

        searchResultsWrapper.show();
        searchResultsDiv.html('<div class="text-center py-3"><div class="spinner-border spinner-border-sm text-primary"></div> Đang tìm...</div>');
        searchError.hide();

        $.ajax({
            url: searchCustomerBtn.data('url-search-kh'), type: 'GET', data: { sdt: phone, ngaySinh: dob },
            success: function (res) {
                if (res.success) {
                    const kh = res.data;
                    searchResultsDiv.html(`
                        <div class="list-group-item list-group-item-action d-flex justify-content-between align-items-center mt-2 border-primary">
                            <div>
                                <strong>${kh.HoTen}</strong> <span class="badge bg-light text-dark border ms-1">${kh.MaKH}</span><br>
                                <small class="text-muted">Ngày sinh: ${formatDateVN(kh.NgaySinh)} | SĐT: ${kh.SDT}</small>
                            </div>
                            <button class="btn btn-sm btn-primary select-found-customer-btn" data-json='${JSON.stringify(kh)}'>
                                <i class="bi bi-check2"></i> Chọn
                            </button>
                        </div>
                    `);
                } else {
                    searchResultsDiv.empty(); searchError.text(res.message).show();
                }
            },
            error: function () { searchResultsDiv.empty(); searchError.text('Lỗi kết nối.').show(); }
        });
    });

    // 2. Chọn khách hàng
    searchResultsDiv.on('click', '.select-found-customer-btn', function (e) {
        e.preventDefault();
        currentSelectedCustomer = $(this).data('json');

        // UI Feedback
        searchResultsDiv.find('.list-group-item').removeClass('active border-primary');
        $(this).closest('.list-group-item').addClass('active border-primary');

        $('#bookingInfoSection').slideDown();
        // Scroll nhẹ xuống phần chọn
        $('html, body').animate({
            scrollTop: $("#bookingInfoSection").offset().top - 100
        }, 500);

        return false;
    });

    // 3. NÚT THÊM VÀO DANH SÁCH (LOGIC QUAN TRỌNG ĐÃ SỬA)
    addPatientToListBtn.on('click', () => {
        if (!currentSelectedCustomer) { alert("Vui lòng tìm và 'Chọn' một khách hàng trước."); return; }

        const centerId = centerSelect.val();
        const centerName = $('#centerSelect option:selected').text();
        const appointmentDate = appointmentDateInput.val();

        if (!centerId || !appointmentDate) {
            alert("Vui lòng chọn Trung tâm và Ngày hẹn.");
            return;
        }

        // Lấy vắc xin (nếu có)
        const selectedVaccineData = vaccineSelect.select2('data');
        let vaccineIds = [];
        let vaccineObjs = [];

        // LOGIC MỚI: Cho phép không chọn vắc xin (Mảng rỗng)
        if (selectedVaccineData && selectedVaccineData.length > 0) {
            selectedVaccineData.forEach(item => {
                if (item.id) {
                    vaccineIds.push(item.id);
                    vaccineObjs.push({ id: item.id, text: item.text });
                }
            });
        }
        // BỎ đoạn check vaccineIds.length === 0 -> Cho phép đi tiếp (Nhánh B)

        // Kiểm tra giới hạn 5 người
        const uniquePeople = new Set(patientList.map(p => p.MaKH));
        if (!uniquePeople.has(currentSelectedCustomer.MaKH) && uniquePeople.size >= MAX_PATIENTS) {
            alert("Đã đạt giới hạn 5 người đăng ký."); return;
        }

        // Kiểm tra trùng lịch hẹn (Gộp vắc xin nếu trùng)
        let existing = patientList.find(p => p.MaKH === currentSelectedCustomer.MaKH && p.MaCoSo === centerId && p.NgayHen === appointmentDate);

        if (existing) {
            if (vaccineIds.length === 0) {
                alert("Lịch hẹn khám tư vấn này đã tồn tại trong danh sách.");
                return;
            }
            // Gộp vắc xin mới vào
            let addedCount = 0;
            vaccineIds.forEach((vid, idx) => {
                if (!existing.SelectedVaccineOrGoiIds.includes(vid)) {
                    existing.SelectedVaccineOrGoiIds.push(vid);
                    existing.vaccines.push(vaccineObjs[idx]);
                    addedCount++;
                }
            });
            if (addedCount === 0) {
                alert("Các vắc xin này đã có trong lịch hẹn."); return;
            }
        } else {
            // Tạo mới (Có thể rỗng vắc xin)
            patientList.push({
                ...currentSelectedCustomer,
                QuanHe: "Bản thân", // Mặc định
                MaCoSo: centerId,
                TenCoSo: centerName,
                NgayHen: appointmentDate,
                SelectedVaccineOrGoiIds: vaccineIds, // Mảng ID (có thể rỗng)
                vaccines: vaccineObjs // Mảng Object hiển thị (có thể rỗng)
            });
        }

        renderPatientList();
        resetAppointmentFields();

        // Reset lại giao diện tìm kiếm để sẵn sàng cho người tiếp theo
        $('#bookingInfoSection').slideUp();
        searchResultsWrapper.hide();
        searchResultsDiv.empty();
        $('#searchPhone').val('');
        if (document.querySelector("#searchDob")._flatpickr)
            document.querySelector("#searchDob")._flatpickr.clear();

        currentSelectedCustomer = null;
    });

    // 4. Xóa khỏi danh sách
    patientListDiv.on('click', '.remove-patient-btn', function () {
        if (confirm('Bạn muốn xóa lịch hẹn này?')) {
            const key = $(this).closest('.patient-card').data('key');
            patientList = patientList.filter(p => `${p.MaKH}-${p.MaCoSo}-${p.NgayHen}` !== key);
            renderPatientList();
        }
    });

    // 5. SUBMIT FORM CUỐI CÙNG
    finalSubmitBtn.on('click', function () {
        if (patientList.length === 0) { alert("Danh sách trống. Vui lòng thêm ít nhất 1 người."); return; }

        const $form = $('#mainRegistrationForm');

        // Xóa sạch input cũ (nếu có) để tránh trùng lặp khi bấm nhiều lần
        $form.find('input[name^="DanhSachNguoiTiem"]').remove();
        $form.find('input[name="MaKHDK"]').remove();

        // Set MaKHDK (Người đại diện = Người đầu tiên trong list)
        $form.append(`<input type="hidden" name="MaKHDK" value="${patientList[0].MaKH}" />`);

        // Tạo Input Hidden cho từng người
        patientList.forEach((p, idx) => {
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${idx}].MaKH" value="${p.MaKH}" />`);
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${idx}].QuanHe" value="${p.QuanHe}" />`);
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${idx}].MaCoSo" value="${p.MaCoSo}" />`);
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${idx}].NgayHen" value="${p.NgayHen}" />`);

            // Nếu có vắc xin thì tạo input, không có thì thôi (Controller sẽ nhận List rỗng)
            if (p.SelectedVaccineOrGoiIds && p.SelectedVaccineOrGoiIds.length > 0) {
                p.SelectedVaccineOrGoiIds.forEach((vid, vIdx) => {
                    $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${idx}].SelectedVaccineOrGoiIds[${vIdx}]" value="${vid}" />`);
                });
            }
        });

        // Nếu là Staff, enable lại dropdown cơ sở để submit được giá trị
        if (isStaff) centerSelect.prop('disabled', false);

        $form.submit();
    });

    // 6. Lưu Khách Mới (Tab 2)
    saveNewCustomerBtn.on('click', () => {
        const data = {
            __RequestVerificationToken: antiForgeryToken,
            HoTen: $('#newHoTen').val(),
            NgaySinh: $('#newNgaySinh').val(),
            GioiTinh: $(`input[name="${nameForGioiTinh}"]:checked`).val(),
            SDT: $('#newPhone').val(),
            CCCD: $('#newCCCD').val(),
            Email: $('#newEmail').val(),
            DiaChi: $('#newAddress').val(),
            CoNguoiGiamHo: newGuardianCheck.is(':checked'),
            NGH_HoTen: $('#newGuardianHoTen').val(),
            NGH_SDT: $('#newGuardianPhone').val(),
            NGH_MoiQuanHe: $('#newGuardianRelationship').val()
        };

        $.ajax({
            url: saveNewCustomerBtn.data('url-add-kh'), type: 'POST', data: data,
            success: function (res) {
                if (res.success) {
                    alert("Thêm khách hàng thành công!");
                    // Reset form
                    $('#newHoTen').val(''); $('#newPhone').val(''); $('#newAddress').val('');
                    // Chuyển tab và điền sẵn SĐT
                    $('#searchPhone').val(res.data.SDT);
                    if (document.querySelector("#searchDob")._flatpickr)
                        document.querySelector("#searchDob")._flatpickr.setDate(res.data.NgaySinh);

                    searchCustomerTab.click();
                } else {
                    alert('Lỗi: ' + res.message);
                }
            },
            error: function () { alert('Lỗi hệ thống.'); }
        });
    });

    // Toggle Guardian Fields
    newGuardianCheck.on('change', () => newGuardianFields.toggle(newGuardianCheck.is(':checked')));

    // --- INITIALIZATION ---
    // 1. Select2 (Hỗ trợ tìm kiếm)
    vaccineSelect.select2({
        theme: "bootstrap-5",
        placeholder: 'Tìm & chọn Vắc xin (Để trống nếu chỉ khám)...', // Placeholder rõ nghĩa
        allowClear: true,
        width: '100%',
        ajax: {
            url: vaccineSelect.data('url-search-vaccine'),
            dataType: 'json', delay: 250,
            data: function (params) { return { term: params.term || "" }; },
            processResults: function (data) { return { results: data.results }; }
        }
    });

    // 2. Flatpickr (Lịch)
    const fpConfig = { locale: "vn", dateFormat: "Y-m-d", altInput: true, altFormat: "d/m/Y", maxDate: "today", disableMobile: true, allowInput: true };
    flatpickr("#searchDob", fpConfig);
    flatpickr("#newNgaySinh", fpConfig);

    flatpickr("#appointmentDateFlatpickr", {
        locale: "vn", dateFormat: "Y-m-d", altInput: true, altFormat: "d/m/Y",
        defaultDate: "today",  // <--- Tự động chọn ngày hôm nay
        allowInput: true,
        minDate: "today", // Chặn ngày quá khứ
        disableMobile: true
    });

    // Render lần đầu (trống)
    renderPatientList();

    // Check validation server-side
    const $valSum = $('#mainValidationSummary');
    if ($valSum.find('li').length > 0 && $valSum.find('li').text() !== "") $valSum.show(); else $valSum.hide();
});