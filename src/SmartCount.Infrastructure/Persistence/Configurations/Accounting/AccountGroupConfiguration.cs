using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class AccountGroupConfiguration : AuditableEntityConfiguration<AccountGroup>
{
    public override void Configure(EntityTypeBuilder<AccountGroup> builder)
    {
        base.Configure(builder);

        builder.ToTable("account_groups", table =>
        {
            table.HasCheckConstraint(
                "CK_account_groups_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");

            table.HasCheckConstraint(
                "CK_account_groups_code",
                """
                LEN(LTRIM(RTRIM([code]))) > 0
                AND [code] = UPPER([code])
                AND [code] NOT LIKE '%[^A-Z0-9_]%'
                """);

            table.HasCheckConstraint(
                "CK_account_groups_parent",
                "[parent_group_id] IS NULL OR [parent_group_id] <> [id]");
        });

        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.AccountTypeId)
            .HasColumnName("account_type_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.ParentGroupId)
            .HasColumnName("parent_group_id")
            .IsRequired(false);

        // Relationships
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_account_groups_companies");

        builder.HasOne<AccountType>()
            .WithMany()
            .HasForeignKey(x => x.AccountTypeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_account_groups_account_types");

        builder.HasOne<AccountGroup>()
            .WithMany()
            .HasForeignKey(x => x.ParentGroupId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_account_groups_parent_groups");

        // Indexes
        builder.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasDatabaseName("UQ_account_groups_company_code");

        builder.HasIndex(x => x.AccountTypeId)
            .HasDatabaseName("IX_account_groups_account_type_id");

        builder.HasIndex(x => x.ParentGroupId)
            .HasDatabaseName("IX_account_groups_parent_group_id");
    }
}