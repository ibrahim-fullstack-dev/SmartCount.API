
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Entities.Tenancy;
using SmartCount.Domain.Entities.System;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Organization;

public class CompanyConfiguration : AuditableEntityConfiguration<Company>
{
    public override void Configure(EntityTypeBuilder<Company> builder)
    {
        base.Configure(builder);

        builder.ToTable("companies", table =>
        {
            table.HasCheckConstraint(
                "CK_companies_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");
        });

        // Company Properties
        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(x => x.DefaultCurrencyId)
            .HasColumnName("default_currency_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasMaxLength(250);

        builder.Property(x => x.RegistrationNumber)
            .HasColumnName("registration_number")
            .HasMaxLength(36);

        builder.Property(x => x.TaxNumber)
            .HasColumnName("tax_number")
            .HasMaxLength(36);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Relationships
        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_companies_tenants");

        builder.HasOne<Currency>()
            .WithMany()
            .HasForeignKey(x => x.DefaultCurrencyId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_companies_currencies");

        // Indexes
        builder.HasIndex(x => x.TenantId)
            .HasDatabaseName("IX_companies_tenant_id");
    }
}
