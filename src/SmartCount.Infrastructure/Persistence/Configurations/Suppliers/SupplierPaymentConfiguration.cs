using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Suppliers;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Suppliers;

public class SupplierPaymentConfiguration : AuditableEntityConfiguration<SupplierPayment>
{
    public override void Configure(EntityTypeBuilder<SupplierPayment> builder)
    {
        base.Configure(builder);

        builder.ToTable("supplier_payments", table =>
        {
            table.HasCheckConstraint(
                "CK_supplier_payments_amount",
                "[amount] > 0");

            table.HasCheckConstraint(
                "CK_supplier_payments_reference_number",
                "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
        });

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

        // Relationships
        builder.HasOne(x => x.AccountingPeriod)
            .WithMany()
            .HasForeignKey(x => x.AccountingPeriodId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_supplier_payments_accounting_periods");

        builder.HasOne(x => x.Supplier)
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