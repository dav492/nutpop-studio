using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutPopStudio.Api.Dtos;
using NutPopStudio.Api.Services;

namespace NutPopStudio.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MealPlansController : ControllerBase
{
    private readonly MealPlanService _mealPlanService;

    public MealPlansController(MealPlanService mealPlanService)
    {
        _mealPlanService = mealPlanService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MealPlanDto>>> GetMealPlans()
    {
        var mealPlans = await _mealPlanService.GetAllAsync();

        return Ok(mealPlans);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MealPlanDto>> GetMealPlanById(int id)
    {
        var mealPlan = await _mealPlanService.GetByIdAsync(id);

        if (mealPlan == null)
            return NotFound();

        return Ok(mealPlan);
    }

    [HttpPost]
    public async Task<ActionResult<MealPlanDto>>
        CreateMealPlan(CreateMealPlanDto dto)
    {
        var created = await _mealPlanService.CreateAsync(dto);

        if (created == null)
            return BadRequest("Patient not found.");

        return CreatedAtAction(
            nameof(GetMealPlanById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMealPlan(int id, UpdateMealPlanDto dto)
    {
        var updated = await _mealPlanService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMealPlan(int id)
    {
        var deleted = await _mealPlanService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpGet("/api/patients/{patientId}/mealplans")]
    public async Task<ActionResult<IEnumerable<MealPlanDto>>> GetPatientMealPlans(int patientId)
    {
        var mealPlans = await _mealPlanService.GetPatientMealPlansAsync(patientId);

        return Ok(mealPlans);
    }

    [HttpGet("/api/patients/{patientId}/active-mealplan")]
    public async Task<ActionResult<MealPlanDto>> GetActiveMealPlan(int patientId)
    {
        var mealPlan = await _mealPlanService.GetActiveMealPlanAsync(patientId);

        if (mealPlan == null)
            return NotFound();

        return Ok(mealPlan);
    }

    [HttpPut("{id}/activate")]
    public async Task<IActionResult> ActivateMealPlan(int id)
    {
        var activated =
            await _mealPlanService
                .ActivateAsync(id);

        if (!activated)
            return NotFound();

        return NoContent();
    }
}