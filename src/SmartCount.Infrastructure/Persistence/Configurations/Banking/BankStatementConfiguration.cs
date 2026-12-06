
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Banking;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Banking;

public class BankStatementConfiguration : AuditableEntityConfiguration<BankStatement>
{
    public override void Configure(EntityTypeBuilder<BankStatement> builder)
    {
        base.Configure(builder);

        builder.ToTable("bank_statements", table =>
        {
            table.HasCheckConstraint(
                "CK_bank_statements_statement_number",
                "LEN(LTRIM(RTRIM([statement_number]))) > 0");

            table.HasCheckConstraint(
                "CK_bank_statements_dates",
                "[end_date] >= [start_date]");
        });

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
