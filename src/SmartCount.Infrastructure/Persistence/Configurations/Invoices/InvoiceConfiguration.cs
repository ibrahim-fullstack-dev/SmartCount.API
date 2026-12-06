using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Clients;
using SmartCount.Domain.Entities.Invoices;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Invoices;

public class InvoiceConfiguration : AuditableEntityConfiguration<Invoice>
{
    public override void Configure(EntityTypeBuilder<Invoice> builder)
    {
        base.Configure(builder);

        builder.ToTable("invoices", table =>
        {
            table.HasCheckConstraint(
                "CK_invoices_invoice_number",
                "LEN(LTRIM(RTRIM([invoice_number]))) > 0");

            table.HasCheckConstraint(
                "CK_invoices_dates",
                "[due_date] >= [issue_date]");

            table.HasCheckConstraint(
                "CK_invoices_status",
                "[status] IN ('Draft', 'Issued', 'PartiallyPaid', 'Paid', 'Cancelled')");
        });

        // Properties
        builder.Property(x => x.AccountingPeriodId)
            .HasColumnName("accounting_period_id")
            .IsRequired();

        builder.Property(x => x.ClientId)
            .HasColumnName("client_id")
            .IsRequired();

        builder.Property(x => x.InvoiceNumber)
            .HasColumnName("invoice_number")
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
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.AccountingPeriod)
            .WithMany()
            .HasForeignKey(x => x.AccountingPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Client)
            .WithMany()
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => new { x.AccountingPeriodId, x.InvoiceNumber })
            .IsUnique()
            .HasDatabaseName("UQ_invoices_period_number");
    }
}