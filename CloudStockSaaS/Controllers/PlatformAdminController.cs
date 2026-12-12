using CloudStockSaaS.Data;
using CloudStockSaaS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Controllers
{
    [Authorize(Roles = "PlatformAdmin")] // حماية: لا يدخلها إلا السوبر أدمن
    public class PlatformAdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PlatformAdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        // 1. عرض جميع المؤسسات
        public async Task<IActionResult> Index()
        {
            var tenants = await _db.Tenants.ToListAsync();
            return View(tenants);
        }

        // 2. إضافة مؤسسة جديدة (GET) - عرض الصفحة
        public IActionResult Create()
        {
            return View(new CreateTenantViewModel());
        }

        // 3. إضافة مؤسسة جديدة (POST) - حفظ البيانات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTenantViewModel model)
        {
            // التحقق من أن النطاق (Subdomain) غير مستخدم مسبقاً
            if (await _db.Tenants.AnyAsync(t => t.Subdomain == model.Subdomain))
            {
                ModelState.AddModelError("Subdomain", "هذا النطاق المختصر مستخدم بالفعل، جرب اسماً آخر.");
            }

            // التحقق من أن الإيميل غير مستخدم مسبقاً
            if (await _db.AppUsers.AnyAsync(u => u.Email == model.AdminEmail))
            {
                ModelState.AddModelError("AdminEmail", "هذا البريد الإلكتروني مسجل بالفعل.");
            }

            if (ModelState.IsValid)
            {
                // 1. إنشاء المؤسسة (Tenant)
                var newTenant = new Tenant
                {
                    OrganizationName = model.OrganizationName,
                    Subdomain = model.Subdomain,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _db.Tenants.Add(newTenant);
                await _db.SaveChangesAsync(); // نحفظ لنحصل على رقم الـ TenantId الجديد

                // 2. إنشاء حساب مدير المتجر (AppUser)
                var tenantAdmin = new AppUser
                {
                    TenantId = newTenant.TenantId, // ربط المدير بالمؤسسة التي أنشأناها للتو
                    FullName = model.AdminFullName,
                    Email = model.AdminEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.AdminPassword), // تشفير كلمة المرور
                    Role = "TenantAdmin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _db.AppUsers.Add(tenantAdmin);
                await _db.SaveChangesAsync(); // حفظ المستخدم في قاعدة البيانات

                return RedirectToAction(nameof(Index)); // العودة لصفحة الجدول
            }

            // إذا كان هناك خطأ في الإدخال، نعيد عرض الصفحة مع رسائل الخطأ
            return View(model);
        }

        // 4. إيقاف / تفعيل المؤسسة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var tenant = await _db.Tenants.FindAsync(id);
            if (tenant != null)
            {
                tenant.IsActive = !tenant.IsActive;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    
    // دالة عرض التقارير الشاملة لمؤسسة معينة
public async Task<IActionResult> Details(int id)
        {
            // 1. جلب بيانات المؤسسة
            var tenant = await _db.Tenants.FindAsync(id);
            if (tenant == null) return NotFound();

            ViewBag.TenantName = tenant.OrganizationName;
            ViewBag.Subdomain = tenant.Subdomain;
            ViewBag.IsActive = tenant.IsActive;

            // 2. إحصائيات المؤسسة (فلترة بـ TenantId)
            ViewBag.TotalProducts = await _db.Products.CountAsync(p => p.TenantId == id && !p.IsDeleted);
            ViewBag.TotalCustomers = await _db.Customers.CountAsync(c => c.TenantId == id);
            ViewBag.TotalSalesAmount = await _db.Sales.Where(s => s.TenantId == id).SumAsync(s => (decimal?)s.TotalAmount) ?? 0;

            // 3. جلب قائمة المستخدمين (المدراء والكاشير) التابعين لهذه المؤسسة
            ViewBag.Users = await _db.AppUsers.Where(u => u.TenantId == id).ToListAsync();

            // 4. جلب آخر 10 فواتير تمت في هذه المؤسسة
            var recentSales = await _db.Sales
                .Include(s => s.Customer)
                .Where(s => s.TenantId == id)
                .OrderByDescending(s => s.SaleId)
                .Take(10)
                .ToListAsync();

            return View(recentSales);
        }
    }
    }