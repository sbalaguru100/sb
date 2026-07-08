using System.ComponentModel.DataAnnotations;

namespace MyPlanningWebAppl_30JUN.Models;

public class EquipmentMasterInputModel
{
    public long? Id { get; set; }

    [Display(Name = "Equipment Set")]
    [Required]
    [StringLength(100)]
    public string EquipmentSet { get; set; } = string.Empty;

    [Display(Name = "Equipment Status")]
    [StringLength(50)]
    public string? EquipmentStatus { get; set; }

    [Display(Name = "Head Equipment")]
    [StringLength(100)]
    public string? Equipment { get; set; }

    [Display(Name = "Mold Equipment")]
    [StringLength(100)]
    public string? Equipment2 { get; set; }

    [Display(Name = "Other 1")]
    [StringLength(200)]
    public string? Other1 { get; set; }

    [Display(Name = "Other 2")]
    [StringLength(200)]
    public string? Other2 { get; set; }

    [Display(Name = "Other 3")]
    [StringLength(200)]
    public string? Other3 { get; set; }

    [Display(Name = "Other 4")]
    [StringLength(200)]
    public string? Other4 { get; set; }

    [Display(Name = "Notes")]
    [StringLength(1000)]
    public string? Notes { get; set; }

    [Display(Name = "Maintenance Org")]
    [StringLength(100)]
    public string? MaintenanceOrg { get; set; }

    [Display(Name = "Maintenance Start Date")]
    [DataType(DataType.Date)]
    public DateTime? MaintenanceStartDate { get; set; }

    [Display(Name = "Maintenance End Date")]
    [DataType(DataType.Date)]
    public DateTime? MaintenanceEndDate { get; set; }
}
