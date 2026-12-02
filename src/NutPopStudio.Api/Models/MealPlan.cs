using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NutPopStudio.Api.Models;

public class MealPlan
{
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }

    [JsonIgnore]
    public Patient? Patient { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}