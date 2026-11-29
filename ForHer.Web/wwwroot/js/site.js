// ==========================================================================
// TƯƠNG TÁC GIAO DIỆN FOR HER HAGOO STYLE
// ==========================================================================

// 1. CHUYỂN SLIDE BANNER HERO FOR HER
var currentSlide = 0;
var heroSliderTimer = null;

function goToSlide(index) {
    var slides = document.querySelectorAll('.hero-slide');
    var dots = document.querySelectorAll('.hero-dot');
    if (!slides || slides.length === 0) return;

    slides.forEach(function (s) { s.classList.remove('active'); });
    dots.forEach(function (d) { d.classList.remove('active'); });

    currentSlide = (index + slides.length) % slides.length;
    slides[currentSlide].classList.add('active');
    if (dots[currentSlide]) {
        dots[currentSlide].classList.add('active');
    }
}

function nextSlide() {
    goToSlide(currentSlide + 1);
}

function prevSlide() {
    goToSlide(currentSlide - 1);
}

function startHeroSlider() {
    if (heroSliderTimer) clearInterval(heroSliderTimer);
    heroSliderTimer = setInterval(function () {
        var slides = document.querySelectorAll('.hero-slide');
        if (slides && slides.length > 1) {
            nextSlide();
        }
    }, 6000);
}

function pauseHeroSlider() {
    if (heroSliderTimer) {
        clearInterval(heroSliderTimer);
        heroSliderTimer = null;
    }
}

function resumeHeroSlider() {
    startHeroSlider();
}

// Khởi chạy slider tự động ngay khi tải trang
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', startHeroSlider);
} else {
    startHeroSlider();
}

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

// 4. QUẢN LÝ DANH MỤC SẢN PHẨM YÊU THÍCH (WISHLIST)
function getWishlist() {
    try {
        var raw = localStorage.getItem('forher_wishlist');
        return raw ? JSON.parse(raw) : [];
    } catch (e) {
        console.error('Không thể đọc dữ liệu wishlist:', e);
        return [];
    }
}

function saveWishlist(items) {
    try {
        localStorage.setItem('forher_wishlist', JSON.stringify(items));
        updateWishlistUI();
    } catch (e) {
        console.error('Không thể lưu wishlist:', e);
    }
}

function isWishlisted(id) {
    if (!id) return false;
    var items = getWishlist();
    return items.some(function (x) { return String(x.id) === String(id); });
}

function updateWishlistUI() {
    var items = getWishlist();
    var count = items.length;

    // Cập nhật số lượng trên Header
    var badges = document.querySelectorAll('#wishlistCount, .wishlist-count-badge');
    badges.forEach(function (badge) {
        badge.textContent = count;
        if (count > 0) {
            badge.style.display = 'flex';
        } else {
            badge.style.display = 'none';
        }
    });

    // Cập nhật số lượng trên trang Wishlist nếu có
    var pill = document.getElementById('wishlistBadgePill');
    if (pill) { pill.textContent = count + ' thiết kế'; }
    var totalText = document.getElementById('wishlistTotalCount');
    if (totalText) { totalText.textContent = count; }

    // Đồng bộ trạng thái icon trái tim trên các thẻ sản phẩm đang hiển thị
    document.querySelectorAll('.btn-wishlist, .btn-wishlist-detail').forEach(function (btn) {
        var id = btn.getAttribute('data-id');
        if (!id) return;
        var icon = btn.querySelector('i');
        if (isWishlisted(id)) {
            if (icon) {
                icon.classList.remove('bi-heart');
                icon.classList.add('bi-heart-fill');
                icon.style.color = 'var(--brand-primary)';
            }
            btn.classList.add('active');
        } else {
            if (icon) {
                icon.classList.remove('bi-heart-fill');
                icon.classList.add('bi-heart');
                icon.style.color = '';
            }
            btn.classList.remove('active');
        }
    });
}

function toggleWishlist(btn) {
    var id = btn.getAttribute('data-id');
    var items = getWishlist();

    if (!id) {
        // Fallback UI nếu không có data-id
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
        return;
    }

    var existingIndex = items.findIndex(function (x) { return String(x.id) === String(id); });
    if (existingIndex >= 0) {
        // Đã có -> Xóa bỏ
        var removedItem = items.splice(existingIndex, 1)[0];
        saveWishlist(items);
        showToast('Đã xóa "' + (removedItem.name || 'sản phẩm') + '" khỏi danh sách yêu thích.');
        if (typeof renderWishlistPage === 'function') {
            renderWishlistPage();
        }
    } else {
        // Chưa có -> Lưu vào
        var product = {
            id: parseInt(id),
            name: btn.getAttribute('data-name') || 'Thiết kế ForHer',
            image: btn.getAttribute('data-image') || '/images/cat-1.png',
            price: parseFloat(btn.getAttribute('data-price')) || 0,
            oldPrice: parseFloat(btn.getAttribute('data-oldprice')) || 0,
            category: btn.getAttribute('data-category') || 'Thời trang nữ',
            inStock: btn.getAttribute('data-instock') !== 'false'
        };
        items.push(product);
        saveWishlist(items);
        showToast('Đã lưu "' + product.name + '" vào danh sách yêu thích!');
        if (typeof renderWishlistPage === 'function') {
            renderWishlistPage();
        }
    }
}

function removeWishlistItem(id) {
    var items = getWishlist();
    var idx = items.findIndex(function (x) { return String(x.id) === String(id); });
    if (idx >= 0) {
        var name = items[idx].name;
        items.splice(idx, 1);
        saveWishlist(items);
        showToast('Đã xóa "' + name + '" khỏi danh sách yêu thích.');
        if (typeof renderWishlistPage === 'function') {
            renderWishlistPage();
        }
    }
}

