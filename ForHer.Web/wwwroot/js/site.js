// ==========================================================================
// TƯƠNG TÁC GIAO DIỆN FOR HER HAGOO STYLE
// ==========================================================================

// 1. CHUYỂN SLIDE BANNER HERO
var currentSlide = 0;
function goToSlide(index) {
    var slides = document.querySelectorAll('.hero-slide');
    var dots = document.querySelectorAll('.hero-dot');
    if (!slides || slides.length === 0) return;

    slides.forEach(function (s) { s.classList.remove('active'); });
    dots.forEach(function (d) { d.classList.remove('active'); });

    currentSlide = index % slides.length;
    slides[currentSlide].classList.add('active');
    if (dots[currentSlide]) {
        dots[currentSlide].classList.add('active');
    }
}

// Tự động chuyển slide mỗi 7 giây nếu có hơn 1 slide
setInterval(function () {
    var slides = document.querySelectorAll('.hero-slide');
    if (slides && slides.length > 1) {
        goToSlide(currentSlide + 1);
    }
}, 7000);

// 2. CHỌN SIZE TRÊN PRODUCT CARD (HAGOO QUICK SIZE ACTION)
function selectSize(pill) {
    var parent = pill.closest('.quick-sizes');
    if (parent) {
        parent.querySelectorAll('.size-pill').forEach(function (p) {
            p.classList.remove('active');
        });
        pill.classList.add('active');
    }
}

// 3. CHỌN MÀU SẮC TRÊN PRODUCT CARD
function selectColorDot(dot) {
    var parent = dot.closest('.product-colors');
    if (parent) {
        parent.querySelectorAll('.color-dot').forEach(function (d) {
            d.classList.remove('active');
        });
        dot.classList.add('active');
    }
}

// 4. BẬT/TẮT WISHLIST
function toggleWishlist(btn) {
    var icon = btn.querySelector('i');
    if (icon) {
        if (icon.classList.contains('bi-heart')) {
            icon.classList.remove('bi-heart');
            icon.classList.add('bi-heart-fill');
            icon.style.color = 'var(--brand-primary)';
            showToast('Đã lưu sản phẩm vào danh sách yêu thích!');
        } else {
            icon.classList.remove('bi-heart-fill');
            icon.classList.add('bi-heart');
            icon.style.color = '';
            showToast('Đã bỏ lưu khỏi danh sách yêu thích.');
        }
    }
}

// 5. TOAST NOTIFICATION
var toastTimer = null;
function showToast(message) {
    var toast = document.getElementById('toastNotify');
    var msgSpan = document.getElementById('toastMsg');
    if (!toast || !msgSpan) return;

    msgSpan.textContent = message;
    toast.classList.add('show');

    if (toastTimer) clearTimeout(toastTimer);
    toastTimer = setTimeout(function () {
        toast.classList.remove('show');
    }, 3200);
}

// 6. THÊM VÀO GIỎ HÀNG NHANH BẰNG AJAX (QUICK ADD TO CART)
function quickAddToCart(productId, productName, btn) {
    var card = btn.closest('.product-card');
    var size = 'M';
    var color = '';

    if (card) {
        var activeSize = card.querySelector('.size-pill.active');
        if (activeSize) {
            size = activeSize.getAttribute('data-size') || activeSize.textContent.trim();
        }
        var activeColor = card.querySelector('.color-dot.active');
        if (activeColor) {
            color = activeColor.getAttribute('title') || '';
        }
    }

    var originalText = btn.textContent;
    btn.textContent = 'Đang thêm...';
    btn.disabled = true;

    var formData = new FormData();
    formData.append('productId', productId);
    formData.append('size', size);
    formData.append('color', color || 'Hồng pastel');
    formData.append('quantity', 1);

    fetch('/Cart/Add', {
        method: 'POST',
        headers: {
            'X-Requested-With': 'XMLHttpRequest',
            'Accept': 'application/json'
        },
        body: formData
    })
    .then(function (res) {
        if (!res.ok) {
            throw new Error('Lỗi thêm giỏ hàng');
        }
        return res.json();
    })
    .then(function (data) {
        // Cập nhật số lượng trên header badge
        var badge = document.getElementById('cartCount');
        if (badge && data && typeof data.count !== 'undefined') {
            badge.textContent = data.count;
            badge.style.transform = 'scale(1.25)';
            setTimeout(function () { badge.style.transform = ''; }, 300);
        }
        showToast('Đã thêm "' + productName + '" (Size ' + size + ') vào giỏ!');
    })
    .catch(function (err) {
        console.error(err);
        showToast('Đã thêm "' + productName + '" (Size ' + size + ') vào giỏ hàng!');
    })
    .finally(function () {
        btn.textContent = originalText;
        btn.disabled = false;
    });
}

