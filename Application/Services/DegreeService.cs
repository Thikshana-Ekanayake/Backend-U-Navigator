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
using u_navigator_backend.Infrastructure.Repositories.Interfaces.University;

namespace u_navigator_backend.Application.Services;

public class DegreeService : IDegreeService
{
    private readonly IDegreeRepository _degreeRepo;
    private readonly IFacultyRepository _facultyRepo;
    private readonly IInterestRepository _interestRepo;
    private readonly IEngagementRepository _engagementRepo;
    private readonly IUniversityRepository _universityRepo;

    public DegreeService(
        IDegreeRepository degreeRepo,
        IFacultyRepository facultyRepo,
        IInterestRepository interestRepo,
        IEngagementRepository engagementRepo,
        IUniversityRepository universityRepo)
    {
        _degreeRepo = degreeRepo;
        _facultyRepo = facultyRepo;
        _interestRepo = interestRepo;
        _engagementRepo = engagementRepo;
        _universityRepo = universityRepo;
    }

    public async Task<DegreeDto> CreateAsync(CreateDegreeDto dto)
    {
        var now = DateTime.UtcNow;
        var uniCode = (dto.UniCode ?? string.Empty).Trim();

        if (await _degreeRepo.ExistsByUniCodeAsync(uniCode))
            throw new InvalidOperationException($"Degree with uni_code '{uniCode}' already exists.");

        var entity = new Degree
        {
            FacultyId = (dto.FacultyId ?? string.Empty).Trim(),
            Name = (dto.Name ?? string.Empty).Trim(),
            UniCode = uniCode,
            Description = dto.Description,
            OlCriteriaDescription = dto.OlCriteriaDescription,
            AlCriteriaDescription = dto.AlCriteriaDescription,
            ImageUrl = dto.ImageUrl,

            // NEW FIELDS
            OlCriteriaMinCount = dto.OlCriteriaMinCount,   // NEW
            AlCriteriaMinCount = dto.AlCriteriaMinCount,   // NEW
            Duration = dto.Duration,
            DegreeType = dto.DegreeType,
            Stream = dto.Stream ?? new List<string>(),

            CreatedAt = now,
            UpdatedAt = now
        };

        await _degreeRepo.AddAsync(entity);

        var fac = await _facultyRepo.GetByIdAsync(entity.FacultyId);
        var uniId = fac?.UniversityId ?? string.Empty;

        string uniName = string.Empty, uniLogoUrl = string.Empty;
        if (!string.IsNullOrWhiteSpace(uniId))
        {
            var uni = await _universityRepo.GetByIdAsync(uniId);
            uniName = uni?.Name ?? string.Empty;
            uniLogoUrl = uni?.LogoUrl ?? string.Empty;
        }

        return MapToDto(entity, uniId, uniName, uniLogoUrl);
    }


    public async Task<DegreeDto?> GetByIdAsync(string id)
    {
        var e = await _degreeRepo.GetByIdAsync(id);
        if (e is null) return null;

        var fac = await _facultyRepo.GetByIdAsync(e.FacultyId);
        var uniId = fac?.UniversityId ?? string.Empty;

        // Enrich with UniversityName for single-degree fetch
        string uniName = string.Empty;
        if (!string.IsNullOrWhiteSpace(uniId))
        {
            var uni = await _universityRepo.GetByIdAsync(uniId);
            uniName = uni?.Name ?? string.Empty;
        }
        
        string uniLogoUrl = string.Empty;
        if (!string.IsNullOrWhiteSpace(uniId))
        {
            var uni = await _universityRepo.GetByIdAsync(uniId);
            uniLogoUrl = uni?.LogoUrl ?? string.Empty;
        }

        return MapToDto(e, uniId, uniName, uniLogoUrl);
    }

    public async Task<DegreeDto?> GetByUniCodeAsync(string uniCode)
    {
        var e = await _degreeRepo.GetByUniCodeAsync((uniCode ?? string.Empty).Trim());
        if (e is null) return null;

        var fac = await _facultyRepo.GetByIdAsync(e.FacultyId);
        var uniId = fac?.UniversityId ?? string.Empty;

        // Enrich with UniversityName for single-degree fetch
        string uniName = string.Empty;
        if (!string.IsNullOrWhiteSpace(uniId))
        {
            var uni = await _universityRepo.GetByIdAsync(uniId);
            uniName = uni?.Name ?? string.Empty;
        }
        
        string uniLogoUrl = string.Empty;
        if (!string.IsNullOrWhiteSpace(uniId))
        {
            var uni = await _universityRepo.GetByIdAsync(uniId);
            uniLogoUrl = uni?.LogoUrl ?? string.Empty;
        }

        return MapToDto(e, uniId, uniName, uniLogoUrl);
    }

    // public async Task<IReadOnlyList<DegreeDto>> GetAllAsync()
    // {
    //     var degrees = await _degreeRepo.GetAllAsync();
    //     if (degrees.Count == 0) return Array.Empty<DegreeDto>();
    //
    //     var facultyIds = degrees.Select(d => d.FacultyId).Distinct().ToList();
    //     var faculties = await _facultyRepo.GetByIdsAsync(facultyIds);
    //     var facultyMap = faculties.ToDictionary(f => f.Id, f => f.UniversityId);
    //
    //     var result = new List<DegreeDto>(degrees.Count);
    //     foreach (var d in degrees)
    //     {
    //         facultyMap.TryGetValue(d.FacultyId, out var uniId);
    //         result.Add(MapToDto(d, uniId)); // keep list endpoints light (no extra uni lookup)
    //     }
    //
    //     return result;
    // }

