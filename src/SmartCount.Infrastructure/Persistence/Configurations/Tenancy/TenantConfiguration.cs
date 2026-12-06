
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Tenancy;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Tenancy;

public class TenantConfiguration : AuditableEntityConfiguration<Tenant>
{
    public override void Configure(EntityTypeBuilder<Tenant> builder)
    {
        base.Configure(builder);

        builder.ToTable("tenants", table =>
        {
            table.HasCheckConstraint(
                "CK_tenants_code",
                "LEN(LTRIM(RTRIM([code]))) > 0");

            table.HasCheckConstraint(
                "CK_tenants_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");

            table.HasCheckConstraint(
                "CK_tenants_domain",
                "LEN(LTRIM(RTRIM([domain]))) > 0");

            table.HasCheckConstraint(
                "CK_tenants_suspension",
                "[is_suspended] = 0 OR [is_active] = 1");
        });

        // Properties
        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Domain)
            .HasColumnName("domain")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.IsSuspended)
            .HasColumnName("is_suspended")
            .HasDefaultValue(false)
            .IsRequired();

        // Unique Indexes
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("UQ_tenants_code");

        builder.HasIndex(x => x.Domain)
            .IsUnique()
            .HasDatabaseName("UQ_tenants_domain");
    }
}
