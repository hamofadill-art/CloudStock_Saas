using System.ComponentModel.DataAnnotations;

namespace CloudStockSaaS.Models;

public class Sale
{
    public int SaleId { get; set; }

    // مهم جدًا لعزل مبيعات كل مؤسسة
    public int TenantId { get; set; }

    [Required(ErrorMessage = "رقم الفاتورة مطلوب")]
    [StringLength(50)]
    [Display(Name = "رقم الفاتورة")]
    public string InvoiceNumber { get; set; } = "";

    // يمكن أن تكون الفاتورة بدون عميل
    public int? CustomerId { get; set; }

    [Range(0, 999999999, ErrorMessage = "قيمة الفاتورة غير صحيحة")]
    [Display(Name = "الإجمالي")]
    public decimal TotalAmount { get; set; }

    // المستخدم الذي أنشأ الفاتورة
    public int CreatedByUserId { get; set; }

    [Display(Name = "تاريخ الفاتورة")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // العلاقات
    public Tenant? Tenant { get; set; }
    public Customer? Customer { get; set; }
    public AppUser? CreatedByUser { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
