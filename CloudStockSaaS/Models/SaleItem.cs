using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CloudStockSaaS.Models;

public class SaleItem
{
    public int SaleItemId { get; set; }

    public int SaleId { get; set; }

    // نحتفظ به أيضًا للعزل والتحقق السريع
    public int TenantId { get; set; }

    public int ProductId { get; set; }

    [Range(0.01, 999999999, ErrorMessage = "الكمية يجب أن تكون أكبر من صفر")]
    [Display(Name = "الكمية")]
    public decimal Quantity { get; set; }

    [Range(0, 999999999, ErrorMessage = "السعر غير صحيح")]
    [Display(Name = "سعر الوحدة")]
    public decimal UnitPrice { get; set; }

    // قيمة السطر وتحسب تلقائيًا ولا تخزن من المستخدم
    [NotMapped]
    [Display(Name = "الإجمالي")]
    public decimal LineTotal => Quantity * UnitPrice;

    // العلاقات
    public Sale? Sale { get; set; }
    public Product? Product { get; set; }
    public Tenant? Tenant { get; set; }
}
