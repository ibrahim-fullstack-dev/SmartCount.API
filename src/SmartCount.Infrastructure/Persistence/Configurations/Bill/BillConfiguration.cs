using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Bills;
using SmartCount.Domain.Entities.Suppliers;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Enums;

namespace SmartCount.Infrastructure.Persistence.Configurations.Bills;

public class BillConfiguration : IEntityTypeConfiguration<Bill>
{
    public void Configure(EntityTypeBuilder<Bill> builder)
    {
        builder.ToTable("bills", table =>
        {
            table.HasCheckConstraint(
                "CK_bills_bill_number",
                "LEN(LTRIM(RTRIM([bill_number]))) > 0");

            table.HasCheckConstraint(
                "CK_bills_dates",
                "[due_date] >= [issue_date]");

            table.HasCheckConstraint(
                "CK_bills_status",
                "[status] IN ('Draft', 'Issued', 'PartiallyPaid', 'Paid', 'Cancelled')");
        });

        builder.HasKey(x => x.Id)
            .HasName("PK_bills");

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.AccountingPeriodId)
            .HasColumnName("accounting_period_id")
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .HasColumnName("supplier_id")
            .IsRequired();

        builder.Property(x => x.BillNumber)
            .HasColumnName("bill_number")
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.IssueDate)
            .HasColumnName("issue_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.DueDate)
            .HasColumnName("due_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(16)
            .HasConversion<string>()
            .HasDefaultValue(DocumentStatus.Draft)
            .IsRequired();

        // Base Entity Properties
        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .HasColumnName("row_version")
            .IsRowVersion();

        // Audit Properties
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

        // Relationships
        builder.HasOne<AccountingPeriod>()
            .WithMany()
            .HasForeignKey(x => x.AccountingPeriodId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_bills_accounting_periods");

        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_bills_suppliers");

        // Index
        builder.HasIndex(x => new { x.AccountingPeriodId, x.BillNumber })
            .IsUnique()
            .HasDatabaseName("UQ_bills_period_number");
    }
}