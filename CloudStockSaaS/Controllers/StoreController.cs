using CloudStockSaaS.Data;
using CloudStockSaaS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Controllers;

public class StoreController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ITenantContext _tenant;

    public StoreController(ApplicationDbContext db, ITenantContext tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    // GET: /Store - عرض المتجر: صورة + اسم + سعر + زر شراء فقط
    public async Task<IActionResult> Index(string? search)
    {
        if (_tenant.TenantId == null) return Forbid();
        var products = _db.Products
            .Where(x => x.TenantId == _tenant.TenantId && !x.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            products = products.Where(p => p.ProductName.Contains(search));

        ViewBag.Search = search;
        return View(await products.OrderByDescending(x => x.ProductId).ToListAsync());
    }

    // GET: /Store/Buy/5 - صفحة تأكيد الشراء
    public async Task<IActionResult> Buy(int id)
    {
        if (_tenant.TenantId == null) return Forbid();
        var p = await _db.Products.FirstOrDefaultAsync(x => x.ProductId == id && x.TenantId == _tenant.TenantId && !x.IsDeleted);
        if (p == null) return NotFound();
        return View(p);
    }

    // POST: /Store/Buy - تنفيذ الشراء + خصم المخزون + عرض الفاتورة
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Buy(int id, int qty)
    {
        if (_tenant.TenantId == null) return Forbid();
        var p = await _db.Products.FirstOrDefaultAsync(x => x.ProductId == id && x.TenantId == _tenant.TenantId && !x.IsDeleted);
        if (p == null) return NotFound();
        if (qty <= 0) qty = 1;
        if (p.Quantity < qty)
        {
            TempData["Error"] = "الكمية المطلوبة أكبر من المتوفر";
            return View(p);
        }
        p.Quantity -= qty;
        await _db.SaveChangesAsync();

        ViewBag.Qty = qty;
        ViewBag.Total = p.SalePrice * qty;
        return View("Invoice", p);
    }
}