
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Tenancy;

namespace SmartCount.Infrastructure.Persistence.Configurations.Tenancy;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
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

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_tenants");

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

        // BaseEntity
        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .HasColumnName("row_version")
            .IsRowVersion();

        // AuditableEntity
        builder.Property(x => x.CreatedById)
            .HasColumnName("created_by_id");

        builder.Property(x => x.CreatedOn)
            .HasColumnName("created_on")
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(x => x.UpdatedById)
            .HasColumnName("updated_by_id");

        builder.Property(x => x.UpdatedOn)
            .HasColumnName("updated_on")
            .HasColumnType("datetime2");

        builder.Property(x => x.DeletedById)
            .HasColumnName("deleted_by_id");

        builder.Property(x => x.DeletedOn)
            .HasColumnName("deleted_on")
            .HasColumnType("datetime2");

        // Unique Indexes
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("UQ_tenants_code");

        builder.HasIndex(x => x.Domain)
            .IsUnique()
            .HasDatabaseName("UQ_tenants_domain");
    }
}
