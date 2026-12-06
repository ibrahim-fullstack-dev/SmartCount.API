
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Banking;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Banking;

public class ReconciliationConfiguration : AuditableEntityConfiguration<Reconciliation>
{
    public override void Configure(EntityTypeBuilder<Reconciliation> builder)
    {
        base.Configure(builder);

        builder.ToTable("reconciliations");

        // Properties
        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.BankStatementLineId)
            .HasColumnName("bank_statement_line_id")
            .IsRequired();

        builder.Property(x => x.JournalLineId)
            .HasColumnName("journal_line_id")
            .IsRequired();

        builder.Property(x => x.ReconciliationDate)
            .HasColumnName("reconciliation_date")
            .HasColumnType("date")
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.BankStatementLine)
            .WithOne()
            .HasForeignKey<Reconciliation>(x => x.BankStatementLineId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_reconciliations_bank_statement_lines");

        builder.HasOne(x => x.JournalLine)
            .WithOne()
            .HasForeignKey<Reconciliation>(x => x.JournalLineId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_reconciliations_journal_lines");

        // Unique Indexes
        builder.HasIndex(x => x.BankStatementLineId)
            .IsUnique()
            .HasDatabaseName("UX_reconciliations_bank_statement_line_id");

        builder.HasIndex(x => x.JournalLineId)
            .IsUnique()
            .HasDatabaseName("UX_reconciliations_journal_line_id");
    }
}
