
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Banking;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Banking;

public class BankStatementLineConfiguration : AuditableEntityConfiguration<BankStatementLine>
{
    public override void Configure(EntityTypeBuilder<BankStatementLine> builder)
    {
        base.Configure(builder);

        builder.ToTable("bank_statement_lines", table =>
        {
            table.HasCheckConstraint(
                "CK_bank_statement_lines_description",
                "LEN(LTRIM(RTRIM([description]))) > 0");

            table.HasCheckConstraint(
                "CK_bank_statement_lines_reference_number",
                "[reference_number] IS NULL OR LEN(LTRIM(RTRIM([reference_number]))) > 0");
        });


        // Properties
        builder.Property(x => x.BankStatementId)
            .HasColumnName("bank_statement_id")
            .IsRequired();

        builder.Property(x => x.TransactionDate)
            .HasColumnName("transaction_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.ValueDate)
            .HasColumnName("value_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.ReferenceNumber)
            .HasColumnName("reference_number")
            .HasMaxLength(36);

        // Relationship
        builder.HasOne(x => x.BankStatement)
            .WithMany()
            .HasForeignKey(x => x.BankStatementId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index
        builder.HasIndex(x => x.BankStatementId)
            .HasDatabaseName("IX_bank_statement_lines_bank_statement_id");
    }
}
