using u_navigator_backend.Application.DTOs.Faculty;

namespace u_navigator_backend.Application.Interfaces.Faculty;

public interface IFacultyService
{
    Task<FacultyDto> GetByIdAsync(string id);
    Task<List<FacultyDto>> GetByUniversityAsync(string universityId);
    Task<FacultyDto> CreateAsync(CreateFacultyDto dto);
    Task<bool> UpdateAsync(string id, UpdateFacultyDto dto);
    Task<bool> DeleteAsync(string id);
}