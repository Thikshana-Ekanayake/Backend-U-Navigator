using u_navigator_backend.Application.DTOs.Student;

namespace u_navigator_backend.Application.Interfaces.Student;

public interface IStudentService
{
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<StudentDto?> GetByIdAsync(string id);
    Task<List<StudentDto>> GetAllAsync();
    Task<bool> UpdateAsync(string id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(string id);
}