
using SmartCount.Domain.Common;
using SmartCount.Domain.Entities.System;

namespace SmartCount.Domain.Entities.Tenancy;

public class PlanFeature
{
    public int Id { get; private set; }

    public int PlanId { get; private set; }

    public int FeatureId { get; private set; }

    public bool IsEnabled { get; private set; }

    public int? LimitValue { get; private set; }

    public Plan Plan { get; private set; } = null!;

    public Feature Feature { get; private set; } = null!;

    private PlanFeature() { }

    private PlanFeature(int planId,int featureId,bool isEnabled,int? limitValue)
    {
        PlanId = planId;
        FeatureId = featureId;
        IsEnabled = isEnabled;
        LimitValue = limitValue;
    }

    public static PlanFeature Create(int planId,int featureId,bool isEnabled,int? limitValue = null)
    {
        Guard.AgainstInvalidId(planId, nameof(PlanId));
        Guard.AgainstInvalidId(featureId, nameof(FeatureId));

        ValidateSettings(isEnabled, limitValue);

        return new PlanFeature(planId,featureId,isEnabled,limitValue);
    }

    public void UpdateSettings(bool isEnabled, int? limitValue = null)
    {
        ValidateSettings(isEnabled, limitValue);

        IsEnabled = isEnabled;
        LimitValue = limitValue;
    }

    private static void ValidateSettings(bool isEnabled,int? limitValue)
    {
        if (limitValue < 0)
            throw new ArgumentOutOfRangeException(nameof(limitValue));

        if (!isEnabled && limitValue.HasValue)
            throw new ArgumentException("A disabled feature cannot have a limit value.",nameof(limitValue));
    }
}
