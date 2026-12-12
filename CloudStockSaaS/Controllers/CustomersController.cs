using CloudStockSaaS.Data;
using CloudStockSaaS.Models;
using CloudStockSaaS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Controllers
{
    [Authorize(Roles = "TenantAdmin, Cashier")] // مدير المتجر أو الكاشير
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ITenantContext _tenant;

        public CustomersController(ApplicationDbContext db, ITenantContext tenant)
        {
            _db = db;
            _tenant = tenant;
        }

        // 1. عرض قائمة العملاء
        public async Task<IActionResult> Index()
        {
            if (_tenant.TenantId == null) return Forbid();

            var customers = await _db.Customers
                .Where(c => c.TenantId == _tenant.TenantId)
                .OrderByDescending(c => c.CustomerId)
                .ToListAsync();

            return View(customers);
        }

        // 2. إضافة عميل جديد (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 3. إضافة عميل جديد (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer model)
        {
            if (ModelState.IsValid)
            {
                // ربط العميل بالمؤسسة الحالية
                model.TenantId = _tenant.TenantId!.Value;
                model.CreatedAt = DateTime.UtcNow;

                _db.Customers.Add(model);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // 4. تعديل عميل (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id && c.TenantId == _tenant.TenantId);

            if (customer == null) return NotFound();
            return View(customer);
        }

        // 5. تعديل عميل (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer model)
        {
            var customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id && c.TenantId == _tenant.TenantId);

            if (customer == null) return NotFound();

            if (ModelState.IsValid)
            {
                customer.FullName = model.FullName;
                customer.Phone = model.Phone;

                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // 6. حذف عميل (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id && c.TenantId == _tenant.TenantId);

            if (customer == null) return NotFound();

            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}