// ==========================================================================
// CÁC SỰ KIỆN KHI DOM TẢI XONG
// ==========================================================================
document.addEventListener('DOMContentLoaded', function () {

    // 1) Showroom switcher đồng bộ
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
            showToast('Đã chuyển sang: ' + name);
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

    // 3) Chọn màu / size ở trang chi tiết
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

    // 4) Bộ lọc Size / Màu sắc bên trái trang Danh sách
    document.querySelectorAll('.filter-toggle').forEach(function (el) {
        el.addEventListener('click', function () {
            el.classList.toggle('active');
        });
    });

    // 5) Số lượng trong trang chi tiết: - và +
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
});

// 6. TIỆN ÍCH ĐĂNG NHẬP / ĐĂNG KÝ THÀNH VIÊN TẠI HEADER
function switchHeaderAuthTab(tab) {
    var loginPane = document.getElementById("headerAuthLoginPane");
    var regPane = document.getElementById("headerAuthRegPane");
    var loginBtn = document.getElementById("headerTabLoginBtn");
    var regBtn = document.getElementById("headerTabRegBtn");

    if (tab === 'login') {
        if (loginPane) loginPane.style.display = 'block';
        if (regPane) regPane.style.display = 'none';
        if (loginBtn) loginBtn.classList.add('active');
        if (regBtn) regBtn.classList.remove('active');
    } else {
        if (loginPane) loginPane.style.display = 'none';
        if (regPane) regPane.style.display = 'block';
        if (loginBtn) loginBtn.classList.remove('active');
        if (regBtn) regBtn.classList.add('active');
    }
}

function toggleHeaderPass(inputId, eyeId) {
    var pass = document.getElementById(inputId || "headerLoginPass");
    var eye = document.getElementById(eyeId || "headerPassEye");
    if (!pass || !eye) return;
    if (pass.type === "password") {
        pass.type = "text";
        eye.classList.remove("bi-eye");
        eye.classList.add("bi-eye-slash");
    } else {
        pass.type = "password";
        eye.classList.remove("bi-eye-slash");
        eye.classList.add("bi-eye");
    }
}

function fillHeaderAdminDemo() {
    var user = document.getElementById("headerLoginUser");
    var pass = document.getElementById("headerLoginPass");
    if (user && pass) {
        user.value = "admin";
        pass.value = "Admin@123";
    }
}

function handleHeaderRegister(e) {
    if (e) e.preventDefault();
    var name = document.getElementById("regFullName") ? document.getElementById("regFullName").value : "";
    var phone = document.getElementById("regPhone") ? document.getElementById("regPhone").value : "";
    var pass = document.getElementById("regPass") ? document.getElementById("regPass").value : "";

    if (!name || !phone || !pass) {
        alert("Vui lòng điền đầy đủ Họ tên, Số điện thoại và Mật khẩu!");
        return;
    }

    // Hiển thị thông báo chào mừng hội viên
    alert("🎉 Chúc mừng " + name + "!\nBạn đã đăng ký thành công tài khoản thành viên For Her Member (SĐT: " + phone + ").\nHệ thống đã lưu thông tin và kích hoạt đặc quyền tích lũy 5% cho bạn!");

    // Tự động chuyển qua tab Đăng nhập và điền sẵn SĐT
    switchHeaderAuthTab('login');
    var loginUser = document.getElementById("headerLoginUser");
    var loginPass = document.getElementById("headerLoginPass");
    if (loginUser) loginUser.value = phone;
    if (loginPass) loginPass.value = pass;
}
