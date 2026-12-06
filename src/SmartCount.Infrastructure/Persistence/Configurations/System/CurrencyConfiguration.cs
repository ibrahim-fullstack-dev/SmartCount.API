
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.System;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.System;

public class CurrencyConfiguration : AuditableEntityConfiguration<Currency>
{
    public override void Configure(EntityTypeBuilder<Currency> builder)
    {
        base.Configure(builder);

        builder.ToTable("currencies", table =>
        {
            table.HasCheckConstraint(
                "CK_currencies_code",
                "LEN([code]) = 3 AND [code] = UPPER([code]) AND [code] NOT LIKE '%[^A-Z]%'");

            table.HasCheckConstraint(
                "CK_currencies_decimal_places",
                "[decimal_places] BETWEEN 0 AND 4");

            table.HasCheckConstraint(
                "CK_currencies_name_ar",
                "LEN(LTRIM(RTRIM([name_ar]))) > 0");

            table.HasCheckConstraint(
                "CK_currencies_name_en",
                "LEN(LTRIM(RTRIM([name_en]))) > 0");
        });

        // Properties
        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.NameAr)
            .HasColumnName("name_ar")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.NameEn)
            .HasColumnName("name_en")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Symbol)
            .HasColumnName("symbol")
            .HasMaxLength(10);

        builder.Property(x => x.DecimalPlaces)
            .HasColumnName("decimal_places")
            .HasDefaultValue((byte)2)
            .IsRequired();

        builder.Property(x => x.IsSystem)
            .HasColumnName("is_system")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Unique Index
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("UQ_currencies_code");
    }
}
