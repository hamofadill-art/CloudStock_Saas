using System.Security.Claims;

namespace CloudStockSaaS.Services;

public class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _accessor;
    public TenantContext(IHttpContextAccessor accessor) => _accessor = accessor;
    private ClaimsPrincipal? User => _accessor.HttpContext?.User;
    public int? TenantId => int.TryParse(User?.FindFirst("TenantId")?.Value, out var id) ? id : null;
    public int? UserId => int.TryParse(User?.FindFirst("UserId")?.Value, out var id) ? id : null;
    public string? Role => User?.FindFirst(ClaimTypes.Role)?.Value;
    public bool IsPlatformAdmin => Role == "PlatformAdmin";
}
