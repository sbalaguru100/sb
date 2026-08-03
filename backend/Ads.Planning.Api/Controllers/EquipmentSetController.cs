using Ads.Planning.Api.Data;
using Ads.Planning.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ads.Planning.Api.Controllers;

[ApiController]
[Route("api/equipment-set")]
public class EquipmentSetController : ControllerBase
{
    private readonly EquipmentSetRepository _repository;

    public EquipmentSetController(EquipmentSetRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Available ADS Equipment Set list from XXADS_PLAN_EQ_DEPT_RES_V (optional Equipment Set filter).</summary>
    [HttpGet("dept-res")]
    public async Task<ActionResult<IReadOnlyList<EquipmentSetDeptResRow>>> DeptRes(
        [FromQuery] string? equipmentSet, CancellationToken ct) =>
        Ok(await _repository.GetDeptResAsync(equipmentSet, ct));

    [HttpGet("dept-res/lovs/equipment-sets")]
    public async Task<ActionResult<IReadOnlyList<string>>> EquipmentSetLov(CancellationToken ct) =>
        Ok(await _repository.GetEquipmentSetLovAsync(ct));

    /// <summary>Resources currently attached to an Equipment Set (XXADS_PLAN_EQUIP_SET).</summary>
    [HttpGet("resources")]
    public async Task<ActionResult<IReadOnlyList<EquipmentSetResource>>> Resources(
        [FromQuery] string equipmentSet, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(equipmentSet))
        {
            return BadRequest(new { message = "equipmentSet is required." });
        }

        return Ok(await _repository.GetResourcesAsync(equipmentSet, ct));
    }

    /// <summary>New Resource LOV for a set (XXADS_PLAN_EQ_RES_V.RESOURCE_CODE).</summary>
    [HttpGet("resource-lov")]
    public async Task<ActionResult<IReadOnlyList<string>>> ResourceLov(
        [FromQuery] string equipmentSet, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(equipmentSet))
        {
            return BadRequest(new { message = "equipmentSet is required." });
        }

        return Ok(await _repository.GetResourceLovAsync(equipmentSet, ct));
    }

    [HttpPost("resources")]
    public async Task<IActionResult> AddResource(
        [FromBody] AddResourceInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.EquipmentSet) || string.IsNullOrWhiteSpace(input.Resource1))
        {
            return BadRequest(new { message = "equipmentSet and resource1 are required." });
        }

        var esId = await _repository.AddResourceAsync(input, ct);
        return Ok(new { esId });
    }

    [HttpPut("resources/{esId:long}")]
    public async Task<IActionResult> UpdateResource(
        long esId, [FromBody] UpdateResourceInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Resource1))
        {
            return BadRequest(new { message = "resource1 is required." });
        }

        var updated = await _repository.UpdateResourceAsync(esId, input, ct);
        return updated ? Ok(new { esId }) : NotFound();
    }

    [HttpDelete("resources/{esId:long}")]
    public async Task<IActionResult> DeleteResource(long esId, CancellationToken ct)
    {
        var deleted = await _repository.DeleteResourceAsync(esId, ct);
        return deleted ? NoContent() : NotFound();
    }

    /// <summary>Create a new Equipment Set header (RESOURCE1 defaults to placeholder).</summary>
    [HttpPost]
    public async Task<IActionResult> CreateEquipmentSet(
        [FromBody] CreateEquipmentSetInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.EquipmentSet))
        {
            return BadRequest(new { message = "equipmentSet is required." });
        }

        var esId = await _repository.CreateEquipmentSetAsync(input, ct);
        return Ok(new { esId });
    }
}
