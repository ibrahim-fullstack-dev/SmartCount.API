using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCount.Domain.Entities.Tenancy;
using SmartCount.Domain.Entities.System;

namespace SmartCount.Infrastructure.Persistence.Configurations.Tenancy;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("subscriptions", table =>
        {
            table.HasCheckConstraint(
                "CK_subscriptions_status",
                "[status] IN ('Trialing', 'Active', 'PastDue', 'Cancelled', 'Expired')");

            table.HasCheckConstraint(
                "CK_subscriptions_billing_cycle",
                "[billing_cycle] IN ('Monthly', 'Yearly')");

            table.HasCheckConstraint(
                "CK_subscriptions_price",
                "[price] >= 0");

            table.HasCheckConstraint(
                "CK_subscriptions_period_end",
                "[current_period_end] > [current_period_start]");

            table.HasCheckConstraint(
                "CK_subscriptions_period_start",
                "[current_period_start] >= [start_date]");

            table.HasCheckConstraint(
                "CK_subscriptions_trial_end",
                "[trial_ends_on] IS NULL OR [trial_ends_on] > [start_date]");

            table.HasCheckConstraint(
                "CK_subscriptions_cancelled_on",
                "([status] = 'Cancelled' AND [cancelled_on] IS NOT NULL) OR " +
                "([status] <> 'Cancelled' AND [cancelled_on] IS NULL)");

            table.HasCheckConstraint(
                "CK_subscriptions_cancel_at_period_end",
                "[cancel_at_period_end] = 0 OR [status] NOT IN ('Cancelled', 'Expired')");
        });

        // Primary Key
        builder.HasKey(x => x.Id)
            .HasName("PK_subscriptions");

        // Relationships
        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(x => x.PlanId)
            .HasColumnName("plan_id")
            .IsRequired();

        builder.Property(x => x.CurrencyId)
            .HasColumnName("currency_id")
            .IsRequired();

        builder.HasOne(x => x.Tenant)
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_subscriptions_tenants");

        builder.HasOne(x => x.Plan)
            .WithMany()
            .HasForeignKey(x => x.PlanId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_subscriptions_plans");

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_subscriptions_currencies");

        // Status
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(12)
            .IsRequired();

        // Price
        builder.Property(x => x.Price)
            .HasColumnName("price")
            .HasPrecision(18, 4)
            .IsRequired();

        // Billing Cycle
        builder.Property(x => x.BillingCycle)
            .HasColumnName("billing_cycle")
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        // Dates
        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.CurrentPeriodStart)
            .HasColumnName("current_period_start")
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.CurrentPeriodEnd)
            .HasColumnName("current_period_end")
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.TrialEndsOn)
            .HasColumnName("trial_ends_on")
            .HasColumnType("datetime2")
            .IsRequired(false);

        // Cancellation
        builder.Property(x => x.CancelAtPeriodEnd)
            .HasColumnName("cancel_at_period_end")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.CancelledOn)
            .HasColumnName("cancelled_on")
            .HasColumnType("datetime2")
            .IsRequired(false);

        // Indexes
        builder.HasIndex(x => x.TenantId)
            .HasDatabaseName("IX_subscriptions_tenant_id");

        builder.HasIndex(x => x.TenantId)
            .IsUnique()
            .HasFilter("[status] <> 'Cancelled' AND [status] <> 'Expired'")
            .HasDatabaseName("UX_subscriptions_tenant_current");
    }
}