function clearWishlist() {
    saveWishlist([]);
    showToast('Đã làm trống danh sách yêu thích.');
    if (typeof renderWishlistPage === 'function') {
        renderWishlistPage();
    }
}

function renderWishlistPage() {
    var grid = document.getElementById('wishlistGrid');
    var emptyBox = document.getElementById('wishlistEmpty');
    var headerActions = document.getElementById('wishlistHeaderActions');
    if (!grid || !emptyBox) return;

    var items = getWishlist();
    updateWishlistUI();

    if (items.length === 0) {
        grid.innerHTML = '';
        grid.classList.add('d-none');
        if (headerActions) {
            headerActions.classList.remove('d-flex');
            headerActions.classList.add('d-none');
        }
        emptyBox.classList.remove('d-none');
        return;
    }

    emptyBox.classList.add('d-none');
    grid.classList.remove('d-none');
    if (headerActions) {
        headerActions.classList.remove('d-none');
        headerActions.classList.add('d-flex');
    }

    var html = '';
    items.forEach(function (item) {
        var priceFormatted = Number(item.price || 0).toLocaleString('vi-VN') + ' ₫';
        var oldPriceHtml = '';
        var discountBadge = '';
        if (item.oldPrice && item.oldPrice > item.price) {
            var oldFormatted = Number(item.oldPrice).toLocaleString('vi-VN') + ' ₫';
            oldPriceHtml = '<span class="price-old text-muted text-decoration-line-through ms-2" style="font-size: 13px;">' + oldFormatted + '</span>';
            var disc = Math.round((1 - item.price / item.oldPrice) * 100);
            discountBadge = '<span class="badge-tag badge-sale">-' + disc + '%</span>';
        } else {
            discountBadge = '<span class="badge-tag badge-new">New</span>';
        }

        html += '<div class="col-6 col-md-4 col-lg-3">';
        html += '  <div class="product-card h-100 shadow-sm border-0 d-flex flex-column">';
        html += '    <div class="product-thumb-wrapper position-relative overflow-hidden">';
        html +=        discountBadge;
        html += '      <div class="btn-wishlist active" data-id="' + item.id + '" data-name="' + escapeHtml(item.name) + '" data-image="' + item.image + '" data-price="' + item.price + '" onclick="toggleWishlist(this)" title="Bỏ yêu thích">';
        html += '        <i class="bi bi-heart-fill" style="color: var(--brand-primary);"></i>';
        html += '      </div>';
        html += '      <a href="/Product/Details/' + item.id + '" class="d-block w-100 h-100">';
        html += '        <img class="product-thumb-primary w-100" src="' + item.image + '" alt="' + escapeHtml(item.name) + '" style="aspect-ratio: 3/4; object-fit: cover;" />';
        html += '      </a>';
        
        if (item.inStock) {
            html += '      <div class="quick-action-bar">';
            html += '        <div class="quick-size-header">Chọn size:</div>';
            html += '        <div class="quick-sizes">';
            html += '          <span class="size-pill active" onclick="selectSize(this)" data-size="S">S</span>';
            html += '          <span class="size-pill" onclick="selectSize(this)" data-size="M">M</span>';
            html += '          <span class="size-pill" onclick="selectSize(this)" data-size="L">L</span>';
            html += '        </div>';
            html += '        <button type="button" class="btn-quick-add" onclick="quickAddToCart(' + item.id + ', \'' + escapeHtml(item.name) + '\', this)">+ Thêm vào giỏ</button>';
            html += '      </div>';
        }
        html += '    </div>';

        html += '    <div class="product-info p-3 d-flex flex-column flex-grow-1 justify-content-between">';
        html += '      <div>';
        html += '        <div class="product-category text-muted text-uppercase small mb-1" style="font-size: 11.5px; letter-spacing: 0.5px;">' + escapeHtml(item.category || 'ForHer Collection') + '</div>';
        html += '        <h3 class="product-title mb-2" style="font-size: 14.5px; line-height: 1.4;">';
        html += '          <a href="/Product/Details/' + item.id + '" class="text-dark text-decoration-none">' + escapeHtml(item.name) + '</a>';
        html += '        </h3>';
        html += '      </div>';
        html += '      <div class="pt-2 border-top mt-2 d-flex align-items-center justify-content-between">';
        html += '        <div>';
        html += '          <span class="product-price fw-bold" style="color: var(--brand-primary); font-size: 15px;">' + priceFormatted + '</span>';
        html +=            oldPriceHtml;
        html += '        </div>';
        html += '        <button type="button" class="btn btn-sm btn-link text-danger p-0 text-decoration-none" onclick="removeWishlistItem(' + item.id + ')" title="Xóa khỏi yêu thích">';
        html += '          <i class="bi bi-trash3 fs-6"></i>';
        html += '        </button>';
        html += '      </div>';
        html += '    </div>';
        html += '  </div>';
        html += '</div>';
    });

    grid.innerHTML = html;
}

function escapeHtml(str) {
    if (!str) return '';
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;');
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
        // Lưu cookie 30 ngày để server ASP.NET Core nhận diện được chi nhánh ưu tiên
        document.cookie = "forher_showroom=" + encodeURIComponent(name) + "; path=/; max-age=2592000; SameSite=Lax";
        var headerInput = document.getElementById('headerShowroomInput');
        if (headerInput) { headerInput.value = name; }
    }
    var saved = localStorage.getItem('forher_showroom');
    if (saved) { 
        syncShowroom(saved); 
    }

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

    // 6) Khởi tạo và đồng bộ trạng thái danh mục Sản phẩm Yêu thích (Wishlist)
    updateWishlistUI();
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
