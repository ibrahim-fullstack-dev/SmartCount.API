
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.System;

namespace SmartCount.Infrastructure.Persistence.Configurations.System;

public class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.ToTable("features", table =>
        {
            table.HasCheckConstraint(
                "CK_features_code",
                """
                LEN(LTRIM(RTRIM([code]))) > 0
                AND [code] = UPPER([code])
                AND [code] NOT LIKE '%[^A-Z0-9_]%'
                """);

            table.HasCheckConstraint(
                "CK_features_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");
        });

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_features");

        // Properties
        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Indexes
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("UQ_features_code");
    }
}
