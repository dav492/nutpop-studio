using System.ComponentModel.DataAnnotations;
using NutPopStudio.Api.Models;

namespace NutPopStudio.Api.Dtos;

public class UpdateAppointmentDto
{
    [Required]
    public DateTime AppointmentDate { get; set; }

    [Required]
    public AppointmentStatus Status { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}