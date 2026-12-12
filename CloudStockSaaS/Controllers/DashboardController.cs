using CloudStockSaaS.Data;
using CloudStockSaaS.Services; // لاستخدام ITenantContext
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ITenantContext _tenant;

        public DashboardController(ApplicationDbContext db, ITenantContext tenant)
        {
            _db = db;
            _tenant = tenant;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("PlatformAdmin"))
            {
                return RedirectToAction("Index", "PlatformAdmin");
            }

            // التحقق من وجود TenantId
            if (_tenant.TenantId == null) return Forbid();

            // 1. حساب إجمالي المنتجات لهذا المتجر فقط
            ViewBag.TotalProducts = await _db.Products
                .Where(p => p.TenantId == _tenant.TenantId && !p.IsDeleted)
                .CountAsync();

            // 2. حساب إجمالي العملاء لهذا المتجر فقط
            ViewBag.TotalCustomers = await _db.Customers
                .Where(c => c.TenantId == _tenant.TenantId)
                .CountAsync();

            // 3. حساب إجمالي المبيعات لهذا المتجر فقط
            // (بافتراض أنك قمت بإنشاء جدول Sales كما في الدليل)
            ViewBag.TotalSales = await _db.Sales
                .Where(s => s.TenantId == _tenant.TenantId)
                .SumAsync(s => (decimal?)s.TotalAmount) ?? 0;

            return View();
        }
    }
}