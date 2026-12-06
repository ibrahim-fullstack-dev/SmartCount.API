
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Enums;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class JournalEntryConfiguration : AuditableEntityConfiguration<JournalEntry>
{
    public override void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("journal_entries", table =>
        {
            table.HasCheckConstraint(
                "CK_journal_entries_status",
                "[status] IN ('Draft', 'Posted', 'Reversed')");

            table.HasCheckConstraint(
                "CK_journal_entries_posting_date",
                "([status] = 'Draft' AND [posting_date] IS NULL) OR " +
                "([status] IN ('Posted', 'Reversed') AND [posting_date] IS NOT NULL)");

            table.HasCheckConstraint(
                "CK_journal_entries_description",
                "LEN(LTRIM(RTRIM([description]))) > 0");

            table.HasCheckConstraint(
                "CK_journal_entries_reference_number",
                "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
        });


        // Properties

        builder.Property(x => x.AccountingPeriodId)
            .HasColumnName("accounting_period_id")
            .IsRequired();

        builder.Property(x => x.JournalId)
            .HasColumnName("journal_id")
            .IsRequired();

        builder.Property(x => x.EntryDate)
            .HasColumnName("entry_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.PostingDate)
            .HasColumnName("posting_date")
            .HasColumnType("date");

        builder.Property(x => x.ReferenceNumber)
            .HasColumnName("reference_number")
            .HasMaxLength(36);

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(12)
            .HasDefaultValue(JournalEntryStatus.Draft)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.AccountingPeriod)
            .WithMany()
            .HasForeignKey(x => x.AccountingPeriodId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_entries_accounting_periods");

        builder.HasOne(x => x.Journal)
            .WithMany()
            .HasForeignKey(x => x.JournalId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_entries_journals");

        builder.HasMany(x => x.JournalLines)
           .WithOne(x => x.JournalEntry)
           .HasForeignKey(x => x.JournalEntryId)
           .OnDelete(DeleteBehavior.Restrict)
           .HasConstraintName("FK_journal_lines_journal_entries");

        // Indexes
        builder.HasIndex(x => x.AccountingPeriodId)
            .HasDatabaseName("IX_journal_entries_accounting_period_id");

        builder.HasIndex(x => x.JournalId)
            .HasDatabaseName("IX_journal_entries_journal_id");
    }
}
