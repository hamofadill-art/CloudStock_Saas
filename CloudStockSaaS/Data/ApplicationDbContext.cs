using CloudStockSaaS.Models;
using Microsoft.EntityFrameworkCore;

namespace CloudStockSaaS.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
       
        base.OnModelCreating(builder);
        builder.Entity<AppUser>().HasKey(x => x.UserId);

        // أنواع البيانات العشرية
        builder.Entity<Product>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 2);

        builder.Entity<Product>()
            .Property(x => x.SalePrice)
            .HasPrecision(18, 2);

        builder.Entity<Sale>()
            .Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        builder.Entity<SaleItem>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 2);

        builder.Entity<SaleItem>()
            .Property(x => x.UnitPrice)
            .HasPrecision(18, 2);

        // الفهارس الفريدة
        builder.Entity<AppUser>()
            .HasIndex(x => x.Email)
            .IsUnique();

        builder.Entity<Tenant>()
            .HasIndex(x => x.Subdomain)
            .IsUnique();

        builder.Entity<Product>()
            .HasIndex(x => new { x.TenantId, x.SKU })
            .IsUnique();

        builder.Entity<Sale>()
            .HasIndex(x => new { x.TenantId, x.InvoiceNumber })
            .IsUnique();

        // علاقة المستخدم بالمؤسسة
        builder.Entity<AppUser>()
            .HasOne(x => x.Tenant)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة المنتج بالمؤسسة
        builder.Entity<Product>()
            .HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة العميل بالمؤسسة
        builder.Entity<Customer>()
            .HasOne(x => x.Tenant)
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة الفاتورة بالمؤسسة
        builder.Entity<Sale>()
            .HasOne(x => x.Tenant)
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة تفاصيل الفاتورة بالفاتورة
        builder.Entity<SaleItem>()
            .HasOne(x => x.Sale)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        // علاقة تفاصيل الفاتورة بالمنتج
        builder.Entity<SaleItem>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة AuditLog بالمستخدم
        builder.Entity<AuditLog>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        // علاقة AuditLog بالمؤسسة
        builder.Entity<AuditLog>()
            .HasOne(x => x.Tenant)
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}