using Microsoft.EntityFrameworkCore;
using StudyPlanner.API.Data;
using StudyPlanner.API.DTOs.Task;
using StudyPlanner.API.Models;

namespace StudyPlanner.API.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TaskDto>> GetAllAsync(int userId, string? status, int? subjectId)
    {
        var query = _db.Tasks
            .Include(t => t.Subject)
            .Where(t => t.UserId == userId);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (subjectId.HasValue)
            query = query.Where(t => t.SubjectId == subjectId);

        return await query
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                Status = t.Status,
                SubjectId = t.SubjectId,
                SubjectName = t.Subject != null ? t.Subject.Name : null,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<TaskDto?> GetByIdAsync(int userId, int id)
    {
        var task = await _db.Tasks
            .Include(t => t.Subject)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null) return null;

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            SubjectId = task.SubjectId,
            SubjectName = task.Subject?.Name,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task<TaskDto> CreateAsync(int userId, CreateTaskDto dto)
    {
        var task = new StudyTask
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            Status = dto.Status,
            SubjectId = dto.SubjectId,
            UserId = userId
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        var subject = task.SubjectId.HasValue
            ? await _db.Subjects.FindAsync(task.SubjectId)
            : null;

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            SubjectId = task.SubjectId,
            SubjectName = subject?.Name,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task<TaskDto?> UpdateAsync(int userId, int id, CreateTaskDto dto)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null) return null;

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.DueDate = dto.DueDate;
        task.Status = dto.Status;
        task.SubjectId = dto.SubjectId;

        await _db.SaveChangesAsync();

        var subject = task.SubjectId.HasValue
            ? await _db.Subjects.FindAsync(task.SubjectId)
            : null;

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            SubjectId = task.SubjectId,
            SubjectName = subject?.Name,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null) return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }
}