using System.ComponentModel.DataAnnotations;

namespace StudyPlanner.API.DTOs.Subject;

public class CreateSubjectDto
{
    [Required(ErrorMessage = "Le nom de la matière est requis")]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public string Color { get; set; } = "#2E75B6";
}