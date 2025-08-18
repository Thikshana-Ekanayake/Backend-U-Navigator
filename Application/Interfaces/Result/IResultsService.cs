using u_navigator_backend.Application.DTOs.Result;

namespace u_navigator_backend.Application.Interfaces.Result;

public interface IResultsService
{
    Task<ResultsDto> CreateAsync(CreateResultsDto dto);
    Task<ResultsDto?> GetByIdAsync(string id);
    Task<ResultsDto?> GetByMetaCodeAsync(string metaCode);
    Task<IReadOnlyList<ResultsDto>> GetAllAsync(int skip = 0, int limit = 100);
    Task<ResultsDto?> UpdateAsync(string id, UpdateResultsDto dto);
    Task<bool> DeleteAsync(string id);
}