namespace Ads.Planning.Api.Models;

/// <summary>A row from XXADS_PLAN_EQ_DEPT_RES_V (Available ADS Equipment Set list).</summary>
public record EquipmentSetDeptResRow
{
    public string? EquipmentSet { get; init; }
    public string? DepartmentClass { get; init; }
    public string? ResourceCode { get; init; }
}

/// <summary>A resource row from XXADS_PLAN_EQUIP_SET.</summary>
public record EquipmentSetResource
{
    public decimal EsId { get; init; }
    public string? EquipmentSet { get; init; }
    public string? Resource1 { get; init; }
}

public record AddResourceInput
{
    public string EquipmentSet { get; init; } = string.Empty;
    public string Resource1 { get; init; } = string.Empty;
}

public record UpdateResourceInput
{
    public string Resource1 { get; init; } = string.Empty;
}

public record CreateEquipmentSetInput
{
    public string EquipmentSet { get; init; } = string.Empty;
}
