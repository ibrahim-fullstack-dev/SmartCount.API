
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Banking;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Entities.System;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Banking;

public class BankAccountConfiguration : AuditableEntityConfiguration<BankAccount>
{
    public override void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        base.Configure(builder);

        builder.ToTable("bank_accounts", table =>
        {
            table.HasCheckConstraint(
                "CK_bank_accounts_account_number",
                "LEN(LTRIM(RTRIM([account_number]))) > 0");

            table.HasCheckConstraint(
                "CK_bank_accounts_bank_name",
                "LEN(LTRIM(RTRIM([bank_name]))) > 0");

            table.HasCheckConstraint(
                "CK_bank_accounts_routing_number",
                "[routing_number] IS NULL OR LEN(LTRIM(RTRIM([routing_number]))) > 0");
        });


        // Properties
        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.CurrencyId)
            .HasColumnName("currency_id")
            .IsRequired();

        builder.Property(x => x.AccountNumber)
            .HasColumnName("account_number")
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.BankName)
            .HasColumnName("bank_name")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.RoutingNumber)
            .HasColumnName("routing_number")
            .HasMaxLength(36);

        // Relationships
        builder.HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => x.CompanyId)
            .HasDatabaseName("IX_bank_accounts_company_id");

        builder.HasIndex(x => x.CurrencyId)
            .HasDatabaseName("IX_bank_accounts_currency_id");

        builder.HasIndex(x => x.AccountId)
            .IsUnique()
            .HasDatabaseName("UX_bank_accounts_account_id");
    }
}
