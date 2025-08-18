using u_navigator_backend.Application.DTOs.Subject;

namespace u_navigator_backend.Application.Interfaces.Subject;

public interface ISubjectService
{
    Task<SubjectDto> CreateAsync(CreateSubjectDto dto);
    Task<SubjectDto?> GetByIdAsync(string id);
    Task<SubjectDto?> GetByMetaCodeAsync(string metaCode);
    Task<IReadOnlyList<SubjectDto>> GetAllAsync(int skip = 0, int limit = 100);
    Task<SubjectDto?> UpdateAsync(string id, UpdateSubjectDto dto);
    Task<bool> DeleteAsync(string id);
}