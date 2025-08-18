using u_navigator_backend.Application.DTOs.Stream;

namespace u_navigator_backend.Application.Interfaces.Stream;

public interface IStreamsService
{
    Task<StreamsDto> CreateAsync(CreateStreamsDto dto);
    Task<StreamsDto?> GetByIdAsync(string id);
    Task<StreamsDto?> GetByMetaCodeAsync(string metaCode);
    Task<IReadOnlyList<StreamsDto>> GetAllAsync(int skip = 0, int limit = 100);
    Task<StreamsDto?> UpdateAsync(string id, UpdateStreamsDto dto);
    Task<bool> DeleteAsync(string id);
}