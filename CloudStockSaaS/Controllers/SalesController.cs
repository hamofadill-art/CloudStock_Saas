using CloudStockSaaS.Data;
using CloudStockSaaS.Models;
using CloudStockSaaS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Controllers
{
    [Authorize(Roles = "TenantAdmin, Cashier")]
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ITenantContext _tenant;

        public SalesController(ApplicationDbContext db, ITenantContext tenant)
        {
            _db = db;
            _tenant = tenant;
        }

        // 1. عرض قائمة الفواتير
        public async Task<IActionResult> Index()
        {
            if (_tenant.TenantId == null) return Forbid();

            var sales = await _db.Sales
                .Where(s => s.TenantId == _tenant.TenantId)
                .OrderByDescending(s => s.SaleId)
                .ToListAsync();

            return View(sales);
        }

        // 2. شاشة إنشاء فاتورة جديدة (GET)
        public async Task<IActionResult> Create()
        {
            // جلب المنتجات المتوفرة فقط (الكمية أكبر من صفر) لهذا المتجر
            ViewBag.Products = new SelectList(await _db.Products
                .Where(p => p.TenantId == _tenant.TenantId && !p.IsDeleted && p.Quantity > 0)
                .ToListAsync(), "ProductId", "ProductName");

            // جلب العملاء (اختياري)
            ViewBag.Customers = new SelectList(await _db.Customers
                .Where(c => c.TenantId == _tenant.TenantId)
                .ToListAsync(), "CustomerId", "FullName");

            return View();
        }

        // 3. معالجة حفظ الفاتورة (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productId, int quantity, int? customerId)
        {
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.ProductId == productId && p.TenantId == _tenant.TenantId);

            if (product == null || product.Quantity < quantity || quantity <= 0)
            {
                ModelState.AddModelError("", "المنتج غير متوفر أو الكمية المطلوبة أكبر من المخزون.");
                return await ReloadViewDataAndReturnView();
            }

            // 1. إنشاء رقم فاتورة فريد
            string invoiceNumber = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");

            // 2. حساب الإجمالي
            decimal totalAmount = product.SalePrice * quantity;

            // 3. إنشاء الفاتورة (Sales)
            var sale = new Sale
            {
                TenantId = _tenant.TenantId!.Value,
                InvoiceNumber = invoiceNumber,
                CustomerId = customerId,
                TotalAmount = totalAmount,
                CreatedByUserId = _tenant.UserId!.Value,
                CreatedAt = DateTime.UtcNow
            };
            _db.Sales.Add(sale);
            await _db.SaveChangesAsync(); // نحفظ لنحصل على رقم الفاتورة SaleId

            // 4. إضافة تفاصيل الفاتورة (SaleItems)
            var saleItem = new SaleItem
            {
                SaleId = sale.SaleId,
                TenantId = _tenant.TenantId!.Value,
                ProductId = product.ProductId,
                Quantity = quantity,
                UnitPrice = product.SalePrice
            };
            _db.SaleItems.Add(saleItem);

            // 5. خصم الكمية من المخزون
            product.Quantity -= quantity;

            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "تم إنشاء الفاتورة بنجاح!";
            return RedirectToAction(nameof(Index));
        }

        // دالة مساعدة لإعادة تحميل القوائم في حال وجود خطأ
        private async Task<IActionResult> ReloadViewDataAndReturnView()
        {
            ViewBag.Products = new SelectList(await _db.Products
                .Where(p => p.TenantId == _tenant.TenantId && !p.IsDeleted && p.Quantity > 0)
                .ToListAsync(), "ProductId", "ProductName");

            ViewBag.Customers = new SelectList(await _db.Customers
                .Where(c => c.TenantId == _tenant.TenantId)
                .ToListAsync(), "CustomerId", "FullName");

            return View();
        }
    
    // دالة عرض وطباعة الفاتورة
public async Task<IActionResult> Details(int id)
        {
            if (_tenant.TenantId == null) return Forbid();

            // جلب الفاتورة
            var sale = await _db.Sales
                .Include(s => s.Customer) // جلب بيانات العميل
                .FirstOrDefaultAsync(s => s.SaleId == id && s.TenantId == _tenant.TenantId);

            if (sale == null) return NotFound();

            // جلب تفاصيل الفاتورة (المنتجات)
            var saleItems = await _db.SaleItems
                .Include(si => si.Product) // جلب اسم المنتج
                .Where(si => si.SaleId == id && si.TenantId == _tenant.TenantId)
                .ToListAsync();

            // جلب اسم المؤسسة
            var tenantInfo = await _db.Tenants.FindAsync(_tenant.TenantId);
            ViewBag.TenantName = tenantInfo?.OrganizationName ?? "اسم المؤسسة";

            ViewBag.SaleItems = saleItems;

            return View(sale);
        }

    }
}