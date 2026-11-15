
using ForHer.Web.Services;
using ForHer.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. ĐĂNG KÝ ASP.NET CORE MVC
// ==========================================
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<CartValidationService>();

// ==========================================
// 2. KẾT NỐI SQL SERVER
// ==========================================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ==========================================
// 3. CẤU HÌNH SESSION CHO GIỎ HÀNG
// ==========================================

// Bộ nhớ cache dùng để lưu dữ liệu Session
builder.Services.AddDistributedMemoryCache();

// Cấu hình Session
builder.Services.AddSession(options =>
{
    // Session hết hạn sau 60 phút không hoạt động
    options.IdleTimeout = TimeSpan.FromMinutes(60);

    // Không cho JavaScript truy cập Session Cookie
    options.Cookie.HttpOnly = true;

    // Cho phép Session Cookie hoạt động
    options.Cookie.IsEssential = true;

    // Chỉ gửi cookie qua HTTPS
    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    // Hạn chế gửi cookie trong yêu cầu từ website khác
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// ==========================================
// 4. KHỞI TẠO ỨNG DỤNG
// ==========================================
var app = builder.Build();

// ==========================================
// 5. CẤU HÌNH XỬ LÝ LỖI
// ==========================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ==========================================
// 6. MIDDLEWARE
// ==========================================

// Chuyển HTTP sang HTTPS
app.UseHttpsRedirection();

// Cho phép truy cập CSS, JS, hình ảnh trong wwwroot
app.UseStaticFiles();

// Kích hoạt Routing
app.UseRouting();

// Kích hoạt Session cho giỏ hàng
app.UseSession();

// Xử lý phân quyền
app.UseAuthorization();

// ==========================================
// 7. CẤU HÌNH ROUTE MẶC ĐỊNH
// ==========================================

// Giữ nguyên trang Admin làm trang chủ
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Index}/{id?}"
);

// ==========================================
// 8. CHẠY ỨNG DỤNG
// ==========================================
app.Run();
