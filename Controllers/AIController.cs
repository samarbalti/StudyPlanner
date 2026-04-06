using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyPlanner.API.DTOs.AI;
using StudyPlanner.API.Services;

namespace StudyPlanner.API.Controllers;  

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AIController : ControllerBase
{
    private readonly IAIService _ai;

    public AIController(IAIService ai) => _ai = ai;

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequestDto dto)
    {
        var reply = await _ai.ChatAsync(dto.Message, dto.History);
        return Ok(new { reply });
    }

    [HttpPost("generate-planning")]
    public async Task<IActionResult> GeneratePlanning([FromBody] PlanningRequestDto dto)
    {
        var plan = await _ai.GeneratePlanningAsync(dto);
        return Ok(new { plan });
    }
}