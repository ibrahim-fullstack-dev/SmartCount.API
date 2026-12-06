
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Tenancy;
using SmartCount.Domain.Entities.System;
using SmartCount.Infrastructure.Persistence.Configurations.Common;


namespace SmartCount.Infrastructure.Persistence.Configurations.Tenancy;

public class PlanConfiguration : BaseEntityConfiguration<Plan>
{
    public override void Configure(EntityTypeBuilder<Plan> builder)
    {
        base.Configure(builder);

        builder.ToTable("plans", table =>
        {
            table.HasCheckConstraint(
                "CK_plans_code",
                """
                LEN(LTRIM(RTRIM([code]))) > 0
                AND [code] = UPPER([code])
                AND [code] NOT LIKE '%[^A-Z0-9_]%'
                """);

            table.HasCheckConstraint(
                "CK_plans_name",
                "LEN(LTRIM(RTRIM([name]))) > 0");

            table.HasCheckConstraint(
                "CK_plans_monthly_price",
                "[monthly_price] >= 0");

            table.HasCheckConstraint(
                "CK_plans_yearly_price",
                "[yearly_price] >= 0");
        });

        // Properties
        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.MonthlyPrice)
            .HasColumnName("monthly_price")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.YearlyPrice)
            .HasColumnName("yearly_price")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.CurrencyId)
            .HasColumnName("currency_id")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        // Relationships
        builder.HasOne<Currency>()
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_plans_currencies");

        // Indexes
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("UQ_plans_code");

        builder.HasIndex(x => x.CurrencyId)
            .HasDatabaseName("IX_plans_currency_id");
    }
}
