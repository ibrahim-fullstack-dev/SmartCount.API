using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Suppliers;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Infrastructure.Persistence.Configurations.Suppliers;

public class SupplierPaymentConfiguration : IEntityTypeConfiguration<SupplierPayment>
{
    public void Configure(EntityTypeBuilder<SupplierPayment> builder)
    {
        builder.ToTable("supplier_payments", table =>
        {
            table.HasCheckConstraint(
                "CK_supplier_payments_amount",
                "[amount] > 0");

            table.HasCheckConstraint(
                "CK_supplier_payments_reference_number",
                "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
        });

        builder.HasKey(x => x.Id)
            .HasName("PK_supplier_payments");

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.AccountingPeriodId)
            .HasColumnName("accounting_period_id")
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .HasColumnName("supplier_id")
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.PaymentDate)
            .HasColumnName("payment_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.ReferenceNumber)
            .HasColumnName("reference_number")
            .HasMaxLength(36);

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
            .HasConstraintName("FK_supplier_payments_accounting_periods");

        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_supplier_payments_suppliers");

        // Indexes
        builder.HasIndex(x => x.AccountingPeriodId)
            .HasDatabaseName("IX_supplier_payments_accounting_period_id");

        builder.HasIndex(x => x.SupplierId)
            .HasDatabaseName("IX_supplier_payments_supplier_id");
    }
}