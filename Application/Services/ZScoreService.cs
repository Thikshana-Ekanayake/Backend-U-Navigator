using u_navigator_backend.Application.DTOs.ZScore;
using u_navigator_backend.Application.Interfaces.ZScore;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ZScore;
using System.Linq;

namespace u_navigator_backend.Application.Services;

public class ZScoreService : IZScoreService
{
    private readonly IZScoreRepository _repo;

    public ZScoreService(IZScoreRepository repo)
    {
        _repo = repo;
    }

    public async Task<ZScoreDto> CreateAsync(CreateZScoreDto dto)
    {
        // 1) Resolve codes -> IDs (case-insensitive via repo collation)
        var (districtId, degreeId) = await _repo.ResolveIdsAsync(dto.DistrictMetaCode, dto.DegreeUniCode);

        // 2) Guard against duplicate (DistrictId, DegreeId, Year)
        var exists = await _repo.TripletExistsAsync(districtId, degreeId, dto.Year);
        if (exists)
            throw new InvalidOperationException("A record for this (district, degree, year) already exists.");

        // 3) Build entity
        var entity = new Domain.Models.ZScore.ZScore
        {
            DistrictId = districtId,
            DegreeId = degreeId,
            Year = dto.Year,
            ScoreValue = dto.ScoreValue,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // 4) Persist
        var created = await _repo.CreateAsync(entity);

        // 5) Map to DTO
        return ToDto(created);
    }

    public async Task<ZScoreDto?> GetByIdAsync(string id)
    {
        var doc = await _repo.GetByIdAsync(id);
        return doc is null ? null : ToDto(doc);
    }

    public async Task<IReadOnlyList<ZScoreDto>> GetAllAsync(
        string? districtMetaCode = null,
        string? degreeUniCode = null,
        int? year = null,
        int skip = 0,
        int limit = 100)
    {
        var list = await _repo.GetAllAsync(districtMetaCode, degreeUniCode, year, skip, limit);
        return list.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<ZScoreDto>> GetByDegreeIdAsync(string degreeId, int skip = 0, int limit = 100)
    {
        var list = await _repo.GetByDegreeIdAsync(degreeId, skip, limit);
        return list.Select(ToDto).ToList();
    }
    
    public async Task<bool> UpdateAsync(string id, UpdateZScoreDto dto)
    {
        // fetch existing
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;

        // if year changes, check for triplet conflict
        var newYear = dto.Year;
        if (newYear != existing.Year)
        {
            var conflict =
                await _repo.TripletExistsAsync(existing.DistrictId, existing.DegreeId, newYear, excludeId: id);
            if (conflict)
                throw new InvalidOperationException(
                    "Another record with this (district, degree, year) already exists.");
        }

        // update fields
        existing.ScoreValue = dto.ScoreValue;
        existing.Year = dto.Year;
        existing.UpdatedAt = DateTime.UtcNow;

        return await _repo.UpdateAsync(existing);
    }

    public Task<bool> DeleteAsync(string id)
        => _repo.DeleteAsync(id);

    private static ZScoreDto ToDto(Domain.Models.ZScore.ZScore z) => new()
    {
        Id = z.Id,
        DegreeId = z.DegreeId,
        DistrictId = z.DistrictId,
        ScoreValue = z.ScoreValue,
        Year = z.Year,
        CreatedAt = z.CreatedAt,
        UpdatedAt = z.UpdatedAt
    };
}