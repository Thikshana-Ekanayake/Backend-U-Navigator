using u_navigator_backend.Application.DTOs.Engagement;

namespace u_navigator_backend.Application.Interfaces.Engagement;

public interface IEngagementService
{
    Task<EngagementDto> CreateAsync(CreateEngagementDto dto);
    Task<List<EngagementDto>> GetAllAsync();
}