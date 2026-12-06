using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Assets;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Assets;

public class FixedAssetConfiguration : AuditableEntityConfiguration<FixedAsset>
{
    public override void Configure(EntityTypeBuilder<FixedAsset> builder)
    {
        base.Configure(builder);

        builder.ToTable("fixed_assets", table =>
        {
            table.HasCheckConstraint(
                "CK_fixed_assets_acquisition_cost",
                "[acquisition_cost] > 0");

            table.HasCheckConstraint(
                "CK_fixed_assets_salvage_value",
                "[salvage_value] >= 0 AND [salvage_value] <= [acquisition_cost]");

            table.HasCheckConstraint(
                "CK_fixed_assets_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");

            table.HasCheckConstraint(
                "CK_fixed_assets_code",
                "LEN(LTRIM(RTRIM([code]))) > 0 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z0-9_]%'");

            table.HasCheckConstraint(
                "CK_fixed_assets_status",
                "[status] IN ('Active', 'Disposed', 'WrittenOff')");
        });

        // Properties
        builder.Property(x => x.AcquisitionCost)
            .HasColumnName("acquisition_cost")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.AcquisitionDate)
            .HasColumnName("acquisition_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.AssetCategoryId)
            .HasColumnName("asset_category_id")
            .IsRequired();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(9)
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.SalvageValue)
            .HasColumnName("salvage_value")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(12)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AssetCategory)
            .WithMany()
            .HasForeignKey(x => x.AssetCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasDatabaseName("UQ_fixed_assets_company_code");
    }
}