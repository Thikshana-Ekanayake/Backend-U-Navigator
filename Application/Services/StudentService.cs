using u_navigator_backend.Application.DTOs.Student;
using u_navigator_backend.Application.Interfaces.Student;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Student;

namespace u_navigator_backend.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;

    public StudentService(IStudentRepository repo)
    {
        _repo = repo;
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var entity = new Student
        {
            UserId = dto.UserId,
            StreamId = dto.StreamId,
            DistrictId = dto.DistrictId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repo.CreateAsync(entity);
        return Map(created);
    }

    public async Task<StudentDto?> GetByIdAsync(string id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity is null ? null : Map(entity);
    }

    public async Task<List<StudentDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(Map).ToList();
    }

    public async Task<bool> UpdateAsync(string id, UpdateStudentDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return false;

        entity.StreamId = dto.StreamId;
        entity.DistrictId = dto.DistrictId;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(id, entity);
        return true;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;
        await _repo.DeleteAsync(id);
        return true;
    }

    private static StudentDto Map(Student s) => new()
    {
        Id = s.Id,
        UserId = s.UserId,
        StreamId = s.StreamId,
        DistrictId = s.DistrictId,
        CreatedAt = s.CreatedAt,
        UpdatedAt = s.UpdatedAt
    };
}