using System.ComponentModel.DataAnnotations;

namespace CloudStockSaaS.Models;

public class Product
{
    public int ProductId { get; set; }
    public int TenantId { get; set; }
    [Required, StringLength(150)] public string ProductName { get; set; } = "";
    [StringLength(80)] public string? SKU { get; set; }
    [Range(0, 999999999)] public decimal Quantity { get; set; }
    [Range(0, 999999999)] public decimal SalePrice { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ده السطر الوحيد الجديد - صورة المنتج
    // string? عشان المنتجات القدام ما عندها صورة ما تضرب
    public string? ImageUrl { get; set; }
}