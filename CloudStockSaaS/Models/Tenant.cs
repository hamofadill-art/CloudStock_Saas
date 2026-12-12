using System.ComponentModel.DataAnnotations;

namespace CloudStockSaaS.Models;

public class Tenant
{

    public int TenantId { get; set; }
    [Required, StringLength(150)] public string OrganizationName { get; set; } = "";
    [Required, StringLength(80)] public string Subdomain { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
}
