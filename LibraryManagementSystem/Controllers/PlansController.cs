using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.DTOs.Plan;

namespace LibraryManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Get(CancellationToken ct = default)
    {
        var plans = await _planService.GetAllPlansAsync(ct);
        return Ok(plans);
    }

    [HttpGet]
    [Route("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Plan>> GetById(int id, CancellationToken ct = default)
    {
        var plan = await _planService.GetPlanByIdAsync(id, ct);
        if (plan == null)
        {
            return NotFound();
        }
        return Ok(plan);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<PlanDto>> Create(PlanDto planDto, CancellationToken ct = default)
    {
        var createdPlan = await _planService.CreatePlanAsync(planDto, ct);
        return CreatedAtAction(nameof(GetById), new
        {
            id = createdPlan.Id,
            adminId = createdPlan.AdminId,
            admin = createdPlan.Admin,
            planDto
        });
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Update(int id, PlanDto planDto, CancellationToken ct = default)
    {
        var updated = await _planService.UpdatePlanAsync(id, planDto, ct);
        if (!updated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _planService.DeletePlanAsync(id, ct);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}
