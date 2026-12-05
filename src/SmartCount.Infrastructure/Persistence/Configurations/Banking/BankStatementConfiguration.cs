
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Banking;

namespace SmartCount.Infrastructure.Persistence.Configurations.Banking;

public class BankStatementConfiguration : IEntityTypeConfiguration<BankStatement>
{
    public void Configure(EntityTypeBuilder<BankStatement> builder)
    {
        builder.ToTable("bank_statements", table =>
        {
            table.HasCheckConstraint(
                "CK_bank_statements_statement_number",
                "LEN(LTRIM(RTRIM([statement_number]))) > 0");

            table.HasCheckConstraint(
                "CK_bank_statements_dates",
                "[end_date] >= [start_date]");
        });

        // Primary Key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.BankAccountId)
            .HasColumnName("bank_account_id")
            .IsRequired();

        builder.Property(x => x.StatementNumber)
            .HasColumnName("statement_number")
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.OpeningBalance)
            .HasColumnName("opening_balance")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.ClosingBalance)
            .HasColumnName("closing_balance")
            .HasPrecision(18, 4)
            .IsRequired();

        // BaseEntity Properties
        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .HasColumnName("row_version")
            .IsRowVersion();

        // AuditableEntity Properties
        builder.Property(x => x.CreatedById)
            .HasColumnName("created_by_id");

        builder.Property(x => x.CreatedOn)
            .HasColumnName("created_on")
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(x => x.UpdatedById)
            .HasColumnName("updated_by_id")
            .HasColumnType("datetime2");

        builder.Property(x => x.DeletedById)
            .HasColumnName("deleted_by_id");

        builder.Property(x => x.DeletedOn)
            .HasColumnName("deleted_on")
            .HasColumnType("datetime2");

        // Relationship
        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(x => x.BankAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index
        builder.HasIndex(x => new { x.BankAccountId, x.StatementNumber })
            .IsUnique()
            .HasDatabaseName("UX_bank_statements_account_number");
    }
}
