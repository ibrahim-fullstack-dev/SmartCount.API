
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Enums;

namespace SmartCount.Domain.Entities.Assets;

public class FixedAsset : AuditableEntity
{
    public decimal AcquisitionCost { get; private set; }

    public DateTime AcquisitionDate { get; private set; }

    public int AssetCategoryId { get; private set; }

    public string Code { get; private set; } = null!;

    public int CompanyId { get; private set; }

    public string Name { get; private set; } = null!;

    public decimal SalvageValue { get; private set; }

    public FixedAssetStatus Status { get; private set; }

    public Company Company { get; private set; } = null!;

    public AssetCategory AssetCategory { get; private set; } = null!;

    private FixedAsset()
    {
    }

    private FixedAsset(decimal acquisitionCost,DateTime acquisitionDate,int assetCategoryId,string code,int companyId,string name,decimal salvageValue)
    {
        AcquisitionCost = acquisitionCost;
        AcquisitionDate = acquisitionDate.Date;
        AssetCategoryId = assetCategoryId;
        Code = code;
        CompanyId = companyId;
        Name = name;
        SalvageValue = salvageValue;
        Status = FixedAssetStatus.Active;
    }

    public static FixedAsset Create(decimal acquisitionCost,DateTime acquisitionDate,int assetCategoryId,string code,int companyId,string name,decimal salvageValue)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));
        Guard.AgainstInvalidId(assetCategoryId, nameof(assetCategoryId));

        Guard.AgainstPositiveNumber(
            acquisitionCost,
            nameof(acquisitionCost));

        Guard.AgainstNegativeNumber(
            salvageValue,
            nameof(salvageValue));

        if (salvageValue > acquisitionCost)
        {
            throw new ArgumentException(
                "Salvage value cannot exceed acquisition cost.",
                nameof(salvageValue));
        }

        Guard.AgainstDefaultDate(
            acquisitionDate,
            nameof(acquisitionDate));

        code = Guard.ValidateCode(code, 9, nameof(Code));
        name = Guard.ValidateRequiredText(name, 120, nameof(Name));

        return new FixedAsset(acquisitionCost,acquisitionDate,assetCategoryId,code,companyId,name,salvageValue);
    }

    public void UpdateName(string name)
    {
        EnsureActive();

        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
    }

    public void Dispose()
    {
        EnsureActive();

        Status = FixedAssetStatus.Disposed;
    }

    public void WriteOff()
    {
        EnsureActive();

        Status = FixedAssetStatus.WrittenOff;
    }

    private void EnsureActive()
    {
        if (Status != FixedAssetStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active fixed assets can be modified.");
        }
    }

}
