using u_navigator_backend.Application.DTOs.District;

namespace u_navigator_backend.Application.Interfaces.District;

public interface IDistrictService
{
    Task<DistrictDto> CreateAsync(CreateDistrictDto dto);

    Task<DistrictDto?> GetByIdAsync(string id);
    Task<DistrictDto?> GetByMetaCodeAsync(string metaCode);

    Task<IReadOnlyList<DistrictDto>> GetAllAsync(int skip = 0, int limit = 100);
    
    Task<BulkCreateDistrictResultDto> BulkCreateAsync(IEnumerable<CreateDistrictDto> items);
}