using System.ComponentModel.DataAnnotations;

namespace CloudStockSaaS.Models;

public class AuditLog
{
    public long AuditLogId { get; set; }

    // قد يكون Null لعمليات PlatformAdmin العامة
    public int? TenantId { get; set; }

    public int? UserId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "العملية")]
    public string ActionName { get; set; } = "";

    [StringLength(100)]
    [Display(Name = "اسم الكيان")]
    public string? EntityName { get; set; }

    public int? EntityId { get; set; }

    [StringLength(500)]
    [Display(Name = "التفاصيل")]
    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // العلاقات الاختيارية
    public Tenant? Tenant { get; set; }
    public AppUser? User { get; set; }
}

