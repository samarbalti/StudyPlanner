using System.ComponentModel.DataAnnotations;

namespace StudyPlanner.API.DTOs.Task;

public class CreateTaskDto
{
    [Required(ErrorMessage = "Le titre est requis")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "todo";
    public int? SubjectId { get; set; }
}