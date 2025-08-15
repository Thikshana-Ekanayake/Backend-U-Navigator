using u_navigator_backend.Application.DTOs.Subject;
using u_navigator_backend.Application.Interfaces.Subject;
using u_navigator_backend.Domain.Models.Subject;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;

namespace u_navigator_backend.Application.Services;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _repo;

    public SubjectService(ISubjectRepository repo)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
    }

    public async Task<List<SubjectDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(MapToDto).ToList();

    public async Task<SubjectDto> GetByIdAsync(string id) =>
        MapToDto(await _repo.GetByIdAsync(id));

    public async Task<SubjectDto> CreateAsync(CreateSubjectDto dto)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));
        if (string.IsNullOrWhiteSpace(dto.Name)) throw new ArgumentException("name is required");
        if (string.IsNullOrWhiteSpace(dto.MetaCode)) throw new ArgumentException("metaCode is required");
        if (string.IsNullOrWhiteSpace(dto.SubjectType)) throw new ArgumentException("subjectType is required");

        var entity = new Subject
        {
            Name = dto.Name.Trim(),
            MetaCode = dto.MetaCode.Trim(),
            SubjectType = dto.SubjectType.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(entity);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, UpdateSubjectDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;

        if (!string.IsNullOrWhiteSpace(dto.Name)) entity.Name = dto.Name.Trim();
        if (!string.IsNullOrWhiteSpace(dto.MetaCode)) entity.MetaCode = dto.MetaCode.Trim();
        if (!string.IsNullOrWhiteSpace(dto.SubjectType)) entity.SubjectType = dto.SubjectType.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(id, entity);
        return true;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (await _repo.GetByIdAsync(id) is null) return false;
        await _repo.DeleteAsync(id);
        return true;
    }

    private static SubjectDto MapToDto(Subject s) =>
        s == null
            ? null
            : new SubjectDto
            {
                Id = s.Id,
                Name = s.Name,
                MetaCode = s.MetaCode,
                SubjectType = s.SubjectType,
            };
}