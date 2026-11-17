using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Data;
using ForHer.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Areas.Admin.Controllers;

// Quản trị Chính sách cửa hàng (Đổi trả, Vận chuyển, Bảo mật, Hướng dẫn chọn size)
[Area("Admin")]
[Authorize(Roles = "Admin,Staff")]
public class PoliciesController : Controller
{
    private readonly ApplicationDbContext _db;

    public PoliciesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Admin/Policies
    public async Task<IActionResult> Index()
    {
        var policies = await _db.Policies
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync();
        return View(policies);
    }

    // GET: /Admin/Policies/Create
    public IActionResult Create()
    {
        return View(new PolicyFormVM());
    }

    // POST: /Admin/Policies/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PolicyFormVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var existingSlug = await _db.Policies.AnyAsync(p => p.Slug == vm.Slug);
        if (existingSlug)
        {
            ModelState.AddModelError("Slug", "Đường dẫn thân thiện (Slug) này đã tồn tại.");
            return View(vm);
        }

        var policy = new Policy
        {
            Title = vm.Title,
            Slug = vm.Slug,
            PolicyType = vm.PolicyType,
            Content = vm.Content,
            DisplayOrder = vm.DisplayOrder,
            IsActive = vm.IsActive,
            CreatedAt = DateTime.Now
        };

        _db.Policies.Add(policy);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã tạo chính sách '{policy.Title}' thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Policies/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var policy = await _db.Policies.FindAsync(id);
        if (policy is null)
        {
            TempData["Error"] = "Không tìm thấy chính sách.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new PolicyFormVM
        {
            Id = policy.Id,
            Title = policy.Title,
            Slug = policy.Slug,
            PolicyType = policy.PolicyType,
            Content = policy.Content,
            DisplayOrder = policy.DisplayOrder,
            IsActive = policy.IsActive
        };

        return View(vm);
    }

    // POST: /Admin/Policies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PolicyFormVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var policy = await _db.Policies.FindAsync(vm.Id);
        if (policy is null)
        {
            TempData["Error"] = "Không tìm thấy chính sách.";
            return RedirectToAction(nameof(Index));
        }

        var existingSlug = await _db.Policies.AnyAsync(p => p.Slug == vm.Slug && p.Id != vm.Id);
        if (existingSlug)
        {
            ModelState.AddModelError("Slug", "Đường dẫn thân thiện (Slug) này đã được dùng cho chính sách khác.");
            return View(vm);
        }

        policy.Title = vm.Title;
        policy.Slug = vm.Slug;
        policy.PolicyType = vm.PolicyType;
        policy.Content = vm.Content;
        policy.DisplayOrder = vm.DisplayOrder;
        policy.IsActive = vm.IsActive;

        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã cập nhật chính sách '{policy.Title}'!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Policies/ToggleActive/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var policy = await _db.Policies.FindAsync(id);
        if (policy is null)
        {
            TempData["Error"] = "Không tìm thấy chính sách.";
            return RedirectToAction(nameof(Index));
        }

        policy.IsActive = !policy.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã {(policy.IsActive ? "kích hoạt" : "ẩn")} chính sách '{policy.Title}'.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Policies/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var policy = await _db.Policies.FindAsync(id);
        if (policy is null)
        {
            TempData["Error"] = "Không tìm thấy chính sách.";
            return RedirectToAction(nameof(Index));
        }

        _db.Policies.Remove(policy);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã xóa chính sách '{policy.Title}'.";
        return RedirectToAction(nameof(Index));
    }
}
