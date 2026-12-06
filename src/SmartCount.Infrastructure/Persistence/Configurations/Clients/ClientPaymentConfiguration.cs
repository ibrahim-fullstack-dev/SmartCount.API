using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Clients;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Clients;

public class ClientPaymentConfiguration : AuditableEntityConfiguration<ClientPayment>
{
    public override void Configure(EntityTypeBuilder<ClientPayment> builder)
    {
        base.Configure(builder);

        builder.ToTable("client_payments", table =>
        {
            table.HasCheckConstraint(
                "CK_client_payments_amount",
                "[amount] > 0");

            table.HasCheckConstraint(
                "CK_client_payments_reference_number",
                "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
        });

        // Properties
        builder.Property(x => x.AccountingPeriodId)
            .HasColumnName("accounting_period_id")
            .IsRequired();

        builder.Property(x => x.ClientId)
            .HasColumnName("client_id")
            .IsRequired();

        builder.Property(x => x.PaymentDate)
            .HasColumnName("payment_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.ReferenceNumber)
            .HasColumnName("reference_number")
            .HasMaxLength(36);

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
        builder.HasIndex(x => x.AccountingPeriodId)
            .HasDatabaseName("IX_client_payments_accounting_period_id");

        builder.HasIndex(x => x.ClientId)
            .HasDatabaseName("IX_client_payments_client_id");
    }
}