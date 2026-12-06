using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class AccountTypeConfiguration : AuditableEntityConfiguration<AccountType>
{
    public override void Configure(EntityTypeBuilder<AccountType> builder)
    {
        base.Configure(builder);

        builder.ToTable("account_types", table =>
        {
            table.HasCheckConstraint(
                "CK_account_types_code",
                """
                LEN(LTRIM(RTRIM([code]))) > 0
                AND [code] = UPPER([code])
                AND [code] NOT LIKE '%[^A-Z0-9_]%'
                """);

            table.HasCheckConstraint(
                "CK_account_types_name_ar",
                "LEN(LTRIM(RTRIM([name_ar]))) > 0");

            table.HasCheckConstraint(
                "CK_account_types_name_en",
                "LEN(LTRIM(RTRIM([name_en]))) > 0");

            table.HasCheckConstraint(
                "CK_account_types_normal_balance",
                "[normal_balance] IN ('Debit', 'Credit')");

            table.HasCheckConstraint(
                "CK_account_types_financial_statement",
                "[financial_statement] IN ('BalanceSheet', 'IncomeStatement')");

            table.HasCheckConstraint(
                "CK_account_types_system",
                """
                ([is_system] = 1 AND [company_id] IS NULL)
                OR
                ([is_system] = 0 AND [company_id] IS NOT NULL)
                """);
        });


        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired(false);

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.NameAr)
            .HasColumnName("name_ar")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.NameEn)
            .HasColumnName("name_en")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.NormalBalance)
            .HasColumnName("normal_balance")
            .HasMaxLength(6)
            .IsRequired();

        builder.Property(x => x.FinancialStatement)
            .HasColumnName("financial_statement")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.IsSystem)
            .HasColumnName("is_system")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Relationship
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_account_types_companies");

        // Indexes
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasFilter("[company_id] IS NULL")
            .HasDatabaseName("UX_account_types_system_code");

        builder.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasFilter("[company_id] IS NOT NULL")
            .HasDatabaseName("UX_account_types_company_code");
    }
}