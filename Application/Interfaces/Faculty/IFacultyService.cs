using u_navigator_backend.Application.DTOs.Faculty;

namespace u_navigator_backend.Application.Interfaces.Faculty;

public interface IFacultyService
{
    Task<FacultyDto> GetByIdAsync(int id);
    Task<IEnumerable<FacultyDto>> GetByUniversityAsync(int universityId);
    Task<FacultyDto> CreateAsync(CreateFacultyDto dto);
    Task<bool> UpdateAsync(int id, UpdateFacultyDto dto);
    Task<bool> DeleteAsync(int id);
}