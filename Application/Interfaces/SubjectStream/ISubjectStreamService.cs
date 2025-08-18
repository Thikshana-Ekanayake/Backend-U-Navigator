using u_navigator_backend.Application.DTOs.SubjectStream;

namespace u_navigator_backend.Application.Interfaces.SubjectStream;

public interface ISubjectStreamService
{
    // CRUD
    Task<SubjectStreamDto> CreateAsync(CreateSubjectStreamDto dto);
    Task<SubjectStreamDto?> GetByIdAsync(string id);
    Task<IReadOnlyList<SubjectStreamDto>> GetAllAsync(int skip = 0, int limit = 100);
    Task<SubjectStreamDto?> UpdateAsync(string id, UpdateSubjectStreamDto dto);
    Task<bool> DeleteAsync(string id);

    // Extra queries
    Task<IReadOnlyList<SubjectBriefDto>> GetSubjectsByStreamMetaAsync(string streamMetaCode);
    Task<IReadOnlyList<StreamBriefDto>> GetStreamsBySubjectMetaAsync(string subjectMetaCode);
    
    Task<BulkCreateSubjectStreamResultDto> BulkCreateAsync(BulkCreateSubjectStreamDto dto);
}