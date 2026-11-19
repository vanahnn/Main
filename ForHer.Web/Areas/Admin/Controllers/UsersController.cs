using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Data;
using ForHer.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Areas.Admin.Controllers;

// Quản trị Người dùng & Phân quyền hệ thống
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;

    public UsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // GET: /Admin/Users
    public async Task<IActionResult> Index(string? q, string? role)
    {
        var usersQuery = _userManager.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            usersQuery = usersQuery.Where(u =>
                u.UserName!.Contains(term) ||
                (u.FullName != null && u.FullName.Contains(term)) ||
                (u.Email != null && u.Email.Contains(term)));
        }

        var users = await usersQuery.OrderByDescending(u => u.CreatedAt).ToListAsync();
        var list = new List<UserListItemVM>();

        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            var primaryRole = roles.FirstOrDefault() ?? "Staff";

            // Chuẩn hóa theo SRS QT6.1 & UC10: Quản lý chỉ quản lý tài khoản NỘI BỘ (Admin và Staff)
            // Tài khoản khách hàng thành viên (Customer) thuộc Storefront, lưu trong bảng Customers
            if (roles.Contains("Customer") && !roles.Contains("Admin") && !roles.Contains("Staff"))
                continue;

            if (!string.IsNullOrWhiteSpace(role) && !string.Equals(primaryRole, role, StringComparison.OrdinalIgnoreCase))
                continue;

            list.Add(new UserListItemVM
            {
                Id = u.Id,
                UserName = u.UserName ?? string.Empty,
                FullName = u.FullName,
                Email = u.Email,
                Role = primaryRole,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });
        }

        ViewBag.SearchTerm = q;
        ViewBag.RoleFilter = role;
        // Chỉ cho phép lọc theo 2 vai trò nội bộ: Staff và Admin
        ViewBag.AllRoles = new List<string> { "Staff", "Admin" };

        return View(list);
    }

    // GET: /Admin/Users/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = new List<string> { "Staff", "Admin" };
        return View(new CreateUserVM());
    }

    // POST: /Admin/Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserVM vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new List<string> { "Staff", "Admin" };
            return View(vm);
        }

        var existing = await _userManager.FindByNameAsync(vm.UserName);
        if (existing is not null)
        {
            ModelState.AddModelError("UserName", "Tên đăng nhập này đã được sử dụng.");
            ViewBag.Roles = new List<string> { "Staff", "Admin" };
            return View(vm);
        }

        var user = new AppUser
        {
            UserName = vm.UserName,
            FullName = vm.FullName,
            Email = vm.Email,
            EmailConfirmed = true,
            IsActive = vm.IsActive,
            CreatedAt = DateTime.Now
        };

        var result = await _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var err in result.Errors)
                ModelState.AddModelError(string.Empty, err.Description);

            ViewBag.Roles = new List<string> { "Staff", "Admin" };
            return View(vm);
        }

        // Chỉ cho phép gán vai trò nội bộ hợp lệ: Staff hoặc Admin
        var assignedRole = (vm.Role == "Admin") ? "Admin" : "Staff";
        if (await _roleManager.RoleExistsAsync(assignedRole))
        {
            await _userManager.AddToRoleAsync(user, assignedRole);
        }

        TempData["Success"] = $"Tạo tài khoản nhân sự {user.UserName} ({assignedRole}) thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Users/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["Error"] = "Không tìm thấy người dùng.";
            return RedirectToAction(nameof(Index));
        }

        var roles = await _userManager.GetRolesAsync(user);
        var vm = new EditUserVM
        {
            Id = user.Id,
            UserName = user.UserName ?? string.Empty,
            FullName = user.FullName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault(r => r == "Admin" || r == "Staff") ?? "Staff",
            IsActive = user.IsActive
        };

        ViewBag.Roles = new List<string> { "Staff", "Admin" };
        return View(vm);
    }

    // POST: /Admin/Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserVM vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new List<string> { "Staff", "Admin" };
            return View(vm);
        }

        var user = await _userManager.FindByIdAsync(vm.Id);
        if (user is null)
        {
            TempData["Error"] = "Không tìm thấy tài khoản.";
            return RedirectToAction(nameof(Index));
        }

        // Cập nhật thông tin cơ bản
        user.FullName = vm.FullName;
        user.Email = vm.Email;

        // Bảo vệ tài khoản 'admin' chính không thể bị khóa
        if (user.UserName?.ToLower() == "admin")
        {
            user.IsActive = true;
        }
        else
        {
            user.IsActive = vm.IsActive;
        }

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var err in updateResult.Errors)
                ModelState.AddModelError(string.Empty, err.Description);

            ViewBag.Roles = new List<string> { "Staff", "Admin" };
            return View(vm);
        }

        // Đổi mật khẩu nếu người dùng nhập mật khẩu mới
        if (!string.IsNullOrWhiteSpace(vm.NewPassword))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, vm.NewPassword);
            if (!resetResult.Succeeded)
            {
                foreach (var err in resetResult.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);

                ViewBag.Roles = new List<string> { "Staff", "Admin" };
                return View(vm);
            }
        }

        // Cập nhật vai trò nội bộ (Role): Staff hoặc Admin
        var assignedRole = (vm.Role == "Admin") ? "Admin" : "Staff";
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (await _roleManager.RoleExistsAsync(assignedRole))
        {
            await _userManager.AddToRoleAsync(user, assignedRole);
        }

        TempData["Success"] = $"Cập nhật tài khoản nhân sự {user.UserName} ({assignedRole}) thành công!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Users/ToggleStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["Error"] = "Không tìm thấy người dùng.";
            return RedirectToAction(nameof(Index));
        }

        // Ngăn khóa chính tài khoản admin
        if (string.Equals(user.UserName, "admin", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Không thể khóa tài khoản Quản trị viên tối cao (admin)!";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        TempData["Success"] = $"Đã {(user.IsActive ? "kích hoạt" : "khóa")} tài khoản {user.UserName}.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Users/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["Error"] = "Không tìm thấy người dùng.";
            return RedirectToAction(nameof(Index));
        }

        if (string.Equals(user.UserName, "admin", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Không thể xóa tài khoản Quản trị viên tối cao (admin)!";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            TempData["Success"] = $"Đã xóa tài khoản {user.UserName}.";
        }
        else
        {
            TempData["Error"] = "Có lỗi xảy ra khi xóa tài khoản.";
        }

        return RedirectToAction(nameof(Index));
    }
}
