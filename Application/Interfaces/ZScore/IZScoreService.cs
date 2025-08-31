using u_navigator_backend.Application.DTOs.ZScore;

namespace u_navigator_backend.Application.Interfaces.ZScore;

public interface IZScoreService
{
    Task<ZScoreDto> CreateAsync(CreateZScoreDto dto);
    Task<ZScoreDto?> GetByIdAsync(string id);
    Task<IReadOnlyList<ZScoreDto>> GetAllAsync(
        string? districtMetaCode = null,
        string? degreeUniCode = null,
        int? year = null,
        int skip = 0,
        int limit = 100);
    
    Task<IReadOnlyList<ZScoreDto>> GetByDegreeIdAsync(string degreeId, int skip = 0, int limit = 100);

    Task<bool> UpdateAsync(string id, UpdateZScoreDto dto);
    Task<bool> DeleteAsync(string id);
}