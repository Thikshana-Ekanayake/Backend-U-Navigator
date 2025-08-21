using u_navigator_backend.Application.DTOs.Engagement;
using u_navigator_backend.Application.Interfaces.Engagement;
using u_navigator_backend.Domain.Models.Engagement;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Engagement;

namespace u_navigator_backend.Application.Services;

public class EngagementService : IEngagementService
{
    private readonly IEngagementRepository _repo;

    public EngagementService(IEngagementRepository repo) => _repo = repo;

    public async Task<EngagementDto> CreateAsync(CreateEngagementDto dto)
    {
        var entity = new Engagement
        {
            DegreeId = dto.DegreeId,
            UndergraduateId = dto.UndergraduateId
        };

        var id = await _repo.CreateAsync(entity);

        // return full item
        return new EngagementDto
        {
            Id = id,
            DegreeId = entity.DegreeId,
            UndergraduateId = entity.UndergraduateId,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public async Task<List<EngagementDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(e => new EngagementDto
        {
            Id = e.Id,
            DegreeId = e.DegreeId,
            UndergraduateId = e.UndergraduateId,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        }).ToList();
    }
}