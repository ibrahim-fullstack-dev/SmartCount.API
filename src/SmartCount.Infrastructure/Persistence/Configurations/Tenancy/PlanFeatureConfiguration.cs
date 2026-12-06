
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.System;
using SmartCount.Domain.Entities.Tenancy;

namespace SmartCount.Infrastructure.Persistence.Configurations.Tenancy;

public class PlanFeatureConfiguration : IEntityTypeConfiguration<PlanFeature>
{
    public void Configure(EntityTypeBuilder<PlanFeature> builder)
    {
        builder.ToTable("plan_features", table =>
        {
            table.HasCheckConstraint(
                "CK_plan_features_limit",
                "[limit_value] IS NULL OR [limit_value] >= 0");
        });

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_plan_features");

        // Properties
        builder.Property(x => x.PlanId)
            .HasColumnName("plan_id")
            .IsRequired();

        builder.Property(x => x.FeatureId)
            .HasColumnName("feature_id")
            .IsRequired();

        builder.Property(x => x.IsEnabled)
            .HasColumnName("is_enabled")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.LimitValue)
            .HasColumnName("limit_value")
            .IsRequired(false);

        // Relationships
        builder.HasOne(x => x.Plan)
            .WithMany()
            .HasForeignKey(x => x.PlanId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_plan_features_plans");

        builder.HasOne(x => x.Feature)
            .WithMany()
            .HasForeignKey(x => x.FeatureId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_plan_features_features");

        // Indexes
        builder.HasIndex(x => new { x.PlanId, x.FeatureId })
            .IsUnique()
            .HasDatabaseName("UQ_plan_features");

        builder.HasIndex(x => x.FeatureId)
            .HasDatabaseName("IX_plan_features_feature_id");
    }
}
