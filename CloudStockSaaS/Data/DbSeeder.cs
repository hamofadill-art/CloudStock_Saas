using CloudStockSaaS.Models;
using Microsoft.EntityFrameworkCore;
namespace CloudStockSaaS.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.AppUsers.AnyAsync()) return;
        var a = await db.Tenants.FirstAsync(x => x.Subdomain == "atbara");
        var g = await db.Tenants.FirstAsync(x => x.Subdomain == "gedaref");
        db.AppUsers.AddRange(
            new AppUser { TenantId = a.TenantId, FullName = "مدير عطبرة", Email = "admin.atbara@example.com", Role = "TenantAdmin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Atbara@123") },
            new AppUser { TenantId = g.TenantId, FullName = "مدير القضارف", Email = "admin.gedaref@example.com", Role = "TenantAdmin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Gedaref@123") },
            new AppUser { TenantId = a.TenantId, FullName = "كاشير عطبرة", Email = "cashier.atbara@example.com", Role = "Cashier", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Cashier@123") }
        );
        await db.SaveChangesAsync();
    }
}
