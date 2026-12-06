
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Budgeting;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Budgeting;

public class BudgetConfiguration : AuditableEntityConfiguration<Budget>
{
    public override void Configure(EntityTypeBuilder<Budget> builder)
    {
        base.Configure(builder);

        builder.ToTable("budgets", table =>
        {
            table.HasCheckConstraint(
                "CK_budgets_name",
                "LEN(TRIM([name])) > 0");
        });


        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.FiscalYearId)
            .HasColumnName("fiscal_year_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.FiscalYear)
            .WithMany()
            .HasForeignKey(x => x.FiscalYearId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique Index
        builder.HasIndex(x => new
        {
            x.CompanyId,
            x.FiscalYearId,
            x.Name
        })
            .IsUnique()
            .HasDatabaseName("UQ_budgets_company_fiscal_year_name");

        // Index
        builder.HasIndex(x => x.FiscalYearId)
            .HasDatabaseName("IX_budgets_fiscal_year_id");
    }
}
