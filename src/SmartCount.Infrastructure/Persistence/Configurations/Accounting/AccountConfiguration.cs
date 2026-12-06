using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class AccountConfiguration : AuditableEntityConfiguration<Account>
{
    public override void Configure(EntityTypeBuilder<Account> builder)
    {
        base.Configure(builder);

        builder.ToTable("accounts", table =>
        {
            table.HasCheckConstraint(
                "CK_accounts_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");

            table.HasCheckConstraint(
                "CK_accounts_code",
                """
                LEN(LTRIM(RTRIM([code]))) > 0
                AND [code] = UPPER([code])
                AND [code] NOT LIKE '%[^A-Z0-9_]%'
                """);
        });


        // Properties
        builder.Property(x => x.AccountGroupId)
            .HasColumnName("account_group_id")
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.AccountGroup)
            .WithMany()
            .HasForeignKey(x => x.AccountGroupId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_accounts_account_groups");

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_accounts_companies");

        // Indexes
        builder.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasDatabaseName("UQ_accounts_company_code");

        builder.HasIndex(x => x.AccountGroupId)
            .HasDatabaseName("IX_accounts_account_group_id");
    }
}