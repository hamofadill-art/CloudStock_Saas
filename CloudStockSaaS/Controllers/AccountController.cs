using System.Security.Claims;
using CloudStockSaaS.Data;
using CloudStockSaaS.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            // 1. البحث عن المستخدم بالإيميل فقط
            var user = await _db.AppUsers.FirstOrDefaultAsync(x => x.Email == model.Email);

            // 2. إذا لم يوجد الإيميل
            if (user == null)
            {
                ModelState.AddModelError("", "البريد الإلكتروني غير مسجل في النظام.");
                return View(model);
            }

            // 3. التحقق من كلمة المرور (مع حماية من الانهيار إذا كان الهاش تالفاً)
            bool isPasswordValid = false;
            try
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);
            }
            catch
            {
                isPasswordValid = false; // إذا حدث خطأ في قراءة الهاش، اعتبره خطأ
            }

            if (!isPasswordValid)
            {
                ModelState.AddModelError("", "كلمة المرور غير صحيحة.");
                return View(model);
            }

            // 4. التحقق من حالة الحساب (نشط أم معطل)
            if (!user.IsActive)
            {
                ModelState.AddModelError("", "هذا الحساب معطل حالياً، يرجى مراجعة إدارة المنصة.");
                return View(model);
            }

            // 5. إنشاء الجلسة (Claims) وتسجيل الدخول
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new("UserId", user.UserId.ToString()),
                new("TenantId", user.TenantId?.ToString() ?? ""), // قد يكون فارغاً للسوبر أدمن
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, "CloudStockCookie");
            await HttpContext.SignInAsync("CloudStockCookie", new ClaimsPrincipal(identity));

            // 6. التوجيه الذكي بناءً على نوع المستخدم
            if (user.Role == "PlatformAdmin")
            {
                return RedirectToAction("Index", "PlatformAdmin");
            }
            else
            {
                return RedirectToAction("Index", "Dashboard");
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CloudStockCookie");
            return RedirectToAction(nameof(Login));
        }

        public IActionResult Denied() => View();
    
    // 1. عرض صفحة إنشاء الحساب (GET)
[HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // 2. معالجة إنشاء الحساب (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // التحقق من أن النطاق المختصر غير مستخدم
            if (await _db.Tenants.AnyAsync(t => t.Subdomain == model.Subdomain))
            {
                ModelState.AddModelError("Subdomain", "هذا النطاق مستخدم بالفعل، يرجى اختيار اسم آخر.");
            }

            // التحقق من أن الإيميل غير مسجل مسبقاً
            if (await _db.AppUsers.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "هذا البريد الإلكتروني مسجل بالفعل.");
            }

            if (ModelState.IsValid)
            {
                // أ. إنشاء المؤسسة (Tenant)
                var newTenant = new Tenant
                {
                    OrganizationName = model.OrganizationName,
                    Subdomain = model.Subdomain,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _db.Tenants.Add(newTenant);
                await _db.SaveChangesAsync(); // نحفظ لنحصل على الـ TenantId

                // ب. إنشاء مدير المتجر (TenantAdmin)
                var newUser = new AppUser
                {
                    TenantId = newTenant.TenantId, // ربط المدير بالمتجر الجديد
                    FullName = model.FullName,
                    Email = model.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password), // تشفير الباسورد
                    Role = "TenantAdmin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _db.AppUsers.Add(newUser);
                await _db.SaveChangesAsync();

                // ج. تسجيل الدخول تلقائياً بعد إنشاء الحساب
                var claims = new List<System.Security.Claims.Claim>
        {
            new(System.Security.Claims.ClaimTypes.Name, newUser.FullName),
            new(System.Security.Claims.ClaimTypes.Email, newUser.Email),
            new("UserId", newUser.UserId.ToString()),
            new("TenantId", newUser.TenantId.ToString()),
            new(System.Security.Claims.ClaimTypes.Role, newUser.Role)
        };
                var identity = new System.Security.Claims.ClaimsIdentity(claims, "CloudStockCookie");
                await HttpContext.SignInAsync("CloudStockCookie", new System.Security.Claims.ClaimsPrincipal(identity));

                // التوجيه للوحة تحكم المتجر
                return RedirectToAction("Index", "Dashboard");
            }

            return View(model);
        }
    }
    }