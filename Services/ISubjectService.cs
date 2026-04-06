using StudyPlanner.API.DTOs.Subject;

namespace StudyPlanner.API.Services;

public interface ISubjectService
{
    Task<List<SubjectDto>> GetAllAsync(int userId);
    Task<SubjectDto?> GetByIdAsync(int userId, int id);
    Task<SubjectDto> CreateAsync(int userId, CreateSubjectDto dto);
    Task<SubjectDto?> UpdateAsync(int userId, int id, CreateSubjectDto dto);
    Task<bool> DeleteAsync(int userId, int id);
}