
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Enums;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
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

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_journal_entries");

        // Properties
        builder.Property(x => x.Id)
            .HasColumnName("id");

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
            .HasConstraintName("FK_journal_entries_accounting_periods");

        builder.HasOne<Journal>()
            .WithMany()
            .HasForeignKey(x => x.JournalId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_entries_journals");

        // Indexes
        builder.HasIndex(x => x.AccountingPeriodId)
            .HasDatabaseName("IX_journal_entries_accounting_period_id");

        builder.HasIndex(x => x.JournalId)
            .HasDatabaseName("IX_journal_entries_journal_id");
    }
}
