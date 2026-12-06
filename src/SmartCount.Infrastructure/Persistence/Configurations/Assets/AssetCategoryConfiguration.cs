using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Assets;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Assets;

public class AssetCategoryConfiguration : AuditableEntityConfiguration<AssetCategory>
{
    public override void Configure(EntityTypeBuilder<AssetCategory> builder)
    {
        base.Configure(builder);

        builder.ToTable("asset_categories", table =>
        {
            table.HasCheckConstraint(
                "CK_asset_categories_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");

            table.HasCheckConstraint(
                "CK_asset_categories_useful_life",
                "[useful_life_months] > 0");

            table.HasCheckConstraint(
                "CK_asset_categories_depreciation_method",
                "[depreciation_method] IN ('StraightLine', 'DecliningBalance')");
        });

        
        // Properties
        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.AssetAccountId)
            .HasColumnName("asset_account_id")
            .IsRequired();

        builder.Property(x => x.DepreciationAccountId)
            .HasColumnName("depreciation_account_id")
            .IsRequired();

        builder.Property(x => x.ExpenseAccountId)
            .HasColumnName("expense_account_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.DepreciationMethod)
            .HasColumnName("depreciation_method")
            .HasConversion<string>()
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.UsefulLifeMonths)
            .HasColumnName("useful_life_months")
            .IsRequired();

        // Relationships
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_asset_categories_companies");

        builder.HasOne(x => x.AssetAccount)
            .WithMany()
            .HasForeignKey(x => x.AssetAccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_asset_categories_asset_accounts");

        builder.HasOne(x => x.DepreciationAccount)
            .WithMany()
            .HasForeignKey(x => x.DepreciationAccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_asset_categories_depreciation_accounts");

        builder.HasOne(x => x.ExpenseAccount)
            .WithMany()
            .HasForeignKey(x => x.ExpenseAccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_asset_categories_expense_accounts");

        // Indexes
        builder.HasIndex(x => new { x.CompanyId, x.Name })
            .IsUnique()
            .HasDatabaseName("UQ_asset_categories_company_name");
    }
}