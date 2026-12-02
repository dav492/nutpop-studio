using System.ComponentModel.DataAnnotations;

namespace NutPopStudio.Api.Dtos;

public class UpdateMealPlanDto
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}