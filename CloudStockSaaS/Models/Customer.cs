using System.ComponentModel.DataAnnotations;

namespace CloudStockSaaS.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public int TenantId { get; set; }

    [Required(ErrorMessage = "اكتب اسم العميل")]
    public string FullName { get; set; } = "";

    // ده هو حقل رقم العميل - مهم جداً
    // ما بيقبل حروف نهائياً، أرقام بس
    [Required(ErrorMessage = "اكتب رقم العميل")]
    [RegularExpression("^[0-9]+$", ErrorMessage = "رقم العميل لازم يكون أرقام فقط، ما بيقبل اسم أو حروف")]
    [StringLength(15, MinimumLength = 9, ErrorMessage = "رقم العميل لازم يكون بين 9 و 15 رقم")]
    public string? Phone { get; set; }

    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Tenant? Tenant { get; set; }
}