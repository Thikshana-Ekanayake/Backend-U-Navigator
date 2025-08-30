using u_navigator_backend.Application.DTOs.Criteria;

namespace u_navigator_backend.Application.Interfaces.Criteria;

public interface ICriteriaService
{
    Task<CriteriaDto> CreateAsync(CreateCriteriaDto dto);
    Task<CriteriaDto?> GetByIdAsync(string id);
    Task<IReadOnlyList<CriteriaDto>> GetAllAsync(int skip = 0, int limit = 100);
    Task<CriteriaDto?> UpdateAsync(string id, UpdateCriteriaDto dto);
    Task<bool> DeleteAsync(string id);

    // Queries
    Task<IReadOnlyList<CriteriaDto>> GetByDegreeUniCodeAsync(string degreeUniCode, int skip = 0, int limit = 100); 
    Task<IReadOnlyList<CriteriaDto>> GetBySubjectMetaAsync(string subjectMetaCode, int skip = 0, int limit = 100);
    Task<IReadOnlyList<CriteriaDto>> GetByDegreeIdAsync(string degreeId, int skip = 0, int limit = 100);
}