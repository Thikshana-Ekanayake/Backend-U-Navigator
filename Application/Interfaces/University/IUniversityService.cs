
using u_navigator_backend.Domain.Models.University;
using u_navigator_backend.Application.DTOs.University;

namespace u_navigator_backend.Application.Interfaces.University;

public interface IUniversityService
{
    Task<List<Domain.Models.University.University>> GetAllAsync();
    Task<Domain.Models.University.University> GetByIdAsync(string id);
    Task AddAsync(UniversityDto dto);
    Task UpdateAsync(string id, UniversityDto dto);
    Task DeleteAsync(string id);
    Task<List<DegreeWithCountsDto>> GetDegreesByUniversityIdWithCountsAsync(string universityId, CancellationToken ct = default);

    Task<UniversityOverviewDto?> GetOverviewWithDegreeInterestAsync(string universityId, CancellationToken ct = default);
}