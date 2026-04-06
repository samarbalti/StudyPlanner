using StudyPlanner.API.DTOs.Task;

namespace StudyPlanner.API.Services;

public interface ITaskService
{
    Task<List<TaskDto>> GetAllAsync(int userId, string? status, int? subjectId);
    Task<TaskDto?> GetByIdAsync(int userId, int id);
    Task<TaskDto> CreateAsync(int userId, CreateTaskDto dto);
    Task<TaskDto?> UpdateAsync(int userId, int id, CreateTaskDto dto);
    Task<bool> DeleteAsync(int userId, int id);
}