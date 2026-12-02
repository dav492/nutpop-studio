using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutPopStudio.Api.Dtos;
using NutPopStudio.Api.Services;

namespace NutPopStudio.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly AppointmentService _appointmentService;

    public AppointmentsController(AppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments()
    {
        var appointments = await _appointmentService.GetAllAsync();

        return Ok(appointments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentDto>> GetAppointmentById(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);

        if (appointment == null)
            return NotFound();

        return Ok(appointment);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> CreateAppointment(CreateAppointmentDto dto)
    {
        var appointment =
            await _appointmentService
                .CreateAsync(dto);

        if (appointment == null)
            return BadRequest("Patient not found.");

        return CreatedAtAction(
            nameof(GetAppointmentById),
            new { id = appointment.Id },
            appointment);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAppointment(int id, UpdateAppointmentDto dto)
    {
        var updated =
            await _appointmentService
                .UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAppointment(int id)
    {
        var deleted =
            await _appointmentService
                .DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpGet("upcoming")]
    public async Task<ActionResult<IEnumerable<UpcomingAppointmentDto>>> GetUpcomingAppointments()
    {
        var appointments =
            await _appointmentService
                .GetUpcomingAppointmentsAsync();

        return Ok(appointments);
    }
}