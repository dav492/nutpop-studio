using Microsoft.EntityFrameworkCore;
using NutPopStudio.Api.Data;
using NutPopStudio.Api.Dtos;
using NutPopStudio.Api.Models;

namespace NutPopStudio.Api.Services;

public class AppointmentService
{
    private readonly AppDbContext _context;

    public AppointmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AppointmentDto>> GetAllAsync()
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .OrderBy(a => a.AppointmentDate)
            .Select(a => ToDto(a))
            .ToListAsync();
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Where(a => a.Id == id)
            .Select(a => ToDto(a))           
            .FirstOrDefaultAsync();
    }

    public async Task<AppointmentDto?> CreateAsync(CreateAppointmentDto dto)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(
                p => p.Id == dto.PatientId);

        if (patient == null)
            return null;

        var appointment = new Appointment
        {
            PatientId = dto.PatientId,
            AppointmentDate = dto.AppointmentDate,
            Notes = dto.Notes,
            Status = AppointmentStatus.Scheduled
        };

        _context.Appointments.Add(appointment);

        await _context.SaveChangesAsync();

        return ToDto(appointment);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateAppointmentDto dto)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null)
            return false;

        appointment.AppointmentDate = dto.AppointmentDate;
        appointment.Status = dto.Status;
        appointment.Notes = dto.Notes;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null)
            return false;

        _context.Appointments.Remove(appointment);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<UpcomingAppointmentDto>> GetUpcomingAppointmentsAsync()
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Where(a => a.AppointmentDate >= DateTime.Now)
            .OrderBy(a => a.AppointmentDate)
            .Select(a => new UpcomingAppointmentDto
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName =
                    $"{a.Patient!.Name} {a.Patient.Surname}",
                AppointmentDate = a.AppointmentDate,
                Notes = a.Notes
            })
            .ToListAsync();
    }

    private static AppointmentDto ToDto(Appointment appointment)
    {
        return new AppointmentDto
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            PatientName =
                $"{appointment.Patient!.Name} {appointment.Patient.Surname}",
            AppointmentDate = appointment.AppointmentDate,
            Status = appointment.Status,
            Notes = appointment.Notes
        };
    }
}