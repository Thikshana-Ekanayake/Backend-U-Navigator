using u_navigator_backend.Application.DTOs.Result;
using u_navigator_backend.Application.Interfaces.Result;
using u_navigator_backend.Domain.Models.Result;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Result;

namespace u_navigator_backend.Application.Services;

public class ResultsService : IResultsService
{
    private readonly IResultsRepository _repo;

    public ResultsService(IResultsRepository repo)
    {
        _repo = repo;
    }

    public async Task<ResultsDto> CreateAsync(CreateResultsDto dto)
    {
        var now = DateTime.UtcNow;
        var meta = (dto.MetaCode ?? string.Empty).Trim();
        var name = (dto.Name ?? string.Empty).Trim();

        if (await _repo.ExistsByMetaCodeAsync(meta))
            throw new InvalidOperationException($"Result with MetaCode '{meta}' already exists.");

        var entity = new EResults
        {
            MetaCode = meta,
            Name = name,
            CreatedAt = now,
            UpdatedAt = now
        };

        var id = await _repo.CreateAsync(entity);
        entity.Id = id;
        return Map(entity);
    }

    public async Task<ResultsDto?> GetByIdAsync(string id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : Map(e);
    }

    public async Task<ResultsDto?> GetByMetaCodeAsync(string metaCode)
    {
        var e = await _repo.GetByMetaCodeAsync((metaCode ?? string.Empty).Trim());
        return e is null ? null : Map(e);
    }

    public async Task<IReadOnlyList<ResultsDto>> GetAllAsync(int skip = 0, int limit = 100)
    {
        var list = await _repo.GetAllAsync(skip, Math.Clamp(limit, 1, 500));
        return list.Select(Map).ToList();
    }

    public async Task<ResultsDto?> UpdateAsync(string id, UpdateResultsDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return null;

        var newMeta = (dto.MetaCode ?? string.Empty).Trim();
        var newName = (dto.Name ?? string.Empty).Trim();

        if (!string.Equals(existing.MetaCode, newMeta, StringComparison.OrdinalIgnoreCase))
        {
            if (await _repo.ExistsByMetaCodeAsync(newMeta))
                throw new InvalidOperationException($"Result with MetaCode '{newMeta}' already exists.");
        }

        existing.MetaCode = newMeta;
        existing.Name = newName;
        existing.UpdatedAt = DateTime.UtcNow;

        var ok = await _repo.UpdateAsync(existing);
        return ok ? Map(existing) : null;
    }

    public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);

    private static ResultsDto Map(EResults e) => new ResultsDto
    {
        Id = e.Id,
        MetaCode = e.MetaCode,
        Name = e.Name,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}