using ForHer.Web.Data;
using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Controllers;

/// <summary>
/// Quản lý Xác thực tài khoản Khách hàng thành viên và Quản trị viên (KH8.1, KH8.2, QT6.1 trong SRS)
/// </summary>
public class AccountController : Controller
{
    private readonly SignInManager<AppUser> _signInManager;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly ApplicationDbContext _db;

    public AccountController(
        SignInManager<AppUser> signInManager,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        ApplicationDbContext db)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _roleManager = roleManager;
        _db = db;
    }

    // =========================================================================
    // 1. ĐĂNG NHẬP (KH8.2)
    // =========================================================================

    // GET: /Account/Login
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    // POST: /Account/Login
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        // Hỗ trợ đăng nhập linh hoạt bằng: UserName, Email hoặc Số điện thoại
        var input = vm.UserName?.Trim() ?? string.Empty;
        var user = await _userManager.FindByNameAsync(input)
                   ?? await _userManager.FindByEmailAsync(input)
                   ?? await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == input);

        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Tài khoản hoặc mật khẩu không chính xác.");
            return View(vm);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, vm.Password, vm.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return await RedirectUserAfterAuth(user, vm.ReturnUrl);
        }

        ModelState.AddModelError(string.Empty, "Tài khoản hoặc mật khẩu không chính xác.");
        return View(vm);
    }

    // =========================================================================
    // 2. ĐĂNG KÝ THÀNH VIÊN (KH8.1 & BR-24)
    // =========================================================================

    // GET: /Account/Register
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        return View(new RegisterVM { ReturnUrl = returnUrl });
    }

    // POST: /Account/Register
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var phone = vm.Phone.Trim();
        var email = vm.Email.Trim().ToLower();

        // Kiểm tra BR-24: Email và Số điện thoại phải là duy nhất trên toàn hệ thống
        var existingPhone = await _userManager.Users.AnyAsync(u => u.PhoneNumber == phone || u.UserName == phone);
        if (existingPhone)
        {
            ModelState.AddModelError(nameof(vm.Phone), "Số điện thoại này đã được đăng ký tài khoản. Vui lòng đăng nhập hoặc sử dụng số khác.");
            return View(vm);
        }

        var existingEmail = await _userManager.FindByEmailAsync(email);
        if (existingEmail is not null)
        {
            ModelState.AddModelError(nameof(vm.Email), "Địa chỉ email này đã tồn tại trong hệ thống. Vui lòng đăng nhập hoặc chọn email khác.");
            return View(vm);
        }

        // Tạo tài khoản Identity
        var user = new AppUser
        {
            UserName = phone, // Dùng số điện thoại làm định danh duy nhất (Username)
            Email = email,
            PhoneNumber = phone,
            FullName = vm.FullName.Trim(),
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        var result = await _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }
            return View(vm);
        }

        // Đảm bảo vai trò "Customer" tồn tại và gán cho tài khoản mới
        if (!await _roleManager.RoleExistsAsync("Customer"))
        {
            await _roleManager.CreateAsync(new AppRole("Customer") { Description = "Khách hàng thành viên For Her Club" });
        }
        await _userManager.AddToRoleAsync(user, "Customer");

        // Đồng bộ bản ghi vào bảng Customers để liên kết Giỏ hàng & Đơn hàng
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
        if (customer is null)
        {
            customer = new Customer
            {
                FullName = vm.FullName.Trim(),
                Phone = phone,
                Email = email,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
        }

        // Đăng nhập tự động ngay sau khi đăng ký thành công
        await _signInManager.SignInAsync(user, isPersistent: true);

        // Chuyển hướng
        TempData["SuccessMessage"] = $"Chào mừng {vm.FullName} đã gia nhập For Her Privilege Club!";
        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return Redirect(vm.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    // =========================================================================
    // 3. ĐĂNG XUẤT (KH8.2)
    // =========================================================================

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // =========================================================================
    // 4. QUÊN MẬT KHẨU & KHÔI PHỤC QUA SMS OTP
    // =========================================================================

    // GET: /Account/ForgotPassword
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordVM { Step = 1 });
    }

    // POST: /Account/ForgotPassword
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordVM vm)
    {
        // BƯỚC 1: XÁC MINH SỐ ĐIỆN THOẠI & PHÁT MÃ SMS OTP
        if (vm.Step == 1)
        {
            var input = vm.PhoneOrUsername?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(input))
            {
                ModelState.AddModelError(nameof(vm.PhoneOrUsername), "Vui lòng nhập số điện thoại hoặc tên đăng nhập.");
                return View(vm);
            }

            var user = await _userManager.FindByNameAsync(input)
                       ?? await _userManager.FindByEmailAsync(input)
                       ?? await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == input);

            if (user is null)
            {
                ModelState.AddModelError(nameof(vm.PhoneOrUsername), "Không tìm thấy tài khoản nào khớp với số điện thoại hoặc thông tin này.");
                return View(vm);
            }

            // Sinh mã OTP ngẫu nhiên 6 chữ số
            var random = new Random();
            var otp = random.Next(100000, 999999).ToString();

            // Lưu mã OTP và UserId vào Session
            HttpContext.Session.SetString("ForgotOtp", otp);
            HttpContext.Session.SetString("ForgotUserId", user.Id);
            HttpContext.Session.SetString("ForgotUserPhone", input);

            // Mô phỏng tin nhắn SMS gửi đến điện thoại khách hàng
            vm.SimulatedSms = $"[FOR HER SMS] Mã OTP khôi phục mật khẩu của quý khách là {otp}. Mã có hiệu lực trong 5 phút. Vui lòng không chia sẻ cho bất kỳ ai.";
            vm.OtpCode = otp; // Điền sẵn gợi ý để thầy cô/bạn demo tức thì
            vm.Step = 2;
            ModelState.Clear();
            return View(vm);
        }

        // BƯỚC 2: XÁC THỰC MÃ OTP & THỰC HIỆN ĐẶT LẠI MẬT KHẨU
        if (vm.Step == 2)
        {
            var sessionOtp = HttpContext.Session.GetString("ForgotOtp");
            var sessionUserId = HttpContext.Session.GetString("ForgotUserId");

            if (string.IsNullOrEmpty(sessionOtp) || string.IsNullOrEmpty(sessionUserId))
            {
                ModelState.AddModelError(string.Empty, "Phiên xác thực đã hết hạn. Vui lòng gửi lại yêu cầu mã OTP mới.");
                vm.Step = 1;
                return View(vm);
            }

            if (string.IsNullOrWhiteSpace(vm.OtpCode) || vm.OtpCode.Trim() != sessionOtp)
            {
                ModelState.AddModelError(nameof(vm.OtpCode), "Mã xác thực OTP không chính xác. Vui lòng kiểm tra lại tin nhắn.");
                vm.Step = 2;
                return View(vm);
            }

            if (string.IsNullOrEmpty(vm.NewPassword) || vm.NewPassword.Length < 6)
            {
                ModelState.AddModelError(nameof(vm.NewPassword), "Mật khẩu mới phải từ 6 ký tự trở lên.");
                vm.Step = 2;
                return View(vm);
            }

            if (vm.NewPassword != vm.ConfirmNewPassword)
            {
                ModelState.AddModelError(nameof(vm.ConfirmNewPassword), "Xác nhận mật khẩu mới không trùng khớp.");
                vm.Step = 2;
                return View(vm);
            }

            var user = await _userManager.FindByIdAsync(sessionUserId);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy thông tin tài khoản người dùng.");
                vm.Step = 1;
                return View(vm);
            }

            // Đặt lại mật khẩu an toàn thông qua Identity Token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, vm.NewPassword);

            if (result.Succeeded)
            {
                // Xóa session OTP
                HttpContext.Session.Remove("ForgotOtp");
                HttpContext.Session.Remove("ForgotUserId");
                HttpContext.Session.Remove("ForgotUserPhone");

                vm.Step = 3; // Bước 3: Đổi mật khẩu thành công!
                return View(vm);
            }

            foreach (var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }
            vm.Step = 2;
            return View(vm);
        }

        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/AccessDenied
    [HttpGet]
    public IActionResult AccessDenied() => View();

    // =========================================================================
    // TIỆN ÍCH ĐIỀU HƯỚNG
    // =========================================================================

    private async Task<IActionResult> RedirectUserAfterAuth(AppUser user, string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        // Nếu là Quản lý (Admin) -> Vào trang Tổng quan Dashboard OMS
        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return RedirectToAction("Index", "Home", new { area = "Admin" });
        }

        // Nếu là Nhân viên xử lý đơn (Staff) -> Vào trực tiếp Quản lý Đơn hàng (/Admin/Orders)
        if (await _userManager.IsInRoleAsync(user, "Staff"))
        {
            return RedirectToAction("Index", "Orders", new { area = "Admin" });
        }

        // Nếu là Khách hàng -> Về trang chủ mua sắm
        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }
}
