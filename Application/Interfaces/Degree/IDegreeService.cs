using u_navigator_backend.Application.DTOs.Degree;

namespace u_navigator_backend.Application.Interfaces.Degree;

public interface IDegreeService
{
    Task<DegreeDto> CreateAsync(CreateDegreeDto dto);
    Task<DegreeDto?> GetByIdAsync(string id);
    Task<DegreeDto?> GetByUniCodeAsync(string uniCode);
    Task<IReadOnlyList<DegreeDto>> GetAllAsync();
    Task<IReadOnlyList<DegreeDto>> GetByFacultyAsync(string facultyId);
    Task<DegreeDto?> UpdateAsync(string id, UpdateDegreeDto dto);
    Task<bool> DeleteAsync(string id);
    
    // Cursor-based pagination by university (tuple return; no extra DTO types)
    Task<(IReadOnlyList<DegreeDto> Items, string? NextCursor)>
        GetByUniversityPagedAsync(string universityId, int limit, string? cursor);
    
    // Interest and Engagement counts
    Task<(long InterestCount, long EngagementCount)> GetActivityCountsAsync(string degreeId, CancellationToken ct = default);
}