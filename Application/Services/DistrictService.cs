using u_navigator_backend.Application.DTOs.District;
using u_navigator_backend.Application.Interfaces.District;
using u_navigator_backend.Domain.Models.District;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.District;

namespace u_navigator_backend.Application.Services;

public class DistrictService : IDistrictService
{
    private readonly IDistrictRepository _repo;

    public DistrictService(IDistrictRepository repo)
    {
        _repo = repo;
    }

    public async Task<DistrictDto> CreateAsync(CreateDistrictDto dto)
    {
        var name = (dto.Name ?? string.Empty).Trim();
        var meta = (dto.MetaCode ?? string.Empty).Trim();

        if (string.IsNullOrEmpty(name))
            throw new InvalidOperationException("Name is required.");
        if (string.IsNullOrEmpty(meta))
            throw new InvalidOperationException("MetaCode is required.");

        if (await _repo.ExistsByMetaCodeAsync(meta))
            throw new InvalidOperationException($"District with MetaCode '{meta}' already exists.");

        var now = DateTime.UtcNow;
        var entity = new District
        {
            Name = name,
            MetaCode = meta,
            CreatedAt = now,
            UpdatedAt = now
        };

        var id = await _repo.CreateAsync(entity);
        entity.Id = id;

        return Map(entity);
    }

    public async Task<DistrictDto?> GetByIdAsync(string id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : Map(e);
    }

    public async Task<DistrictDto?> GetByMetaCodeAsync(string metaCode)
    {
        var e = await _repo.GetByMetaCodeAsync((metaCode ?? string.Empty).Trim());
        return e is null ? null : Map(e);
    }

    public async Task<IReadOnlyList<DistrictDto>> GetAllAsync(int skip = 0, int limit = 100)
    {
        var list = await _repo.GetAllAsync(skip, Math.Clamp(limit, 1, 500));
        return list.Select(Map).ToList();
    }

    private static DistrictDto Map(District e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        MetaCode = e.MetaCode,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };

    public async Task<BulkCreateDistrictResultDto> BulkCreateAsync(IEnumerable<CreateDistrictDto> items)
    {
        var result = new BulkCreateDistrictResultDto
        {
            Requested = items?.Count() ?? 0
        };

        if (items == null) return result;

        // De-dupe within payload by MetaCode (case-insensitive)
        var seenMeta = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var toInsert = new List<District>();

        foreach (var dto in items)
        {
            var name = (dto.Name ?? string.Empty).Trim();
            var meta = (dto.MetaCode ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(meta))
            {
                result.NotValid.Add($"{dto.Name ?? "(null)"}|{dto.MetaCode ?? "(null)"}");
                continue;
            }

            if (!seenMeta.Add(meta))
            {
                result.DuplicatesInPayload.Add(meta);
                continue;
            }

            var now = DateTime.UtcNow;
            toInsert.Add(new District
            {
                Name = name,
                MetaCode = meta,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        result.Prepared = toInsert.Count;

        if (toInsert.Count == 0) return result;

        // Insert unordered; rely on unique index on MetaCode to avoid duplicates in DB
        var (inserted, failed) = await _repo.BulkInsertIgnoreDuplicatesAsync(toInsert);
        result.Inserted = inserted;
        result.SkippedDuplicates = failed;

        return result;
    }
}