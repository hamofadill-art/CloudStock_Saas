using CloudStockSaaS.Data;
using CloudStockSaaS.Models;
using CloudStockSaaS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Controllers;

[Authorize(Roles = "TenantAdmin")]
public class UsersController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ITenantContext _tenant;
    public UsersController(ApplicationDbContext db, ITenantContext tenant) { _db = db; _tenant = tenant; }

    public async Task<IActionResult> Index()
    {
        var users = await _db.AppUsers.Where(u => u.TenantId == _tenant.TenantId).ToListAsync();
        return View(users);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppUser model)
    {
        model.TenantId = _tenant.TenantId;
        model.Role = "Cashier";
        model.PasswordHash = model.PasswordHash; // هنا ح تشفرها بعدين
        _db.AppUsers.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var u = await _db.AppUsers.FirstOrDefaultAsync(x => x.UserId == id && x.TenantId == _tenant.TenantId);
        return u == null ? NotFound() : View(u);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AppUser model)
    {
        var u = await _db.AppUsers.FirstOrDefaultAsync(x => x.UserId == id && x.TenantId == _tenant.TenantId);
        if (u == null) return NotFound();
        u.FullName = model.FullName;
        u.Phone = model.Phone;
        u.Address = model.Address;
        u.Salary = model.Salary; // تعديل الراتب
        u.CanManageProducts = model.CanManageProducts; // صلاحية المنتجات
        u.CanViewReports = model.CanViewReports; // صلاحية التقارير
        u.CanManageCustomers = model.CanManageCustomers;
        u.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var u = await _db.AppUsers.FirstOrDefaultAsync(x => x.UserId == id && x.TenantId == _tenant.TenantId);
        if (u != null) { _db.AppUsers.Remove(u); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}