namespace Ads.Planning.Api.Models;

/// <summary>A row from XXADS_PLAN_EQUIP_MASTER_V (list / search result).</summary>
public record EquipmentSetRow
{
    public decimal EmId { get; init; }
    public string? Plant { get; init; }
    public string? ProductLine { get; init; }
    public string? DepartmentClass { get; init; }
    public string? Resource1 { get; init; }
    public string? Equipment { get; init; }
    public string? EquipmentSet { get; init; }
    public string? EquipmentStatus { get; init; }
    public DateTime? ExpectedReturnDate { get; init; }
    public string? Notes { get; init; }
    public string? Equipment2 { get; init; }
    public string? Other1 { get; init; }
    public string? Other2 { get; init; }
    public string? Other3 { get; init; }
    public string? Other4 { get; init; }
    public DateTime? MaintenanceStartDate { get; init; }
    public DateTime? MaintenanceEndDate { get; init; }
    public string? MaintenanceOrg { get; init; }
}
