using Microsoft.AspNetCore.Identity;

namespace SmartCount.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<int>
{
    public int? TenantId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsSystem { get; set; } = false;
    public bool IsDeleted { get; set; } = false;

}