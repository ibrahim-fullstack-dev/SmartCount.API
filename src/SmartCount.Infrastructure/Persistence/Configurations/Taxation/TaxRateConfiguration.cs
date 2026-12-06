
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Taxation;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Taxation;

public class TaxRateConfiguration : AuditableEntityConfiguration<TaxRate>
{
    public override void Configure(EntityTypeBuilder<TaxRate> builder)
    {
        base.Configure(builder);

        builder.ToTable("tax_rates", table =>
        {
            table.HasCheckConstraint(
                "CK_tax_rates_rate",
                "[rate] >= 0 AND [rate] <= 100");

            table.HasCheckConstraint(
                "CK_tax_rates_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");
        });

        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Rate)
            .HasColumnName("rate")
            .HasPrecision(7, 4)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_tax_rates_companies");

        // Indexes
        builder.HasIndex(x => x.CompanyId)
            .HasDatabaseName("IX_tax_rates_company_id");
    }
}
