using NutPopStudio.Api.Models;

namespace NutPopStudio.Api.Dtos;

public class AppointmentDto
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public DateTime AppointmentDate { get; set; }

    public AppointmentStatus Status { get; set; }

    public string? Notes { get; set; }
}