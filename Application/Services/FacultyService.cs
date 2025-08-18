using u_navigator_backend.Application.DTOs.Faculty;
using u_navigator_backend.Application.Interfaces.Faculty;
using u_navigator_backend.Domain.Models.Faculty;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.University;

namespace u_navigator_backend.Application.Services;

public class FacultyService : IFacultyService
{
    private readonly IFacultyRepository _facultyRepo;
    private readonly IUniversityRepository _universityRepo;

    public FacultyService(IFacultyRepository facultyRepo, IUniversityRepository universityRepo)
    {
        _facultyRepo = facultyRepo;
        _universityRepo = universityRepo;
    }

    public async Task<FacultyDto> GetByIdAsync(string id)
    {
        var f = await _facultyRepo.GetByIdAsync(id);
        return f == null ? null : new FacultyDto { Id = f.Id, UniversityId = f.UniversityId, Name = f.Name };
    }

    public async Task<List<FacultyDto>> GetByUniversityAsync(string universityId)
    {
        var list = await _facultyRepo.GetByUniversityAsync(universityId);
        return list.Select(f => new FacultyDto { Id = f.Id, UniversityId = f.UniversityId, Name = f.Name }).ToList();
    }

    public async Task<FacultyDto> CreateAsync(CreateFacultyDto dto)
    {
        // validate FK → University
        var uni = await _universityRepo.GetByIdAsync(dto.UniversityId);
        if (uni == null) throw new ArgumentException("Invalid UniversityId");

        var entity = new Faculty { UniversityId = dto.UniversityId, Name = dto.Name };
        await _facultyRepo.AddAsync(entity);

        return new FacultyDto { Id = entity.Id, UniversityId = entity.UniversityId, Name = entity.Name };
    }

    public async Task<bool> UpdateAsync(string id, UpdateFacultyDto dto)
    {
        var entity = await _facultyRepo.GetByIdAsync(id);
        if (entity == null) return false;

        entity.Name = dto.Name ?? entity.Name;
        entity.UpdatedAt = DateTime.UtcNow;

        await _facultyRepo.UpdateAsync(id, entity);
        return true;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await _facultyRepo.GetByIdAsync(id);
        if (entity == null) return false;

        await _facultyRepo.DeleteAsync(id);
        return true;
    }
}