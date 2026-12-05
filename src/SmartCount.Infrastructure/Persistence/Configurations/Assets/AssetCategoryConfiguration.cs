using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Assets;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Infrastructure.Persistence.Configurations.Assets;

public class AssetCategoryConfiguration : IEntityTypeConfiguration<AssetCategory>
{
    public void Configure(EntityTypeBuilder<AssetCategory> builder)
    {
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

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_asset_categories");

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

        // BaseEntity
        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .HasColumnName("row_version")
            .IsRowVersion();

        // AuditableEntity
        builder.Property(x => x.CreatedById)
            .HasColumnName("created_by_id");

        builder.Property(x => x.CreatedOn)
            .HasColumnName("created_on")
            .HasColumnType("datetime2");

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
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_asset_categories_companies");

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.AssetAccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_asset_categories_asset_accounts");

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.DepreciationAccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_asset_categories_depreciation_accounts");

        builder.HasOne<Account>()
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