    public async Task<IReadOnlyList<DegreeDto>> GetAllAsync()
    {
        var degrees = await _degreeRepo.GetAllAsync();
        if (degrees.Count == 0) return Array.Empty<DegreeDto>();

        // 1) Resolve faculty -> university + uni metadata (name, logo) in bulk
        var facultyIds = degrees.Select(d => d.FacultyId).Distinct().ToList();
        var faculties = await _facultyRepo.GetByIdsAsync(facultyIds);
        var facultyToUniId = faculties.ToDictionary(f => f.Id, f => f.UniversityId ?? string.Empty);

        var uniIds = facultyToUniId.Values.Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
        var universities = await _universityRepo.GetByIdsAsync(uniIds);
        var uniIdToName = universities.ToDictionary(u => u.Id, u => u.Name ?? string.Empty);
        var uniIdToLogoUrl = universities.ToDictionary(u => u.Id, u => u.LogoUrl ?? string.Empty);

        // 2) Count interest & engagement per degree in parallel
        //    (If you have bulk repo methods, prefer those. This works without them.)
        var degreeIds = degrees.Select(d => d.Id).Where(id => !string.IsNullOrEmpty(id)).ToList();

        var interestTasks = degreeIds.ToDictionary(
            id => id!,
            id => _interestRepo.CountByDegreeIdAsync(id!));

        var engagementTasks = degreeIds.ToDictionary(
            id => id!,
            id => _engagementRepo.CountByDegreeIdAsync(id!));

        await Task.WhenAll(interestTasks.Values.Concat(engagementTasks.Values));

        var interestMap = interestTasks.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Result);
        var engagementMap = engagementTasks.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Result);

        // 3) Build DTOs
        var result = new List<DegreeDto>(degrees.Count);
        foreach (var d in degrees)
        {
            facultyToUniId.TryGetValue(d.FacultyId, out var uniId);

            string uniName = string.Empty;
            if (!string.IsNullOrEmpty(uniId))
                uniIdToName.TryGetValue(uniId, out uniName);

            string uniLogoUrl = string.Empty;
            if (!string.IsNullOrEmpty(uniId))
                uniIdToLogoUrl.TryGetValue(uniId, out uniLogoUrl);

            var id = d.Id ?? string.Empty;
            interestMap.TryGetValue(id, out var ic);
            engagementMap.TryGetValue(id, out var ec);

            result.Add(MapToDto(d, uniId, uniName, uniLogoUrl, ic, ec));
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
            result.Add(MapToDto(d, uniId)); // ID only for lists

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
            result.Add(MapToDto(d, universityId)); // ID only for lists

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

        if (!string.Equals(existing.UniCode, newUni, StringComparison.OrdinalIgnoreCase)
            && await _degreeRepo.ExistsByUniCodeAsync(newUni))
            throw new InvalidOperationException($"Degree with uni_code '{newUni}' already exists.");

        existing.Name = (dto.Name ?? string.Empty).Trim();
        existing.UniCode = newUni;
        existing.Description = dto.Description;
        existing.OlCriteriaDescription = dto.OlCriteriaDescription;
        existing.AlCriteriaDescription = dto.AlCriteriaDescription;

        // NEW FIELDS
        existing.OlCriteriaMinCount = dto.OlCriteriaMinCount;   // NEW
        existing.AlCriteriaMinCount = dto.AlCriteriaMinCount;   // NEW
        existing.Duration = dto.Duration;
        existing.DegreeType = dto.DegreeType;
        existing.Stream = dto.Stream ?? new List<string>();

        existing.UpdatedAt = DateTime.UtcNow;

        await _degreeRepo.UpdateAsync(id, existing);

        var fac = await _facultyRepo.GetByIdAsync(existing.FacultyId);
        var uniId = fac?.UniversityId ?? string.Empty;

        return MapToDto(existing, uniId);
    }


    public Task<bool> DeleteAsync(string id) => WrapDeleteAsync(id);

    private async Task<bool> WrapDeleteAsync(string id)
    {
        await _degreeRepo.DeleteAsync(id);
        return true;
    }

    // counts for interest & engagement by degree
    public async Task<(long InterestCount, long EngagementCount)> GetActivityCountsAsync(string degreeId,
        CancellationToken ct = default)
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

    // --- Mapping helpers ---
    private static DegreeDto MapToDto(
    Degree e,
    string? universityId,
    string? universityName,
    string? universityLogoUrl,
    long interestCount = 0,
    long engagementCount = 0) => new DegreeDto
    {
        Id = e.Id,
        FacultyId = e.FacultyId,
        UniversityId = universityId ?? string.Empty,
        UniversityName = universityName ?? string.Empty,
        UniversityLogoUrl = universityLogoUrl ?? string.Empty,
        Name = e.Name,
        UniCode = e.UniCode,
        Description = e.Description,
        ImageUrl = e.ImageUrl,
        OlCriteriaDescription = e.OlCriteriaDescription,
        OlCriteriaMinCount = e.OlCriteriaMinCount,
        AlCriteriaDescription = e.AlCriteriaDescription,
        AlCriteriaMinCount = e.AlCriteriaMinCount,
        Duration = e.Duration,
        DegreeType = e.DegreeType,
        Stream = e.Stream ?? new(),
        InterestCount = interestCount,
        EngagementCount = engagementCount
    };

    // Convenience overload
    private static DegreeDto MapToDto(Degree e, string? universityId) =>
        MapToDto(e, universityId, null, null);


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