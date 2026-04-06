namespace StudyPlanner.API.Models;

public class Exam
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Duration { get; set; } = "2h";
    public string? Room { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
}