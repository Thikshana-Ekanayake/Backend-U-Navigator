using u_navigator_backend.Application.DTOs.Degree;

namespace u_navigator_backend.Application.Interfaces.Degree;

public interface IDegreeService
{
    Task<DegreeDto> GetByIdAsync(string id);   // <-- add/keep this

    Task<List<DegreeDto>> GetAllAsync();
    Task<List<DegreeDto>> GetByFacultyAsync(string facultyId);
    Task<List<DegreeDto>> GetByUniversityAsync(string universityId);
    Task<DegreeDto> CreateAsync(CreateDegreeDto dto);
    Task<bool> UpdateAsync(string id, UpdateDegreeDto dto);
    Task<bool> DeleteAsync(string id);
}