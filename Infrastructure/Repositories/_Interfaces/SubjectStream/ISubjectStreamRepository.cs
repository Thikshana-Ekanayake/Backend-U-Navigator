namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.SubjectStream;

public interface ISubjectStreamRepository
{
    Task<string> CreateAsync(Domain.Models.SubjectStream.SubjectStream entity);
    Task<Domain.Models.SubjectStream.SubjectStream?> GetByIdAsync(string id);
    Task<List<Domain.Models.SubjectStream.SubjectStream>> GetAllAsync(int skip = 0, int limit = 100);
    Task<bool> UpdateAsync(Domain.Models.SubjectStream.SubjectStream entity);
    Task<bool> DeleteAsync(string id);

    Task<bool> PairExistsAsync(string subjectId, string streamId, string? excludeId = null);
    
    Task<List<string>> GetSubjectIdsByStreamIdAsync(string streamId);
    Task<List<string>> GetStreamIdsBySubjectIdAsync(string subjectId);
    
    //  bulk insert (unordered) and ignore duplicates via unique index
    Task<(int inserted, int failed)> BulkInsertIgnoreDuplicatesAsync(List<Domain.Models.SubjectStream.SubjectStream> entities);
}