
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Projects;
using SmartCount.Domain.Entities.Taxation;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class JournalLineConfiguration : AuditableEntityConfiguration<JournalLine>
{
    public override void Configure(EntityTypeBuilder<JournalLine> builder)
    {
        base.Configure(builder);

        builder.ToTable("journal_lines", table =>
        {
            table.HasCheckConstraint(
                "CK_journal_lines_amounts",
                "([debit] > 0 AND [credit] = 0) OR " +
                "([credit] > 0 AND [debit] = 0)");

            table.HasCheckConstraint(
                "CK_journal_lines_description",
                "LEN(LTRIM(RTRIM([description]))) > 0");
        });


        // Properties

        builder.Property(x => x.JournalEntryId)
            .HasColumnName("journal_entry_id")
            .IsRequired();

        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(x => x.CostCenterId)
            .HasColumnName("cost_center_id");

        builder.Property(x => x.ProjectId)
            .HasColumnName("project_id");

        builder.Property(x => x.TaxRateId)
            .HasColumnName("tax_rate_id");

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Debit)
            .HasColumnName("debit")
            .HasPrecision(18, 4)
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(x => x.Credit)
            .HasColumnName("credit")
            .HasPrecision(18, 4)
            .HasDefaultValue(0m)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.JournalEntry)
            .WithMany()
            .HasForeignKey(x => x.JournalEntryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_lines_journal_entries");

        builder.HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_lines_accounts");

        builder.HasOne(x => x.CostCenter)
            .WithMany()
            .HasForeignKey(x => x.CostCenterId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_lines_cost_centers");

        builder.HasOne(x => x.JournalEntry)
               .WithMany(x => x.JournalLines)
               .HasForeignKey(x => x.JournalEntryId)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("FK_journal_lines_journal_entries");


        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_lines_projects");

        builder.HasOne<TaxRate>()
            .WithMany()
            .HasForeignKey(x => x.TaxRateId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_journal_lines_tax_rates");

        // Indexes
        builder.HasIndex(x => x.JournalEntryId)
            .HasDatabaseName("IX_journal_lines_journal_entry_id");

        builder.HasIndex(x => x.AccountId)
            .HasDatabaseName("IX_journal_lines_account_id");
    }
}
