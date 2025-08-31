using u_navigator_backend.Domain.Models.Result;

namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Result;

public interface IResultsRepository
{
    Task<string> CreateAsync(EResults entity);
    Task<EResults?> GetByIdAsync(string id);
    Task<List<EResults>> GetByIdsAsync(IEnumerable<string> ids);
    Task<EResults?> GetByMetaCodeAsync(string metaCode);
    Task<List<EResults>> GetAllAsync(int skip = 0, int limit = 100);
    Task<bool> UpdateAsync(EResults entity);
    Task<bool> DeleteAsync(string id);

    Task<string?> GetIdByMetaCodeAsync(string metaCode);
    Task<bool> ExistsByMetaCodeAsync(string metaCode);
}