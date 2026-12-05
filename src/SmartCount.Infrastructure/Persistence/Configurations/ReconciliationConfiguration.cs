
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Banking;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Infrastructure.Persistence.Configurations.Banking;

public class ReconciliationConfiguration : IEntityTypeConfiguration<Reconciliation>
{
    public void Configure(EntityTypeBuilder<Reconciliation> builder)
    {
        builder.ToTable("reconciliations");

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_reconciliations");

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
        builder.HasOne<BankStatementLine>()
            .WithOne()
            .HasForeignKey<Reconciliation>(x => x.BankStatementLineId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_reconciliations_bank_statement_lines");

        builder.HasOne<JournalLine>()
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
