using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Invoices;
using SmartCount.Domain.Entities.Taxation;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Invoices;

public class InvoiceLineConfiguration : AuditableEntityConfiguration<InvoiceLine>
{
    public override void Configure(EntityTypeBuilder<InvoiceLine> builder)
    {
       base.Configure(builder);

        builder.ToTable("invoice_lines", table =>
        {
            table.HasCheckConstraint(
                "CK_invoice_lines_description",
                "LEN(LTRIM(RTRIM([description]))) > 0");

            table.HasCheckConstraint(
                "CK_invoice_lines_quantity",
                "[quantity] > 0");

            table.HasCheckConstraint(
                "CK_invoice_lines_unit_price",
                "[unit_price] >= 0");

            table.HasCheckConstraint(
                "CK_invoice_lines_amount",
                "[amount] >= 0");

            table.HasCheckConstraint(
                "CK_invoice_lines_tax_rate_percent",
                "[tax_rate_percent] >= 0 AND [tax_rate_percent] <= 100");

            table.HasCheckConstraint(
                "CK_invoice_lines_tax_amount",
                "[tax_amount] >= 0");
        });

        // Relationships Properties
        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(x => x.InvoiceId)
            .HasColumnName("invoice_id")
            .IsRequired();

        builder.Property(x => x.TaxRateId)
            .HasColumnName("tax_rate_id");

        // Invoice Line Properties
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
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.TaxAmount)
            .HasColumnName("tax_amount")
            .HasPrecision(18, 4)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.Invoice)
            .WithMany(x => x.InvoiceLines)
            .HasForeignKey(x => x.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TaxRate>()
            .WithMany()
            .HasForeignKey(x => x.TaxRateId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => x.InvoiceId)
            .HasDatabaseName("IX_invoice_lines_invoice_id");
    }
}