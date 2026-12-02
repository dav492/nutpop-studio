using System.ComponentModel.DataAnnotations;

namespace NutPopStudio.Api.Dtos;

public class CreateAppointmentDto
{
    [Required]
    public int PatientId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}