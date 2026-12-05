
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Banking;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Entities.System;

namespace SmartCount.Infrastructure.Persistence.Configurations.Banking;

public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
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

        // Primary Key
        builder.HasKey(x => x.Id);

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
        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Currency>()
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
