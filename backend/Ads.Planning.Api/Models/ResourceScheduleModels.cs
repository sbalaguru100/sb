namespace Ads.Planning.Api.Models;

public record ResourceScheduleSearchFilters
{
    public string? Region { get; init; }
    public string? DepartmentClass { get; init; }
    public string? Resource { get; init; }
    public string? Org { get; init; }
    public string? EquipmentSet { get; init; }
}

public record ResourceScheduleRow
{
    public decimal ToolSchedId { get; init; }
    public string? RowIdentifier { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public string? ResourceName { get; init; }
    public string? Uom { get; init; }
    public string? EquipmentSet { get; init; }
    public decimal? DaysRequired { get; init; }
    public decimal? DaysAvailable { get; init; }
    public decimal? Duration { get; init; }
    public decimal? DemandQuantity { get; init; }
    public decimal? SupplyQuantity { get; init; }
    public decimal? UnmentDemand { get; init; }
}

public record UpdateToolScheduleDatesInput
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}
