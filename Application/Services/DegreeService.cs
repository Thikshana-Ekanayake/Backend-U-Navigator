using u_navigator_backend.Application.DTOs.Degree;
using u_navigator_backend.Application.Interfaces.Degree;
using u_navigator_backend.Domain.Models.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;
using System.Linq;
using System.Text;
using System.Text.Json;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Engagement;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Interest;

namespace u_navigator_backend.Application.Services;

public class DegreeService : IDegreeService
{
    private readonly IDegreeRepository _degreeRepo;
    private readonly IFacultyRepository _facultyRepo;
    private readonly IInterestRepository _interestRepo;    
    private readonly IEngagementRepository _engagementRepo; 

    public DegreeService(IDegreeRepository degreeRepo, IFacultyRepository facultyRepo , IInterestRepository interestRepo, IEngagementRepository engagementRepo)
    {
        _degreeRepo = degreeRepo;
        _facultyRepo = facultyRepo;
        _interestRepo = interestRepo;
        _engagementRepo = engagementRepo;
    }

    public async Task<DegreeDto> CreateAsync(CreateDegreeDto dto)
    {
        var now = DateTime.UtcNow;
        var uni = (dto.UniCode ?? string.Empty).Trim();

        if (await _degreeRepo.ExistsByUniCodeAsync(uni))
            throw new InvalidOperationException($"Degree with uni_code '{uni}' already exists.");

        var entity = new Degree
        {
            FacultyId = (dto.FacultyId ?? string.Empty).Trim(),
            Name = (dto.Name ?? string.Empty).Trim(),
            UniCode = uni,
            Description = dto.Description,
            OlCriteriaDescription = dto.OlCriteriaDescription,
            AlCriteriaDescription = dto.AlCriteriaDescription,
            ImageUrl = dto.ImageUrl,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _degreeRepo.AddAsync(entity);

        var fac = await _facultyRepo.GetByIdAsync(entity.FacultyId);
        return MapToDto(entity, fac?.UniversityId);
    }

    public async Task<DegreeDto?> GetByIdAsync(string id)
    {
        var e = await _degreeRepo.GetByIdAsync(id);
        if (e is null) return null;

        var fac = await _facultyRepo.GetByIdAsync(e.FacultyId);
        return MapToDto(e, fac?.UniversityId);
    }

    public async Task<DegreeDto?> GetByUniCodeAsync(string uniCode)
    {
        var e = await _degreeRepo.GetByUniCodeAsync((uniCode ?? string.Empty).Trim());
        if (e is null) return null;

        var fac = await _facultyRepo.GetByIdAsync(e.FacultyId);
        return MapToDto(e, fac?.UniversityId);
    }

    public async Task<IReadOnlyList<DegreeDto>> GetAllAsync()
    {
        var degrees = await _degreeRepo.GetAllAsync();
        if (degrees.Count == 0) return Array.Empty<DegreeDto>();

        var facultyIds = degrees.Select(d => d.FacultyId).Distinct().ToList();
        var faculties = await _facultyRepo.GetByIdsAsync(facultyIds);
        var facultyMap = faculties.ToDictionary(f => f.Id, f => f.UniversityId);

        var result = new List<DegreeDto>(degrees.Count);
        foreach (var d in degrees)
        {
            facultyMap.TryGetValue(d.FacultyId, out var uniId);
            result.Add(MapToDto(d, uniId));
        }

        return result;
    }

    public async Task<IReadOnlyList<DegreeDto>> GetByFacultyAsync(string facultyId)
    {
        facultyId = (facultyId ?? string.Empty).Trim();
        var degrees = await _degreeRepo.GetByFacultyAsync(facultyId);

        var fac = await _facultyRepo.GetByIdAsync(facultyId);
        var uniId = fac?.UniversityId;

        var result = new List<DegreeDto>(degrees.Count);
        foreach (var d in degrees)
            result.Add(MapToDto(d, uniId));

        return result;
    }


    // Non-paged (optional; keep if needed)
    public async Task<IReadOnlyList<DegreeDto>> GetByUniversityAsync(string universityId)
    {
        universityId = (universityId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(universityId))
            return Array.Empty<DegreeDto>();

        var facultyIds = await _facultyRepo.GetIdsByUniversityIdAsync(universityId);
        if (facultyIds.Count == 0)
            return Array.Empty<DegreeDto>();

        var degrees = await _degreeRepo.GetByFacultyIdsAsync(facultyIds);
        if (degrees.Count == 0)
            return Array.Empty<DegreeDto>();

        var result = new List<DegreeDto>(degrees.Count);
        foreach (var d in degrees)
            result.Add(MapToDto(d, universityId));

        return result;
    }

    // Cursor-based pagination by university (tuple return; no extra DTO types)
    public async Task<(IReadOnlyList<DegreeDto> Items, string? NextCursor)>
        GetByUniversityPagedAsync(string universityId, int limit, string? cursor)
    {
        universityId = (universityId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(universityId))
            return (Array.Empty<DegreeDto>(), null);

        if (limit < 1) limit = 1;
        if (limit > 200) limit = 200;

        (DateTime? afterCreatedAt, string? afterId) = DecodeCursor(cursor);

        var facultyIds = await _facultyRepo.GetIdsByUniversityIdAsync(universityId);
        if (facultyIds.Count == 0)
            return (Array.Empty<DegreeDto>(), null);

        var degrees = await _degreeRepo.GetByFacultyIdsPagedAsync(facultyIds, limit, afterCreatedAt, afterId);

        var items = degrees.Select(d => MapToDto(d, universityId)).ToList();

        string? nextCursor = null;
        if (items.Count == limit)
        {
            var last = degrees.Last();
            if (last.CreatedAt != default && !string.IsNullOrEmpty(last.Id))
                nextCursor = EncodeCursor(last.CreatedAt, last.Id);
        }

        return (items, nextCursor);
    }

    public async Task<DegreeDto?> UpdateAsync(string id, UpdateDegreeDto dto)
    {
        var existing = await _degreeRepo.GetByIdAsync(id);
        if (existing is null) return null;

        var newUni = (dto.UniCode ?? string.Empty).Trim();

        // prevent duplicate UniCode if changed
        if (!string.Equals(existing.UniCode, newUni, StringComparison.OrdinalIgnoreCase)
            && await _degreeRepo.ExistsByUniCodeAsync(newUni))
            throw new InvalidOperationException($"Degree with uni_code '{newUni}' already exists.");

        existing.Name = (dto.Name ?? string.Empty).Trim();
        existing.UniCode = newUni;
        existing.Description = dto.Description;
        existing.OlCriteriaDescription = dto.OlCriteriaDescription;
        existing.AlCriteriaDescription = dto.AlCriteriaDescription;
        existing.UpdatedAt = DateTime.UtcNow;

        await _degreeRepo.UpdateAsync(id, existing);

        var fac = await _facultyRepo.GetByIdAsync(existing.FacultyId);
        return MapToDto(existing, fac?.UniversityId);
    }

    public Task<bool> DeleteAsync(string id) => WrapDeleteAsync(id);

    private async Task<bool> WrapDeleteAsync(string id)
    {
        await _degreeRepo.DeleteAsync(id);
        return true;
    }
    
    // counts for interest & engagement by degree
    public async Task<(long InterestCount, long EngagementCount)> GetActivityCountsAsync(string degreeId, CancellationToken ct = default)
    {
        degreeId = (degreeId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(degreeId)) return (0, 0);

        // short-circuit if degree doesn't exist:
        var degree = await _degreeRepo.GetByIdAsync(degreeId);
        if (degree is null) return (0, 0);

        var interestTask = _interestRepo.CountByDegreeIdAsync(degreeId, ct);
        var engagementTask = _engagementRepo.CountByDegreeIdAsync(degreeId, ct);

        await Task.WhenAll(interestTask, engagementTask);

        return (interestTask.Result, engagementTask.Result);
    }



    private static DegreeDto MapToDto(Degree e, string? universityId) => new DegreeDto
    {
        Id = e.Id,
        FacultyId = e.FacultyId,
        UniversityId = universityId ?? string.Empty,
        Name = e.Name,
        UniCode = e.UniCode,
        Description = e.Description,
        ImageUrl = e.ImageUrl,
        OlCriteriaDescription = e.OlCriteriaDescription,
        AlCriteriaDescription = e.AlCriteriaDescription
    };

    // --- Cursor helpers (opaque Base64 JSON) ---
    private sealed class CursorPayload
    {
        public DateTime CreatedAtUtc { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    private static string EncodeCursor(DateTime createdAtUtc, string id)
    {
        var payload = new CursorPayload { CreatedAtUtc = createdAtUtc, Id = id };
        var json = JsonSerializer.Serialize(payload);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }

    private static (DateTime?, string?) DecodeCursor(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor)) return (null, null);
        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            var payload = JsonSerializer.Deserialize<CursorPayload>(json);
            if (payload == null || string.IsNullOrWhiteSpace(payload.Id)) return (null, null);
            return (DateTime.SpecifyKind(payload.CreatedAtUtc, DateTimeKind.Utc), payload.Id);
        }
        catch
        {
            return (null, null);
        }
    }
}