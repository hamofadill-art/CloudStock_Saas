using CloudStockSaaS.Data;
using CloudStockSaaS.Models;
using CloudStockSaaS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace CloudStockSaaS.Controllers;

[Authorize(Roles = "TenantAdmin,Cashier")]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ITenantContext _tenant;

    public ProductsController(ApplicationDbContext db, ITenantContext tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    // 1. عرض المنتجات
    public async Task<IActionResult> Index()
    {
        if (_tenant.TenantId == null) return Forbid();
        var data = await _db.Products
            .Where(x => x.TenantId == _tenant.TenantId && !x.IsDeleted)
            .OrderByDescending(x => x.ProductId).ToListAsync();
        return View(data);
    }

    // 2. إضافة منتج (GET)
    [Authorize(Roles = "TenantAdmin")]
    public IActionResult Create() => View();

    // 3. إضافة منتج (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "TenantAdmin")]
    public async Task<IActionResult> Create(Product model, IFormFile? imageFile)
    {
        if (!string.IsNullOrWhiteSpace(model.SKU))
        {
            var exists = await _db.Products.AnyAsync(x =>
                x.TenantId == _tenant.TenantId && x.SKU == model.SKU && !x.IsDeleted);
            if (exists)
            {
                ModelState.AddModelError("SKU", "رمز المنتج مستخدم أصلاً، غيّره لرمز جديد");
                return View(model);
            }
        }

        if (!ModelState.IsValid) return View(model);
        model.TenantId = _tenant.TenantId!.Value;

        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            model.ImageUrl = "/images/products/" + fileName;
        }

        _db.Products.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // 4. تعديل منتج (GET)
    [Authorize(Roles = "TenantAdmin")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Products.FirstOrDefaultAsync(x =>
            x.ProductId == id && x.TenantId == _tenant.TenantId && !x.IsDeleted);
        return item == null ? NotFound() : View(item);
    }

    // 5. تعديل منتج (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "TenantAdmin")]
    public async Task<IActionResult> Edit(int id, Product model, IFormFile? imageFile)
    {
        var item = await _db.Products.FirstOrDefaultAsync(x =>
            x.ProductId == id && x.TenantId == _tenant.TenantId && !x.IsDeleted);
        if (item == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(model.SKU))
        {
            var exists = await _db.Products.AnyAsync(x =>
                x.TenantId == _tenant.TenantId && x.SKU == model.SKU && x.ProductId != id && !x.IsDeleted);
            if (exists)
            {
                ModelState.AddModelError("SKU", "رمز المنتج مستخدم أصلاً، غيّره لرمز جديد");
                return View(model);
            }
        }

        if (!ModelState.IsValid) return View(model);
        item.ProductName = model.ProductName;
        item.SKU = model.SKU;
        item.Quantity = model.Quantity;
        item.SalePrice = model.SalePrice;

        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            item.ImageUrl = "/images/products/" + fileName;
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // 6. حذف منتج - عرض صفحة التأكيد (GET)
    [HttpGet]
    [Authorize(Roles = "TenantAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Products.FirstOrDefaultAsync(x =>
            x.ProductId == id && x.TenantId == _tenant.TenantId && !x.IsDeleted);
        if (item == null) return NotFound();
        return View(item);
    }

    // 7. حذف منتج - تنفيذ الحذف (POST)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "TenantAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int ProductId) // يجب أن يكون ProductId ليتوافق مع الـ Form
    {
        var item = await _db.Products.FirstOrDefaultAsync(x =>
            x.ProductId == ProductId && x.TenantId == _tenant.TenantId && !x.IsDeleted);
        if (item == null) return NotFound();

        // التحقق: هل تم بيع هذا المنتج في أي فاتورة؟
        bool isSold = await _db.SaleItems.AnyAsync(s => s.ProductId == ProductId);
        if (isSold)
        {
            TempData["ErrorMessage"] = "لا يمكن حذف هذا المنتج لوجود فواتير مبيعات مرتبطة به. يمكنك تعديله بدلاً من ذلك.";
            return RedirectToAction(nameof(Index));
        }

        item.IsDeleted = true;
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "تم حذف المنتج بنجاح.";
        return RedirectToAction(nameof(Index));
    }

    // 8. دالة الشراء السريع
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Buy(int productId)
    {
        if (_tenant.TenantId == null) return Forbid();

        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.TenantId == _tenant.TenantId && !p.IsDeleted);

        if (product == null || product.Quantity <= 0)
        {
            TempData["ErrorMessage"] = "عذراً، هذا المنتج غير متوفر في المخزون.";
            return RedirectToAction(nameof(Index));
        }

        string invoiceNumber = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        decimal totalAmount = product.SalePrice;

        var sale = new Sale
        {
            TenantId = _tenant.TenantId!.Value,
            InvoiceNumber = invoiceNumber,
            CustomerId = null,
            TotalAmount = totalAmount,
            CreatedByUserId = _tenant.UserId!.Value,
            CreatedAt = DateTime.UtcNow
        };
        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();

        var saleItem = new SaleItem
        {
            SaleId = sale.SaleId,
            TenantId = _tenant.TenantId!.Value,
            ProductId = product.ProductId,
            Quantity = 1,
            UnitPrice = product.SalePrice
        };
        _db.SaleItems.Add(saleItem);

        product.Quantity -= 1;

        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"تم شراء {product.ProductName} بنجاح!";
        return RedirectToAction("Details", "Sales", new { id = sale.SaleId });
    }
}