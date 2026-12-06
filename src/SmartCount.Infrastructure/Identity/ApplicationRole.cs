using Microsoft.AspNetCore.Identity;

namespace SmartCount.Infrastructure.Identity;

public class ApplicationRole : IdentityRole<int>
{
    public int? TenantId { get; set; }

    public bool IsSystem { get; set; }

    public bool IsActive { get; set; }

}