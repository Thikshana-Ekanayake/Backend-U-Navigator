using u_navigator_backend.Application.DTOs.Subject;

namespace u_navigator_backend.Application.Interfaces.Subject;

public interface ISubjectService
{
    Task<List<SubjectDto>> GetAllAsync();
    Task<SubjectDto> GetByIdAsync(string id);
    Task<SubjectDto> CreateAsync(CreateSubjectDto dto);
    Task<bool> UpdateAsync(string id, UpdateSubjectDto dto);
    Task<bool> DeleteAsync(string id);
}