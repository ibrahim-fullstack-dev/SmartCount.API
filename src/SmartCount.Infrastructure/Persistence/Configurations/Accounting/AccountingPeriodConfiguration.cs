using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Infrastructure.Persistence.Configurations.Common;

namespace SmartCount.Infrastructure.Persistence.Configurations.Accounting;

public class AccountingPeriodConfiguration: AuditableEntityConfiguration<AccountingPeriod>
{
    public override void Configure(EntityTypeBuilder<AccountingPeriod> builder)
    {
        base.Configure(builder);

        builder.ToTable("accounting_periods", table =>
        {
            table.HasCheckConstraint(
                "CK_accounting_periods_period_number",
                "[period_number] > 0");

            table.HasCheckConstraint(
                "CK_accounting_periods_date_range",
                "[end_date] >= [start_date]");
        });

        builder.Property(x => x.FiscalYearId)
            .HasColumnName("fiscal_year_id")
            .IsRequired();

        builder.Property(x => x.PeriodNumber)
            .HasColumnName("period_number")
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.IsClosed)
            .HasColumnName("is_closed")
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasOne(x => x.FiscalYear)
            .WithMany()
            .HasForeignKey(x => x.FiscalYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.FiscalYearId, x.PeriodNumber })
            .IsUnique()
            .HasDatabaseName("UQ_accounting_periods_fiscal_year_period_number");
    }
}