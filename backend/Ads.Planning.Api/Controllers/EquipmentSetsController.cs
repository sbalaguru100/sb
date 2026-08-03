using Ads.Planning.Api.Data;
using Ads.Planning.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ads.Planning.Api.Controllers;

[ApiController]
[Route("api/equipment-sets")]
public class EquipmentSetsController : ControllerBase
{
    private readonly EquipmentRepository _repository;

    public EquipmentSetsController(EquipmentRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Paged, filtered list from XXADS_PLAN_EQUIP_MASTER_V.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<EquipmentSetRow>>> Search(
        [FromQuery] string? plant,
        [FromQuery] string? equipmentSet,
        [FromQuery] string? departmentClass,
        [FromQuery] string? resource,
        [FromQuery] string? headEquipment,
        [FromQuery] string? moldEquipment,
        [FromQuery] string? equipmentStatus,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        var filters = new EquipmentSearchFilters
        {
            Plant = plant,
            EquipmentSet = equipmentSet,
            DepartmentClass = departmentClass,
            Resource = resource,
            HeadEquipment = headEquipment,
            MoldEquipment = moldEquipment,
            EquipmentStatus = equipmentStatus,
        };

        var result = await _repository.SearchAsync(filters, page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>Single row by primary key (populates the Edit modal).</summary>
    [HttpGet("{emId:long}")]
    public async Task<ActionResult<EquipmentSetRow>> GetById(long emId, CancellationToken cancellationToken)
    {
        var row = await _repository.GetByIdAsync(emId, cancellationToken);
        return row is null ? NotFound() : Ok(row);
    }

    // ---- List of values -----------------------------------------------------------------------

    [HttpGet("lovs/plants")]
    public async Task<ActionResult<IReadOnlyList<string>>> Plants(CancellationToken ct) =>
        Ok(await _repository.GetPlantsAsync(ct));

    [HttpGet("lovs/department-classes")]
    public async Task<ActionResult<IReadOnlyList<string>>> DepartmentClasses(
        [FromQuery] string? plant, CancellationToken ct) =>
        Ok(await _repository.GetDepartmentClassesAsync(plant, ct));

    [HttpGet("lovs/resources")]
    public async Task<ActionResult<IReadOnlyList<string>>> Resources(CancellationToken ct) =>
        Ok(await _repository.GetResourcesAsync(ct));

    [HttpGet("lovs/equipment-sets")]
    public async Task<ActionResult<IReadOnlyList<string>>> EquipmentSets(CancellationToken ct) =>
        Ok(await _repository.GetEquipmentSetsAsync(ct));

    [HttpGet("lovs/head-equipment")]
    public async Task<ActionResult<IReadOnlyList<string>>> HeadEquipment(CancellationToken ct) =>
        Ok(await _repository.GetHeadEquipmentAsync(ct));

    [HttpGet("lovs/mold-equipment")]
    public async Task<ActionResult<IReadOnlyList<string>>> MoldEquipment(CancellationToken ct) =>
        Ok(await _repository.GetMoldEquipmentAsync(ct));
}
