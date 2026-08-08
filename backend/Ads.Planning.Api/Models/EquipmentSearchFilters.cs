namespace Ads.Planning.Api.Models;

/// <summary>Search filters for XXADS_PLAN_EQUIP_MASTER_V. All optional; empty values are ignored.</summary>
public record EquipmentSearchFilters
{
    public string? Plant { get; init; }
    public string? EquipmentSet { get; init; }
    public string? DepartmentClass { get; init; }
    public string? Resource { get; init; }         // RESOURCE1
    public string? HeadEquipment { get; init; }    // EQUIPMENT
    public string? MoldEquipment { get; init; }    // EQUIPMENT2
    public string? EquipmentStatus { get; init; }
}
