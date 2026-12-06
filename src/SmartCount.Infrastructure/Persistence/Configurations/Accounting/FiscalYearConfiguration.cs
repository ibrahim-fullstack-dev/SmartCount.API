
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class FiscalYearConfiguration : AuditableEntityConfiguration<FiscalYear>
{
    public override void Configure(EntityTypeBuilder<FiscalYear> builder)
    {
        base.Configure(builder);

        builder.ToTable("fiscal_years", table =>
        {
            table.HasCheckConstraint(
                "CK_fiscal_years_date_range",
                "[end_date] >= [start_date]");
        });

        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.IsClosed)
            .HasColumnName("is_closed")
            .HasDefaultValue(false)
            .IsRequired();

        // Relationship
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique Index
        builder.HasIndex(x => new { x.CompanyId, x.StartDate })
            .IsUnique()
            .HasDatabaseName("UQ_fiscal_years_company_start_date");
    }
}
