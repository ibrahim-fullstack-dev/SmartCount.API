
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Assets;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Assets;

public class DepreciationConfiguration : AuditableEntityConfiguration<Depreciation>
{
    public override void Configure(EntityTypeBuilder<Depreciation> builder)
    {
        base.Configure(builder);

        builder.ToTable("depreciations", table =>
        {
            table.HasCheckConstraint(
                "CK_depreciations_amount",
                "[amount] > 0");
        });


        // Properties

        builder.Property(x => x.FixedAssetId)
            .HasColumnName("fixed_asset_id")
            .IsRequired();

        builder.Property(x => x.JournalEntryId)
            .HasColumnName("journal_entry_id")
            .IsRequired();

        builder.Property(x => x.DepreciationDate)
            .HasColumnName("depreciation_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 4)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.FixedAsset)
            .WithMany()
            .HasForeignKey(x => x.FixedAssetId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_depreciations_fixed_assets");

        builder.HasOne(x => x.JournalEntry)
            .WithMany()
            .HasForeignKey(x => x.JournalEntryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_depreciations_journal_entries");

        // Indexes
        builder.HasIndex(x => x.FixedAssetId)
            .HasDatabaseName("IX_depreciations_fixed_asset_id");

        builder.HasIndex(x => x.JournalEntryId)
            .IsUnique()
            .HasDatabaseName("UX_depreciations_journal_entry_id");
    }
}
