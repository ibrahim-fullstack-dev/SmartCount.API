
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class CostCenterConfiguration : AuditableEntityConfiguration<CostCenter>
{
    public override void Configure(EntityTypeBuilder<CostCenter> builder)
    {
        base.Configure(builder);

        builder.ToTable("cost_centers", table =>
        {
            table.HasCheckConstraint(
                "CK_cost_centers_code",
                "LEN(TRIM([code])) > 0 " +
                "AND [code] = UPPER([code]) " +
                "AND [code] NOT LIKE '%[^A-Z0-9_]%'");

            table.HasCheckConstraint(
                "CK_cost_centers_name",
                "LEN(TRIM([name])) > 0");
        });

        
        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(9)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();


        // Relationship
        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique Index
        builder.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasDatabaseName("UQ_cost_centers_company_code");
    }
}
