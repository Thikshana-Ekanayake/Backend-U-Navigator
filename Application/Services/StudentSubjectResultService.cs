using u_navigator_backend.Application.DTOs.StudentSubjectResult;
using u_navigator_backend.Application.Interfaces.StudentSubjectResult;
using u_navigator_backend.Domain.Models.StudentSubjectResult;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.StudentSubjectResult;

namespace u_navigator_backend.Application.Services;

public class StudentSubjectResultService : IStudentSubjectResultService
{
    private readonly IStudentSubjectResultRepository _repo;

    public StudentSubjectResultService(IStudentSubjectResultRepository repo) => _repo = repo;


    public async Task<StudentSubjectResultDto> CreateAsync(CreateStudentSubjectResultDto dto)
    {
        var entity = new StudentSubjectResult
        {
            StudentId = dto.StudentId,
            SubjectId = dto.SubjectId,
            ResultId = dto.ResultId
        };

        
        var newId = await _repo.CreateAsync(entity);
        
        var saved = await _repo.GetByIdAsync(newId)
                    ?? throw new InvalidOperationException("Failed to load created StudentSubjectResult.");

        return ToDto(saved);
    }
    
    public async Task<List<StudentSubjectResultDto>> GetByStudentIdAsync(string studentId)
    {
        var results = await _repo.GetByStudentIdAsync(studentId);
        return results.Select(ToDto).ToList();
    }

    public async Task<bool> UpdateAsync(string id, UpdateStudentSubjectResultDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;

        if (!string.IsNullOrWhiteSpace(dto.StudentId)) existing.StudentId = dto.StudentId;
        if (!string.IsNullOrWhiteSpace(dto.SubjectId)) existing.SubjectId = dto.SubjectId;
        if (!string.IsNullOrWhiteSpace(dto.ResultId)) existing.ResultId = dto.ResultId;

        return await _repo.UpdateAsync(id, existing);
    }

    public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);

    public async Task<StudentSubjectResultDto?> GetByIdAsync(string id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : ToDto(e);
    }

    private static StudentSubjectResultDto ToDto(StudentSubjectResult e) => new()
    {
        Id = e.Id,
        StudentId = e.StudentId,
        SubjectId = e.SubjectId,
        ResultId = e.ResultId,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}