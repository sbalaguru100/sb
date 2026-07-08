namespace MyPlanningWebAppl_30JUN.Models;

public class EquipmentSetDefinitionPageViewModel
{
    public EquipmentSetSearchCriteria Search { get; set; } = new();
    public IReadOnlyList<EquipmentSetDefinitionRow> Rows { get; set; } = Array.Empty<EquipmentSetDefinitionRow>();
    public IReadOnlyList<string> PlantLov { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> DepartmentClassLov { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> ResourceLov { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> EquipmentSetLov { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> HeadEquipmentLov { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> MoldEquipmentLov { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> EquipmentStatusLov { get; set; } = Array.Empty<string>();
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public bool IsLoaded { get; set; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
