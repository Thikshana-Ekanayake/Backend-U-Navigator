using u_navigator_backend.Application.DTOs.StudentSubjectResult;
using u_navigator_backend.Application.Interfaces.StudentSubjectResult;
using u_navigator_backend.Domain.Models.StudentSubjectResult;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.StudentSubjectResult;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Result;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;
using u_navigator_backend.Infrastructure.Repositories.Result;

namespace u_navigator_backend.Application.Services;

public class StudentSubjectResultService : IStudentSubjectResultService
{
    private readonly IStudentSubjectResultRepository _repo;
    private readonly ISubjectRepository _subjectRepo;
    private readonly IResultsRepository _resultRepo;

    public StudentSubjectResultService(
        IStudentSubjectResultRepository repo,
        ISubjectRepository subjectRepo,
        IResultsRepository resultRepo)
    {
        _repo = repo;
        _subjectRepo = subjectRepo;
        _resultRepo = resultRepo;
    }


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

        // Enrich names for the single item (optional)
        var subjectName = "";
        var subjectType = "";
        var resultName = "";

        if (!string.IsNullOrWhiteSpace(saved.SubjectId))
        {
            var subjects = await _subjectRepo.GetByIdsAsync(new[] { saved.SubjectId });
            subjectName = subjects.FirstOrDefault()?.Name ?? "";
        }
        
        if (!string.IsNullOrWhiteSpace(saved.SubjectId))
        {
            var subjects = await _subjectRepo.GetByIdsAsync(new[] { saved.SubjectId });
            subjectType = subjects.FirstOrDefault()?.SubjectType ?? "";
        }
        
        if (!string.IsNullOrWhiteSpace(saved.ResultId))
        {
            var results = await _resultRepo.GetByIdsAsync(new[] { saved.ResultId });
            resultName = results.FirstOrDefault()?.Name ?? "";
        }

        return new StudentSubjectResultDto
        {
            Id = saved.Id,
            StudentId = saved.StudentId,
            SubjectId = saved.SubjectId,
            SubjectName = subjectName,
            SubjectType = subjectType,
            ResultId = saved.ResultId,
            ResultName = resultName
        };
    }

    public async Task<List<StudentSubjectResultDto>> GetByStudentIdAsync(string studentId)
    {
        var results = await _repo.GetByStudentIdAsync(studentId);

        if (results == null || results.Count == 0)
            return new List<StudentSubjectResultDto>();

        var subjectIds = results.Select(r => r.SubjectId)
                                .Where(id => !string.IsNullOrWhiteSpace(id))
                                .Distinct()
                                .ToList();

        var resultIds = results.Select(r => r.ResultId)
                               .Where(id => !string.IsNullOrWhiteSpace(id))
                               .Distinct()
                               .ToList();

        // Fetch in parallel to avoid N+1
        var subjectsTask = _subjectRepo.GetByIdsAsync(subjectIds);
        var resultTypesTask = _resultRepo.GetByIdsAsync(resultIds);
        await Task.WhenAll(subjectsTask, resultTypesTask);

        var subjectNameById = (await subjectsTask).ToDictionary(s => s.Id, s => s.Name);
        var subjectTypeById = (await subjectsTask).ToDictionary(s => s.Id, s => s.SubjectType);
        var resultNameById = (await resultTypesTask).ToDictionary(r => r.Id, r => r.MetaCode);

        return results.Select(r => new StudentSubjectResultDto
        {
            Id = r.Id,
            StudentId = r.StudentId,

            SubjectId = r.SubjectId,
            SubjectName = subjectNameById.TryGetValue(r.SubjectId, out var sName) ? sName : string.Empty,
            SubjectType = subjectTypeById.TryGetValue(r.SubjectId, out var sType) ? sType : string.Empty,

            ResultId = r.ResultId,
            ResultName = resultNameById.TryGetValue(r.ResultId, out var rMetaCode) ? rMetaCode : string.Empty
        }).ToList();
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