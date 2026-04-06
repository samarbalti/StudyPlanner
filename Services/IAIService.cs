using StudyPlanner.API.DTOs.AI;

namespace StudyPlanner.API.Services;

public interface IAIService
{
    Task<string> ChatAsync(string message, List<ChatMessageDto>? history);
    Task<object> GeneratePlanningAsync(PlanningRequestDto dto);
}