using StudyPlanner.API.DTOs.AI;

namespace StudyPlanner.API.Services;

public class AIService : IAIService
{
    public async Task<string> ChatAsync(string message, List<ChatMessageDto>? history)
    {
        // TODO: Intégrer OpenAI/ChatGPT
        return await Task.FromResult($"🤖 Réponse à: {message}");
    }

    public async Task<object> GeneratePlanningAsync(PlanningRequestDto dto)
    {
        // TODO: Logique IA de génération de planning
        return await Task.FromResult(new
        {
            startDate = dto.StartDate,
            endDate = dto.EndDate,
            sessions = new List<object>()
        });
    }
}