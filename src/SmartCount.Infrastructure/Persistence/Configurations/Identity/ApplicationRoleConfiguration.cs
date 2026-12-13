using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Tenancy;
using SmartCount.Infrastructure.Identity;

namespace SmartCount.Infrastructure.Persistence.Configurations.Identity;

public class ApplicationRoleConfiguration: IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Roles_DeletedMustBeInactive","[is_deleted] = 0 OR [is_active] = 0");
        });

        builder.Property(x => x.TenantId).HasColumnName("tenant_id");

        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);

        builder.Property(x => x.IsSystem).HasColumnName("is_system").HasDefaultValue(false).IsRequired();

        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();

        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();

        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);

        // Override Identity's default unique index.
        builder.HasIndex(x => x.NormalizedName).HasDatabaseName("RoleNameIndex").IsUnique(false).HasFilter(null);

        // Tenant Roles
        builder.HasIndex(x => new { x.TenantId, x.NormalizedName }).IsUnique().HasFilter("[tenant_id] IS NOT NULL AND [is_deleted] = 0");

        // Platform Roles
        builder.HasIndex(x => x.NormalizedName).IsUnique().HasFilter("[tenant_id] IS NULL AND [is_deleted] = 0");
    }
}