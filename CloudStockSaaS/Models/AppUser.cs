namespace CloudStockSaaS.Models;

public class AppUser
{
    public int UserId { get; set; }
    public int? TenantId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Cashier";

    // دي خليتها string? عشان المستخدمين القدام ما يضربو
    public string? Phone { get; set; }
    public string? Address { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(18,2)")]
    public decimal Salary { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool CanManageProducts { get; set; } = false;
    public bool CanViewReports { get; set; } = false;
    public bool CanManageCustomers { get; set; } = true;

    public Tenant? Tenant { get; set; }
}