namespace StudyPlanner.API.Models;

public class StudyTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "todo"; // todo | in_progress | done
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
}