using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Bills;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Taxation;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Bills;

public class BillLineConfiguration : AuditableEntityConfiguration<BillLine>
{
    public override void Configure(EntityTypeBuilder<BillLine> builder)
    {
        base.Configure(builder);

        builder.ToTable("bill_lines", table =>
        {
            table.HasCheckConstraint(
                "CK_bill_lines_description",
                "LEN(LTRIM(RTRIM([description]))) > 0");

            table.HasCheckConstraint(
                "CK_bill_lines_quantity",
                "[quantity] > 0");

            table.HasCheckConstraint(
                "CK_bill_lines_unit_price",
                "[unit_price] >= 0");

            table.HasCheckConstraint(
                "CK_bill_lines_amount",
                "[amount] >= 0");

            table.HasCheckConstraint(
                "CK_bill_lines_tax_rate_percent",
                "[tax_rate_percent] BETWEEN 0 AND 100");

            table.HasCheckConstraint(
                "CK_bill_lines_tax_amount",
                "[tax_amount] >= 0");
        });

        builder.Property(x => x.BillId)
            .HasColumnName("bill_id")
            .IsRequired();

        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(x => x.TaxRateId)
            .HasColumnName("tax_rate_id");

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.UnitPrice)
            .HasColumnName("unit_price")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.TaxRatePercent)
            .HasColumnName("tax_rate_percent")
            .HasPrecision(7, 4)
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(x => x.TaxAmount)
            .HasColumnName("tax_amount")
            .HasPrecision(18, 4)
            .IsRequired();

        // Relationships
        builder.HasOne<Bill>()
            .WithMany()
            .HasForeignKey(x => x.BillId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_bill_lines_bills");

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_bill_lines_accounts");

        builder.HasOne<TaxRate>()
            .WithMany()
            .HasForeignKey(x => x.TaxRateId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_bill_lines_tax_rates");

        // Index
        builder.HasIndex(x => x.BillId)
            .HasDatabaseName("IX_bill_lines_bill_id");
    }
}