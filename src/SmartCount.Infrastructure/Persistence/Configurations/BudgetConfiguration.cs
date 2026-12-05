
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Budgeting;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Infrastructure.Persistence.Configurations.Budgeting;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("budgets", table =>
        {
            table.HasCheckConstraint(
                "CK_budgets_name",
                "LEN(TRIM([name])) > 0");
        });

        // Primary Key
        builder.HasKey(x => x.Id);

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

        // BaseEntity Properties
        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .HasColumnName("row_version")
            .IsRowVersion();

        // AuditableEntity Properties
        builder.Property(x => x.CreatedById)
            .HasColumnName("created_by_id");

        builder.Property(x => x.CreatedOn)
            .HasColumnName("created_on")
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(x => x.UpdatedById)
            .HasColumnName("updated_by_id")
            .HasColumnType("datetime2");

        builder.Property(x => x.DeletedById)
            .HasColumnName("deleted_by_id");

        builder.Property(x => x.DeletedOn)
            .HasColumnName("deleted_on")
            .HasColumnType("datetime2");

        // Relationships
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FiscalYear>()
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
