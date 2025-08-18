namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Criteria;

public interface ICriteriaRepository
{
    Task<string> CreateAsync(Domain.Models.Criteria.Criteria entity);
    Task<Domain.Models.Criteria.Criteria?> GetByIdAsync(string id);
    Task<List<Domain.Models.Criteria.Criteria>> GetAllAsync(int skip = 0, int limit = 100);
    Task<bool> UpdateAsync(Domain.Models.Criteria.Criteria entity);
    Task<bool> DeleteAsync(string id);

    // Uniqueness helper (no year)
    Task<bool> ExistsAsync(string subjectId, string degreeId, string resultId, string? excludeId = null);

 
    Task<List<Domain.Models.Criteria.Criteria>> GetByDegreeIdAsync(string degreeId, int skip = 0, int limit = 100);
    Task<List<Domain.Models.Criteria.Criteria>> GetBySubjectIdAsync(string subjectId, int skip = 0, int limit = 100);
}