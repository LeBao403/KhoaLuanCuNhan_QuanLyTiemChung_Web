$(document).ready(function () {
    const isStaff = AppConfig.isStaff;
    const loggedInUser = AppConfig.loggedInUserJson;
    const loggedInUserMaKH = AppConfig.loggedInUserMaKH;
    const preSelectedId = AppConfig.preSelectedId;

    // --- STATE ---
    let patientList = [];
    const MAX_PATIENTS = 5;

    // === (MỚI) YÊU CẦU 1: Thêm lại logic chọn sẵn User ===
    let currentSelectedCustomer = loggedInUser;

    // --- DOM ELEMENTS ---
    const patientListDiv = $('#patientList');
    const noPatientsMsg = $('#noPatientsMsg');
    const patientCountBadge = $('#patientCountBadge');
    const searchCustomerBtn = $('#searchCustomerBtn');
    const searchResultsWrapper = $('#customerSearchResultsWrapper');
    const searchResultsDiv = $('#customerSearchResults');
    const searchError = $('#searchError');
    const finalSubmitBtn = $('#finalSubmitBtn');
    const vaccineSelect = $('#vaccineSearchSelect');
    const centerSelect = $('#centerSelect');
    const appointmentDateInput = $('#appointmentDateFlatpickr');
    const addPatientToListBtn = $('#addPatientToListBtn');
    const relationshipSelect = $('#relationshipSelect');

    // --- HELPER FUNCTIONS ---
    const formatDateVN = (dateString) => {
        if (!dateString) return 'N/A';
        try {
            if (dateString.includes('/Date(')) {
                const timestamp = parseInt(dateString.match(/\/Date\((\d+)\)\//)[1]);
                const date = new Date(timestamp);
                return date.toLocaleDateString('vi-VN');
            }
            if (dateString.includes('T00:00:00')) {
                dateString = dateString.split('T')[0];
            }
            if (dateString.includes('-')) {
                const [year, month, day] = dateString.split('-');
                return `${day}/${month}/${year}`;
            }
            return dateString;
        } catch (e) {
            return dateString;
        }
    };

    function resetAppointmentFields() {
        centerSelect.val('');
        flatpickr(appointmentDateInput).clear();
        vaccineSelect.prop('disabled', true).val(null).trigger('change');
        vaccineSelect.data('select2').$container.find('.select2-selection__placeholder').text('Vui lòng chọn trung tâm trước');
        relationshipSelect.val('').prop('disabled', false);
        relationshipSelect.find('option').show();
    }

    // --- RENDER FUNCTION ---
    function renderPatientList() {
        // ... (Code render card của bạn giữ nguyên, bao gồm cả QuanHe) ...
        patientListDiv.empty();
        const uniquePeople = new Set(patientList.map(p => p.MaKH));
        const uniquePeopleCount = uniquePeople.size;

        if (patientList.length === 0) {
            noPatientsMsg.show();
        } else {
            noPatientsMsg.hide();
            patientList.forEach((appointment, index) => {
                let vaccineHtml = appointment.vaccines.map(v =>
                    `<li class="badge ${v.type === 'package' ? 'badge-package' : 'badge-vaccine'}">${v.text}</li>`
                ).join('');
                let genderIcon = (appointment.GioiTinh === "Nam") ? "bi-gender-male" : "bi-gender-female";

                const cardKey = `${appointment.MaKH}-${appointment.MaCoSo}-${appointment.NgayHen}`;
                const cardHtml = `
                    <div class="card patient-card" data-key="${cardKey}">
                        <div class="patient-card-header">
                            <h6><i class="bi bi-person-circle me-2"></i>${appointment.HoTen}</h6>
                            <button type="button" class="btn-close remove-patient-btn" aria-label="Xóa"></button>
                        </div>
                        <div class="patient-card-body">
                            <div class="info-grid">
                                <div class="info-item"><i class="bi bi-calendar-event"></i><strong>Ngày sinh:</strong> <span>${formatDateVN(appointment.NgaySinh)}</span></div>
                                <div class="info-item"><i class="bi ${genderIcon}"></i><strong>Giới tính:</strong> <span>${appointment.GioiTinh}</span></div>
                                <div class="info-item"><i class="bi bi-telephone-fill"></i><strong>SĐT:</strong> <span>${appointment.SDT}</span></div>
                                <div class="info-item"><i class="bi bi-people-fill"></i><strong>Quan hệ:</strong> <span>${appointment.QuanHe}</span></div>
                                <div class="info-item info-item-highlight"><i class="bi bi-hospital-fill"></i><strong>Trung tâm:</strong> <span>${appointment.TenCoSo || 'N/A'}</span></div>
                                <div class="info-item info-item-highlight"><i class="bi bi-clock-fill"></i><strong>Ngày hẹn:</strong> <span>${formatDateVN(appointment.NgayHen)}</span></div>
                                <div class="info-item"><i class="bi bi-geo-alt"></i><strong>Địa chỉ:</strong> <span>${appointment.DiaChi || 'N/A'}</span></div>
                            </div>
                            <h6 class="vaccine-title"><i class="bi bi-shield-check me-2"></i>Vắc xin / Gói trong lịch hẹn này:</h6>
                            <ul class="vaccine-list">${vaccineHtml}</ul>
                        </div>
                    </div>`;
                patientListDiv.append(cardHtml);
            });
        }
        patientCountBadge.text(`${uniquePeopleCount} / ${MAX_PATIENTS} Người`);
    }

    // --- EVENT HANDLERS ---

    $('#mainRegistrationForm').on('keydown', 'input', function (e) {
        if (e.keyCode === 13) {
            if ($(this).attr('id') === 'searchPhone' || $(this).attr('id') === 'searchDob') {
                e.preventDefault();
                searchCustomerBtn.click();
            } else { e.preventDefault(); }
        }
    });

    // 1. Tìm kiếm khách hàng
    searchCustomerBtn.on('click', () => {
        const phone = $('#searchPhone').val();
        const dob = $('#searchDob').val();
        if (!phone || !dob) { return; }

        searchResultsWrapper.show();
        searchResultsDiv.html('<p class="text-center text-muted">Đang tìm...</p>');
        searchError.hide();
        currentSelectedCustomer = null;

        // (MỚI) YÊU CẦU 1: Reset active của người đang login
        $('#loggedInUserResult .list-group-item').removeClass('active');
        $('#loggedInUserResult .select-found-customer-btn').html('<i class="bi bi-check-lg me-1"></i> Chọn (Bạn)');

        $.ajax({
            url: searchCustomerBtn.data('url-search-kh'),
            type: 'GET',
            data: { sdt: phone, ngaySinh: dob },
            success: function (response) {
                if (response.success) {
                    const kh = response.data;

                    // (MỚI) YÊU CẦU 1: Không hiển thị lại nếu kết quả trùng với người đang login
                    if (loggedInUser && kh.MaKH === loggedInUser.MaKH) {
                        searchResultsDiv.empty();
                        searchError.text("Đã tìm thấy bạn. Vui lòng chọn ở trên.").show();
                        return;
                    }

                    searchResultsDiv.html(`
                        <div class="list-group-item list-group-item-action d-flex justify-content-between align-items-center search-result-item">
                            <div>
                                <strong>${kh.HoTen}</strong> (${kh.MaKH})<br>
                                <small class="text-muted">Ngày sinh: ${formatDateVN(kh.NgaySinh)} | SĐT: ${kh.SDT}</small>
                            </div>
                            <a href="#" class="btn btn-sm btn-outline-primary select-found-customer-btn"
                               data-json='${JSON.stringify(kh)}'>
                                <i class="bi bi-check-lg me-1"></i> Chọn
                            </a>
                        </div>
                    `);
                } else {
                    searchResultsDiv.empty();
                    searchError.text(response.message).show();
                }
            },
            error: function () {
                searchResultsDiv.empty();
                searchError.text('Lỗi kết nối khi tìm kiếm.').show();
            }
        });
    });

    // 2. Chọn khách hàng từ kết quả tìm kiếm (SỬA LẠI)
    $('#customerSearchResultsWrapper').on('click', '.select-found-customer-btn', function (e) {
        e.preventDefault();

        // Reset tất cả
        $('.search-result-item').removeClass('active');
        $('#loggedInUserResult .select-found-customer-btn').html('<i class="bi bi-check-lg me-1"></i> Chọn (Bạn)');
        $('#customerSearchResults .select-found-customer-btn').html('<i class="bi bi-check-lg me-1"></i> Chọn');

        const khData = $(this).data('json');
        currentSelectedCustomer = khData;

        $(this).closest('.list-group-item').addClass('active');
        $(this).html('<i class="bi bi-check-lg me-1"></i> Đang chọn');

        // (Yêu cầu 2) Xử lý logic Quan Hệ
        if (loggedInUser && currentSelectedCustomer.MaKH === loggedInUser.MaKH) {
            relationshipSelect.val('Bản thân').prop('disabled', true);
            relationshipSelect.find('option:not([value="Bản thân"])').hide();
        } else {
            relationshipSelect.val('').prop('disabled', false);
            relationshipSelect.find('option[value="Bản thân"]').hide();
            relationshipSelect.find('option:not([value="Bản thân"])').show();
        }
        centerSelect.focus();
        return false;
    });

    // 3. NÚT THÊM VÀO DANH SÁCH
    addPatientToListBtn.on('click', () => {
        // ... (Code validate 5 trường (KH, QuanHe, CoSo, NgayHen, Vaccine) giữ nguyên) ...
        if (!currentSelectedCustomer) { alert("Vui lòng 'Chọn' một khách hàng trước."); return; }
        const selectedQuanHe = relationshipSelect.val();
        if (!selectedQuanHe) { alert("Vui lòng chọn mối quan hệ của người tiêm."); return; }
        const centerId = centerSelect.val();
        const centerName = $('#centerSelect option:selected').text();
        const appointmentDate = appointmentDateInput.val();
        const selectedVaccineData = vaccineSelect.select2('data');
        if (!selectedVaccineData || selectedVaccineData.length === 0 || !selectedVaccineData[0].id) { alert("Vui lòng chọn Vắc xin hoặc Gói vắc xin."); return; }
        if (!centerId || !appointmentDate) { alert("Vui lòng chọn Trung tâm và Ngày hẹn."); return; }

        // ... (Code xử lý logic thêm vào 'patientList' giữ nguyên) ...
        const selectedItem = selectedVaccineData[0];
        const selectedItemId = selectedItem.id;
        const selectedItemObject = {
            id: selectedItem.id,
            text: selectedItem.text,
            type: $(selectedItem.element).data('type') || (selectedItem.id.startsWith('GOI') ? 'package' : 'vaccine')
        };
        const uniquePeople = new Set(patientList.map(p => p.MaKH));
        const isNewPerson = !uniquePeople.has(currentSelectedCustomer.MaKH);
        if (isNewPerson && uniquePeople.size >= MAX_PATIENTS) { alert("Đã đạt giới hạn 5 người đăng ký."); return; }
        let existingAppointment = patientList.find(p => p.MaKH === currentSelectedCustomer.MaKH && p.MaCoSo === centerId && p.NgayHen === appointmentDate);
        if (existingAppointment) {
            if (existingAppointment.SelectedVaccineOrGoiIds.includes(selectedItemId)) { alert(`'${selectedItemObject.text}' đã có trong lịch hẹn này.`); return; }
            existingAppointment.SelectedVaccineOrGoiIds.push(selectedItemId);
            existingAppointment.vaccines.push(selectedItemObject);
        } else {
            const newAppointment = {
                ...currentSelectedCustomer,
                QuanHe: selectedQuanHe,
                MaCoSo: centerId,
                TenCoSo: centerName,
                NgayHen: appointmentDate,
                SelectedVaccineOrGoiIds: [selectedItemId],
                vaccines: [selectedItemObject]
            };
            patientList.push(newAppointment);
        }
        renderPatientList();

        relationshipSelect.val('').prop('disabled', false);
        relationshipSelect.find('option').show();
        flatpickr(appointmentDateInput).clear();
        vaccineSelect.val(null).trigger('change');
    });

    // 4. Xóa người tiêm khỏi danh sách
    patientListDiv.on('click', '.remove-patient-btn', function () {
        if (confirm('Bạn có chắc muốn xóa lịch hẹn này?')) {
            const key = $(this).closest('.patient-card').data('key');
            patientList = patientList.filter(p => `${p.MaKH}-${p.MaCoSo}-${p.NgayHen}`.toString() !== key.toString());
            renderPatientList();
        }
    });

    // 5. Hoàn tất đặt lịch
    finalSubmitBtn.on('click', function () {
        // ... (Code submit form và gán MaKHDK = loggedInUserMaKH giữ nguyên) ...
        const $form = $('#mainRegistrationForm');
        if (patientList.length === 0) { alert("Phải có ít nhất một lịch hẹn..."); return; }
        $form.find('input[name^="DanhSachNguoiTiem"]').remove();
        $form.find('input[name="MaKHDK"]').remove();
        $form.append(`<input type="hidden" name="MaKHDK" value="${loggedInUserMaKH}" />`);
        patientList.forEach((appointment, index) => { /*... code append input ...*/
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${index}].MaKH" value="${appointment.MaKH}" />`);
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${index}].QuanHe" value="${appointment.QuanHe}" />`);
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${index}].MaCoSo" value="${appointment.MaCoSo}" />`);
            $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${index}].NgayHen" value="${appointment.NgayHen}" />`);
            appointment.SelectedVaccineOrGoiIds.forEach((vcId, vcIndex) => {
                $form.append(`<input type="hidden" name="DanhSachNguoiTiem[${index}].SelectedVaccineOrGoiIds[${vcIndex}]" value="${vcId}" />`);
            });
        });
        $form.submit();
    });

    // --- KHỞI CHẠY LẦN ĐẦU ---

    // (MỚI) Hàm tự động chọn vắc xin (Yêu cầu 2)
    function checkPreSelectedVaccine(maCoSo) {
        if (preSelectedId && maCoSo) {
            const url = vaccineSelect.data('url-check-vaccine');

            // (MỚI) Hiển thị loading...
            vaccineSelect.prop('disabled', true);
            vaccineSelect.data('select2').$container.find('.select2-selection__placeholder').text('Đang kiểm tra vắc xin...');

            $.ajax({
                url: url,
                type: 'GET',
                data: { id: preSelectedId, maCoSo: maCoSo },
                success: function (response) {
                    vaccineSelect.prop('disabled', false); // Mở lại select
                    if (response.success) {
                        // (MỚI) Tạo <option> và chọn nó
                        var option = new Option(response.data.TenHienThi, response.data.Id, true, true);
                        vaccineSelect.append(option).trigger('change');
                    } else {
                        // Hết hàng
                        alert(`Vắc xin/Gói bạn chọn (${preSelectedId}) không có sẵn tại cơ sở này. Vui lòng chọn vắc xin/gói khác.`);
                        vaccineSelect.data('select2').$container.find('.select2-selection__placeholder').text('Tìm & chọn 1 Vắc xin/Gói...');
                    }
                },
                error: function () {
                    alert('Lỗi khi kiểm tra tồn kho vắc xin.');
                    vaccineSelect.prop('disabled', false);
                }
            });
        }
    }

    // (Vấn đề 1) Logic cho Select2 Vắc xin
    centerSelect.on('change', function () {
        const maCoSo = $(this).val();
        vaccineSelect.val(null).trigger('change'); // Xóa vắc xin cũ

        if (maCoSo) {
            vaccineSelect.prop('disabled', false);
            vaccineSelect.data('select2').$container.find('.select2-selection__placeholder').text('Tìm & chọn 1 Vắc xin/Gói...');

            // (MỚI) Gọi hàm kiểm tra vắc xin đã chọn
            checkPreSelectedVaccine(maCoSo);
        } else {
            vaccineSelect.prop('disabled', true);
            vaccineSelect.data('select2').$container.find('.select2-selection__placeholder').text('Vui lòng chọn trung tâm trước');
        }
    });

    // 1. Select2 Vắc xin
    vaccineSelect.select2({
        theme: "bootstrap-5",
        placeholder: vaccineSelect.find('option[value=""]').text(),
        closeOnSelect: true,
        allowClear: true,
        ajax: {
            url: vaccineSelect.data('url-search-vaccine'),
            dataType: 'json',
            delay: 250,
            data: function (params) {
                return {
                    term: params.term || "",
                    maCoSo: centerSelect.val()
                };
            },
            processResults: function (data) {
                return { results: data.results };
            }
        }
    });

    // 2. Flatpickr
    const flatpickrDobConfig = {
        locale: "vn", dateFormat: "Y-m-d", altInput: true,
        altFormat: "d/m/Y", maxDate: "today", disableMobile: true, allowInput: true
    };
    flatpickr("#searchDob", flatpickrDobConfig);
    flatpickr("#appointmentDateFlatpickr", {
        locale: "vn", dateFormat: "Y-m-d", altInput: true,
        altFormat: "d/m/Y", minDate: "today", disableMobile: true
    });

    // (MỚI) YÊU CẦU 1: Tự động điền SĐT/Ngày sinh của User
    if (loggedInUser) {
        $('#searchPhone').val(loggedInUser.SDT);
        flatpickr("#searchDob").setDate(loggedInUser.NgaySinh);
        // (MỚI) YÊU CẦU 2: Tự động chọn "Bản thân"
        relationshipSelect.val('Bản thân').prop('disabled', true);
        relationshipSelect.find('option:not([value="Bản thân"])').hide();
    }

    // 3. Render lần đầu
    renderPatientList();

    // 4. Hiển thị validation (nếu có)
    const $validationSummaryOnLoad = $('#mainValidationSummary');
    let errorText = "";
    $validationSummaryOnLoad.find('li').each(function () {
        errorText += $(this).text();
    });
    if (errorText.trim().length > 0) {
        $validationSummaryOnLoad.show();
    } else {
        $validationSummaryOnLoad.hide();
    }
});