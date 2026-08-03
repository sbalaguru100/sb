namespace Ads.Planning.Api.Models;

/// <summary>Editable fields for XXADS_PLAN_EQUIP_MASTER (create / update body).</summary>
public record EquipmentMasterInput
{
    public string? EquipmentSet { get; init; }
    public string? EquipmentStatus { get; init; }
    public string? Equipment { get; init; }        // Head Equipment
    public string? Equipment2 { get; init; }       // Mold Equipment
    public string? Other1 { get; init; }
    public string? Other2 { get; init; }
    public string? Other3 { get; init; }
    public string? Other4 { get; init; }
    public string? Notes { get; init; }
    public string? MaintenanceOrg { get; init; }
    public DateTime? MaintenanceStartDate { get; init; }
    public DateTime? MaintenanceEndDate { get; init; }
}
