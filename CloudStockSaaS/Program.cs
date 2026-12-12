using CloudStockSaaS.Data;
using CloudStockSaaS.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication("CloudStockCookie")
    .AddCookie("CloudStockCookie", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
    });
builder.Services.AddAuthorization();

var app = builder.Build();
// --- إضافة حساب مدير المنصة (Super Admin) تلقائياً ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!db.AppUsers.Any(u => u.Role == "PlatformAdmin"))
    {
        var superAdmin = new CloudStockSaaS.Models.AppUser
        {
            FullName = "مدير المنصة",
            Email = "super@cloudstock.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), // كلمة المرور
            Role = "PlatformAdmin",
            TenantId = null, // لا ينتمي لأي مؤسسة
            IsActive = true
        };
        db.AppUsers.Add(superAdmin);
        db.SaveChanges();
    }
}
// --------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DbSeeder.SeedAsync(db);
}

app.Run();
