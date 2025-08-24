using u_navigator_backend.Application.DTOs.Degree;
using u_navigator_backend.Application.Interfaces.Degree;
using u_navigator_backend.Domain.Models.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;
using System.Linq;

namespace u_navigator_backend.Application.Services;

public class DegreeService : IDegreeService
{
    private readonly IDegreeRepository _repo;

    public DegreeService(IDegreeRepository repo)
    {
        _repo = repo;
    }

    public async Task<DegreeDto> CreateAsync(CreateDegreeDto dto)
    {
        var now = DateTime.UtcNow;
        var uni = (dto.UniCode ?? string.Empty).Trim();

        if (await _repo.ExistsByUniCodeAsync(uni))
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

        await _repo.AddAsync(entity); // repository sets Id on insert (Mongo does)
        return Map(entity);
    }

    public async Task<DegreeDto?> GetByIdAsync(string id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : Map(e);
    }

    public async Task<DegreeDto?> GetByUniCodeAsync(string uniCode)
    {
        var e = await _repo.GetByUniCodeAsync((uniCode ?? string.Empty).Trim());
        return e is null ? null : Map(e);
    }

    public async Task<IReadOnlyList<DegreeDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<DegreeDto>> GetByFacultyAsync(string facultyId)
    {
        var list = await _repo.GetByFacultyAsync((facultyId ?? string.Empty).Trim());
        return list.Select(Map).ToList();
    }

    public async Task<DegreeDto?> UpdateAsync(string id, UpdateDegreeDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return null;

        var newUni = (dto.UniCode ?? string.Empty).Trim();
        if (!string.Equals(existing.UniCode, newUni, StringComparison.OrdinalIgnoreCase)
            && await _repo.ExistsByUniCodeAsync(newUni))
        {
            throw new InvalidOperationException($"Degree with uni_code '{newUni}' already exists.");
        }

        existing.Name = (dto.Name ?? string.Empty).Trim();
        existing.UniCode = newUni;
        existing.Description = dto.Description;
        existing.OlCriteriaDescription = dto.OlCriteriaDescription;
        existing.AlCriteriaDescription = dto.AlCriteriaDescription;
        existing.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(id, existing);
        return Map(existing);
    }
    

    public Task<bool> DeleteAsync(string id)
        => WrapDeleteAsync(id);

    private async Task<bool> WrapDeleteAsync(string id)
    {
        // Mongo driver DeleteOneAsync returns count, but your repo returns Task (void). We added bool.
        // If your repo signature is Task (void), replace with try/catch and return true on no-throw.
        await _repo.DeleteAsync(id);
        return true;
    }

    private static DegreeDto Map(Degree e) => new DegreeDto
    {
        Id = e.Id,
        FacultyId = e.FacultyId,
        Name = e.Name,
        UniCode = e.UniCode,
        Description = e.Description,
        ImageUrl = e.ImageUrl,
        OlCriteriaDescription = e.OlCriteriaDescription,
        AlCriteriaDescription = e.AlCriteriaDescription,
    };
}