// Tương tác cho Giao diện Quản trị Admin OMS
document.addEventListener('DOMContentLoaded', function () {
    // 1. Đóng / mở Sidebar trên màn hình nhỏ
    var sidebar = document.getElementById('adminSidebar');
    var openBtn = document.getElementById('openSidebarBtn');
    var closeBtn = document.getElementById('closeSidebarBtn');

    if (openBtn && sidebar) {
        openBtn.addEventListener('click', function () {
            sidebar.classList.add('show');
        });
    }
    if (closeBtn && sidebar) {
        closeBtn.addEventListener('click', function () {
            sidebar.classList.remove('show');
        });
    }

    // 2. Hàm bật Toast thông báo cho các nút Lưu / Xóa / Cập nhật
    var toastEl = document.getElementById('adminActionToast');
    var toastMsg = document.getElementById('adminToastMessage');
    window.showAdminToast = function (message) {
        if (toastEl && toastMsg && window.bootstrap) {
            toastMsg.innerHTML = '<i class="bi bi-check-circle-fill text-success me-2"></i>' + message;
            var toast = bootstrap.Toast.getOrCreateInstance(toastEl);
            toast.show();
        } else {
            alert(message);
        }
    };

    // 3. Tự động sinh đường dẫn Slug khi gõ tên Danh mục / Sản phẩm
    var catNameInput = document.getElementById('categoryNameInput');
    var catSlugInput = document.getElementById('categorySlugInput');
    if (catNameInput && catSlugInput) {
        catNameInput.addEventListener('input', function () {
            var slug = catNameInput.value
                .toLowerCase()
                .normalize('NFD')
                .replace(/[\u0300-\u036f]/g, '')
                .replace(/đ/g, 'd')
                .replace(/[^a-z0-9\s-]/g, '')
                .trim()
                .replace(/\s+/g, '-');
            catSlugInput.value = slug;
        });
    }

    // 4. Đổi ảnh xem trước trong form Sản phẩm / Danh mục
    var imgSelect = document.getElementById('sampleImageSelect');
    var imgPreview = document.getElementById('formImagePreview');
    if (imgSelect && imgPreview) {
        imgSelect.addEventListener('change', function () {
            imgPreview.src = imgSelect.value;
        });
    }
});
