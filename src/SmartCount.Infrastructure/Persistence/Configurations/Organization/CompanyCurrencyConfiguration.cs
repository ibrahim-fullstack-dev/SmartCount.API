using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Entities.System;

namespace SmartCount.Infrastructure.Persistence.Configurations.Organization;

public class CompanyCurrencyConfiguration : IEntityTypeConfiguration<CompanyCurrency>
{
    public void Configure(EntityTypeBuilder<CompanyCurrency> builder)
    {
        builder.ToTable("company_currencies");

        builder.HasKey(x => new { x.CompanyId, x.CurrencyId })
            .HasName("PK_company_currencies");

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.CurrencyId)
            .HasColumnName("currency_id")
            .IsRequired();

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_company_currencies_companies");

        builder.HasOne<Currency>()
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_company_currencies_currencies");

        builder.HasIndex(x => x.CurrencyId)
            .HasDatabaseName("IX_company_currencies_currency_id");
    }
}