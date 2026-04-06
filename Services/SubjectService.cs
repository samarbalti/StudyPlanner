using Microsoft.EntityFrameworkCore;
using StudyPlanner.API.Data;
using StudyPlanner.API.DTOs.Subject;
using StudyPlanner.API.Models;

namespace StudyPlanner.API.Services;

public class SubjectService : ISubjectService
{
    private readonly AppDbContext _db;

    public SubjectService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SubjectDto>> GetAllAsync(int userId)
    {
        return await _db.Subjects
            .Where(s => s.UserId == userId)
            .Select(s => new SubjectDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Color = s.Color,
                CreatedAt = s.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<SubjectDto?> GetByIdAsync(int userId, int id)
    {
        var subject = await _db.Subjects
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (subject == null) return null;

        return new SubjectDto
        {
            Id = subject.Id,
            Name = subject.Name,
            Description = subject.Description,
            Color = subject.Color,
            CreatedAt = subject.CreatedAt
        };
    }

    public async Task<SubjectDto> CreateAsync(int userId, CreateSubjectDto dto)
    {
        var subject = new Subject
        {
            Name = dto.Name,
            Description = dto.Description,
            Color = dto.Color,
            UserId = userId
        };

        _db.Subjects.Add(subject);
        await _db.SaveChangesAsync();

        return new SubjectDto
        {
            Id = subject.Id,
            Name = subject.Name,
            Description = subject.Description,
            Color = subject.Color,
            CreatedAt = subject.CreatedAt
        };
    }

    public async Task<SubjectDto?> UpdateAsync(int userId, int id, CreateSubjectDto dto)
    {
        var subject = await _db.Subjects
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (subject == null) return null;

        subject.Name = dto.Name;
        subject.Description = dto.Description;
        subject.Color = dto.Color;

        await _db.SaveChangesAsync();

        return new SubjectDto
        {
            Id = subject.Id,
            Name = subject.Name,
            Description = subject.Description,
            Color = subject.Color,
            CreatedAt = subject.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        var subject = await _db.Subjects
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (subject == null) return false;

        _db.Subjects.Remove(subject);
        await _db.SaveChangesAsync();
        return true;
    }
}