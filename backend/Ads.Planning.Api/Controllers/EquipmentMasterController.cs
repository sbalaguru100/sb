using Ads.Planning.Api.Data;
using Ads.Planning.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ads.Planning.Api.Controllers;

[ApiController]
[Route("api/equipment-master")]
public class EquipmentMasterController : ControllerBase
{
    private readonly EquipmentRepository _repository;

    public EquipmentMasterController(EquipmentRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Create a new XXADS_PLAN_EQUIP_MASTER record (EM_ID from sequence).</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] EquipmentMasterInput input, CancellationToken cancellationToken)
    {
        var emId = await _repository.CreateAsync(input, cancellationToken);
        return Ok(new { emId });
    }

    /// <summary>Update an existing record by primary key.</summary>
    [HttpPut("{emId:long}")]
    public async Task<IActionResult> Update(
        long emId, [FromBody] EquipmentMasterInput input, CancellationToken cancellationToken)
    {
        var updated = await _repository.UpdateAsync(emId, input, cancellationToken);
        return updated ? Ok(new { emId }) : NotFound();
    }
}
