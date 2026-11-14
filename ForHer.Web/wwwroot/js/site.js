// Các hiệu ứng tương tác cho giao diện khách hàng (tuần 4 - chưa kết nối CSDL)
document.addEventListener('DOMContentLoaded', function () {

    // 1) Chọn showroom: đồng bộ hiển thị ở Header và trang Chi tiết sản phẩm
    var label = document.getElementById('showroomLabel');
    var detailLabel = document.getElementById('detailShowroomName');
    function syncShowroom(name) {
        if (label) { label.textContent = name; }
        if (detailLabel) { detailLabel.textContent = name; }
    }
    var saved = localStorage.getItem('forher_showroom');
    if (saved) { syncShowroom(saved); }

    document.querySelectorAll('.showroom-item').forEach(function (item) {
        item.addEventListener('click', function (e) {
            e.preventDefault();
            var name = item.getAttribute('data-name');
            syncShowroom(name);
            localStorage.setItem('forher_showroom', name);
        });
    });

    // 2) Trang chi tiết: bấm ảnh nhỏ thì đổi ảnh lớn
    var mainImage = document.getElementById('mainImage');
    var thumbs = document.querySelectorAll('.thumb');
    thumbs.forEach(function (t) {
        t.addEventListener('click', function () {
            if (mainImage) { mainImage.src = t.getAttribute('data-full'); }
            thumbs.forEach(function (x) { x.classList.remove('active'); });
            t.classList.add('active');
        });
    });

    // 3) Chọn màu / size ở trang chi tiết: sáng viền và cập nhật tên đã chọn
    var sizeInput = document.getElementById('selectedSizeInput');
    var colorInput = document.getElementById('selectedColorInput');

    document.querySelectorAll('.option-group').forEach(function (group) {
        var buttons = group.querySelectorAll('.option-btn');
        var output = group.querySelector('.option-selected');
        buttons.forEach(function (btn) {
            btn.addEventListener('click', function () {
                buttons.forEach(function (b) { b.classList.remove('active'); });
                btn.classList.add('active');
                var val = btn.getAttribute('data-value');
                if (output) { output.textContent = val; }

                if (btn.classList.contains('size-btn') && sizeInput) {
                    sizeInput.value = val;
                }
                if (btn.classList.contains('color-btn') && colorInput) {
                    colorInput.value = val;
                }
            });
        });
    });

    // 4) Bộ lọc Size / Màu sắc bên trái trang Danh sách: bấm chọn/bỏ chọn
    document.querySelectorAll('.filter-toggle').forEach(function (el) {
        el.addEventListener('click', function () {
            el.classList.toggle('active');
        });
    });

    // 5) Số lượng: nút - và + (giới hạn 1–10 theo quy tắc BR-07)
    var qty = document.getElementById('qtyInput');
    var minus = document.getElementById('qtyMinus');
    var plus = document.getElementById('qtyPlus');
    if (qty && minus && plus) {
        minus.addEventListener('click', function () {
            var v = parseInt(qty.value, 10);
            if (v > 1) { qty.value = v - 1; }
        });
        plus.addEventListener('click', function () {
            var v = parseInt(qty.value, 10);
            if (v < 10) { qty.value = v + 1; }
        });
    }

    // 6) Nút thêm vào giỏ: submit form đến Cart/Add trực tiếp
    // (Đã được xử lý bởi thẻ <form> trong Details.cshtml)
});
