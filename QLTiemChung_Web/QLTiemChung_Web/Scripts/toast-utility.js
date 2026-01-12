// File: ~/Scripts/toast-utility.js

function showToast(type, title, message, delay = 5000) {

    // 1. Map Icon & Color
    const colorMap = {
        'info': '#0dcaf0',
        'success': '#198754',
        'warning': '#ffc107',
        'danger': '#dc3545'
    };

    const iconMap = {
        'info': 'fas fa-info-circle',
        'success': 'fas fa-check-circle',
        'warning': 'fas fa-exclamation-triangle',
        'danger': 'fas fa-times-circle'
    };

    const toastColor = colorMap[type] || '#ccc';
    const iconClass = iconMap[type] || 'fas fa-info-circle';

    // 2. Kiểm tra hoặc tạo container
    let container = document.getElementById('toast-container');
    if (!container) {
        container = document.createElement('div');
        container.id = 'toast-container';
        container.className = 'toast-container';
        document.body.appendChild(container);
    }

    // 3. Tạo Toast Element
    const toastEl = document.createElement('div');
    toastEl.className = `toast-custom ${type}`;

    toastEl.innerHTML = `
        <div class="toast-icon">
            <i class="${iconClass}"></i>
        </div>
        <div class="toast-content">
            <div class="toast-title">${title}</div>
            <div class="toast-message">${message}</div>
        </div>
        <button class="toast-close" type="button">
            <i class="fas fa-times"></i>
        </button>
        <div class="toast-progress">
            <div class="toast-progress-bar" style="background-color: ${toastColor};"></div>
        </div>
    `;

    // 4. Animation Progress Bar
    const progressBar = toastEl.querySelector('.toast-progress-bar');
    if (progressBar) {
        progressBar.style.animationDuration = `${delay / 1000}s`;
    }

    // Thêm vào DOM
    container.appendChild(toastEl);

    // 5. Hàm xóa toast
    const removeToast = (element) => {
        if (!element) return;
        element.classList.add('slide-out');
        // Đợi animation chạy xong (0.6s) mới xóa khỏi DOM
        setTimeout(() => {
            if (element && element.parentElement) {
                element.parentElement.removeChild(element);
            }
        }, 600);
    };

    // 6. Hẹn giờ tự tắt
    const timer = setTimeout(() => {
        removeToast(toastEl);
    }, delay);

    // 7. Xử lý nút Đóng (Sử dụng addEventListener thay vì onclick)
    const closeBtn = toastEl.querySelector('.toast-close');
    if (closeBtn) {
        closeBtn.addEventListener('click', function (e) {
            e.stopPropagation(); // Ngăn sự kiện nổi bọt
            clearTimeout(timer); // Hủy hẹn giờ tự tắt
            removeToast(toastEl); // Tắt ngay
        });
    }
}

//let notifications = document.querySelector('.notifications');
//function createToast_success(text) {
//    let type = 'success';
//    let icon = 'fa-solid fa-circle-check';
//    let title = 'Success';
//    let newToast = document.createElement('div');
//    newToast.innerHTML = `
//        <div class="toast ${type}">
//            <i class="${icon}"></i>
//            <div class="content">
//                <div class="title">${title}</div>
//                <span>${text}</span>
//            </div>
//            <i class="fa-solid fa-xmark close-btn"></i>
//        </div>`;
//    notifications.appendChild(newToast);
//    newToast.timeOut = setTimeout(
//        () => newToast.remove(), 5000
//    );

//    // Gắn sự kiện click cho nút đóng
//    let closeButton = newToast.querySelector('.close-btn');
//    closeButton.addEventListener('click', function () {
//        newToast.remove();
//    });
//}

//function createToast_error(text) {
//    let type = 'error';
//    let icon = 'fa-solid fa-circle-exclamation';
//    let title = 'Error';
//    let newToast = document.createElement('div');
//    newToast.innerHTML = `
//        <div class="toast ${type}">
//            <i class="${icon}"></i>
//            <div class="content">
//                <div class="title">${title}</div>
//                <span>${text}</span>
//            </div>
//            <i class="fa-solid fa-xmark close-btn"></i>
//        </div>`;
//    notifications.appendChild(newToast);
//    newToast.timeOut = setTimeout(
//        () => newToast.remove(), 5000
//    );

//    // Gắn sự kiện click cho nút đóng
//    let closeButton = newToast.querySelector('.close-btn');
//    closeButton.addEventListener('click', function () {
//        newToast.remove();
//    });
//}

//function createToast_warning(text) {
//    let type = 'warning';
//    let icon = 'fa-solid fa-triangle-exclamation';
//    let title = 'Warning';
//    let newToast = document.createElement('div');
//    newToast.innerHTML = `
//        <div class="toast ${type}">
//            <i class="${icon}"></i>
//            <div class="content">
//                <div class="title">${title}</div>
//                <span>${text}</span>
//            </div>
//            <i class="fa-solid fa-xmark close-btn"></i>
//        </div>`;
//    notifications.appendChild(newToast);
//    newToast.timeOut = setTimeout(
//        () => newToast.remove(), 5000
//    );

//    // Gắn sự kiện click cho nút đóng
//    let closeButton = newToast.querySelector('.close-btn');
//    closeButton.addEventListener('click', function () {
//        newToast.remove();
//    });
//}

//function createToast_info(text) {
//    let type = 'info';
//    let icon = 'fa-solid fa-circle-info';
//    let title = 'Info';
//    let newToast = document.createElement('div');
//    newToast.innerHTML = `
//        <div class="toast ${type}">
//            <i class="${icon}"></i>
//            <div class="content">
//                <div class="title">${title}</div>
//                <span>${text}</span>
//            </div>
//            <i class="fa-solid fa-xmark close-btn"></i>
//        </div>`;
//    notifications.appendChild(newToast);
//    newToast.timeOut = setTimeout(
//        () => newToast.remove(), 5000
//    );

//    // Gắn sự kiện click cho nút đóng
//    let closeButton = newToast.querySelector('.close-btn');
//    closeButton.addEventListener('click', function () {
//        newToast.remove();
//    });
//}