namespace StudyPlanner.API.DTOs.AI;

public class PlanningRequestDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<int>? SubjectIds { get; set; }
    public int? DailyStudyHours { get; set; }
}