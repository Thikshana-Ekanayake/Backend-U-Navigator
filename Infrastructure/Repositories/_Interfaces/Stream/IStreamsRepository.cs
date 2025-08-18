namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Stream;

public interface IStreamsRepository
{
    Task<string> CreateAsync(Domain.Models.Stream.Streams streams);
    Task<Domain.Models.Stream.Streams?> GetByIdAsync(string id);
    Task<Domain.Models.Stream.Streams?> GetByMetaCodeAsync(string metaCode);
    Task<List<Domain.Models.Stream.Streams>> GetAllAsync(int skip = 0, int limit = 100);
    Task<bool> UpdateAsync(Domain.Models.Stream.Streams streams);
    Task<bool> DeleteAsync(string id);

    // helpful utilities
    Task<string?> GetIdByMetaCodeAsync(string metaCode);
    Task<bool> ExistsByMetaCodeAsync(string metaCode);
}