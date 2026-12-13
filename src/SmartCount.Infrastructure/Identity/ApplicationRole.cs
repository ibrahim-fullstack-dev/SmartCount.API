using Microsoft.AspNetCore.Identity;

namespace SmartCount.Infrastructure.Identity;

public class ApplicationRole : IdentityRole<int>
{
    public int? TenantId { get; set; }

    public string? Description { get; set; }

    public bool IsSystem { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

}