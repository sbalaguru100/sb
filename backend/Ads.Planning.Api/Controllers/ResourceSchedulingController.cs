using Ads.Planning.Api.Data;
using Ads.Planning.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ads.Planning.Api.Controllers;

[ApiController]
[Route("api/resource-scheduling")]
public class ResourceSchedulingController : ControllerBase
{
    private readonly ResourceSchedulingRepository _repository;

    public ResourceSchedulingController(ResourceSchedulingRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ResourceScheduleRow>>> Search(
        [FromQuery] string? region,
        [FromQuery] string? departmentClass,
        [FromQuery] string? resource,
        [FromQuery] string? org,
        [FromQuery] string? equipmentSet,
        CancellationToken cancellationToken = default)
    {
        var filters = new ResourceScheduleSearchFilters
        {
            Region = NormalizeFilter(region),
            DepartmentClass = NormalizeFilter(departmentClass),
            Resource = NormalizeFilter(resource),
            Org = NormalizeFilter(org),
            EquipmentSet = NormalizeFilter(equipmentSet),
        };

        var result = await _repository.SearchAsync(filters, cancellationToken);
        return Ok(result);
    }

    private static string? NormalizeFilter(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = value.Trim();
        return string.Equals(normalized, "all", StringComparison.OrdinalIgnoreCase)
            ? null
            : normalized;
    }

    [HttpGet("lovs/regions")]
    public async Task<ActionResult<IReadOnlyList<string>>> Regions(CancellationToken ct) =>
        Ok(await _repository.GetRegionsAsync(ct));

    [HttpGet("lovs/department-classes")]
    public async Task<ActionResult<IReadOnlyList<string>>> DepartmentClasses(CancellationToken ct) =>
        Ok(await _repository.GetDepartmentClassesAsync(ct));

    [HttpGet("lovs/resources")]
    public async Task<ActionResult<IReadOnlyList<string>>> Resources(CancellationToken ct) =>
        Ok(await _repository.GetResourcesAsync(ct));

    [HttpGet("lovs/orgs")]
    public async Task<ActionResult<IReadOnlyList<string>>> Orgs(CancellationToken ct) =>
        Ok(await _repository.GetOrgsAsync(ct));

    [HttpGet("lovs/equipment-sets")]
    public async Task<ActionResult<IReadOnlyList<string>>> EquipmentSets(CancellationToken ct) =>
        Ok(await _repository.GetEquipmentSetsAsync(ct));

    [HttpPut("{toolSchedId:decimal}/dates")]
    public async Task<IActionResult> UpdateDates(
        decimal toolSchedId,
        [FromBody] UpdateToolScheduleDatesInput input,
        CancellationToken cancellationToken)
    {
        var updated = await _repository.UpdateDatesAsync(toolSchedId, input, cancellationToken);
        return updated ? NoContent() : NotFound();
    }
}
