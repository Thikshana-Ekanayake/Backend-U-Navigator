namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;

public interface ISubjectRepository
{
    Task<string> CreateAsync(Domain.Models.Subject.Subject subject);
    Task<Domain.Models.Subject.Subject?> GetByIdAsync(string id);
    Task<List<Domain.Models.Subject.Subject?>> GetByIdsAsync(IEnumerable<string> ids);
    Task<Domain.Models.Subject.Subject?> GetByMetaCodeAsync(string metaCode);
    Task<List<Domain.Models.Subject.Subject>> GetAllAsync(int skip = 0, int limit = 100);
    Task<bool> UpdateAsync(Domain.Models.Subject.Subject subject) ;
    Task<bool> DeleteAsync(string id);

    // helpful utilities
    Task<string?> GetIdByMetaCodeAsync(string metaCode);
    Task<bool> ExistsByMetaCodeAsync(string metaCode);
}