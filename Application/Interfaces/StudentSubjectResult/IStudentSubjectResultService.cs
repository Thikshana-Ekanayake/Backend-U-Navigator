using u_navigator_backend.Application.DTOs.StudentSubjectResult;

namespace u_navigator_backend.Application.Interfaces.StudentSubjectResult;

public interface IStudentSubjectResultService
{
    Task<StudentSubjectResultDto> CreateAsync(CreateStudentSubjectResultDto dto);
    Task<bool> UpdateAsync(string id, UpdateStudentSubjectResultDto dto);
    Task<bool> DeleteAsync(string id);
    Task<StudentSubjectResultDto?> GetByIdAsync(string id);
    
    Task<List<StudentSubjectResultDto>> GetByStudentIdAsync(string studentId);
}