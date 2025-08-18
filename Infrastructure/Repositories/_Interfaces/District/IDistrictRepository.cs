namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.District;

public interface IDistrictRepository
{
    Task<string> CreateAsync(Domain.Models.District.District entity);

    Task<Domain.Models.District.District?> GetByIdAsync(string id);
    Task<Domain.Models.District.District?> GetByMetaCodeAsync(string metaCode);

    Task<List<Domain.Models.District.District>> GetAllAsync(int skip = 0, int limit = 100);

    Task<bool> ExistsByMetaCodeAsync(string metaCode);
    Task<string?> GetIdByMetaCodeAsync(string metaCode);
    
    Task<(int inserted, int failed)> BulkInsertIgnoreDuplicatesAsync(List<Domain.Models.District.District> entities);
}