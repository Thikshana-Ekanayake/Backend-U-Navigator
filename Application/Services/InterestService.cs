using u_navigator_backend.Application.DTOs.Interest;
using u_navigator_backend.Application.Interfaces.Interest;
using u_navigator_backend.Domain.Models.Interest;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Interest;

namespace u_navigator_backend.Application.Services;

public class InterestService : IInterestService
{
    private readonly IInterestRepository _repo;

    public InterestService(IInterestRepository repo) => _repo = repo;

    public async Task<InterestDto> CreateAsync(CreateInterestDto dto)
    {
        var entity = new Interest
        {
            DegreeId = dto.DegreeId,
            StudentId = dto.StudentId
        };

        var id = await _repo.CreateAsync(entity);

        return new InterestDto
        {
            Id = id,
            DegreeId = entity.DegreeId,
            StudentId = entity.StudentId,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public async Task<List<InterestDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(e => new InterestDto
        {
            Id = e.Id,
            DegreeId = e.DegreeId,
            StudentId = e.StudentId,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        }).ToList();
    }

    public async Task<List<InterestDto>> GetByStudentIdAsync(string studentId)
    {
        var list = await _repo.GetByStudentIdAsync(studentId);
        return list.Select(e => new InterestDto
        {
            Id = e.Id,
            DegreeId = e.DegreeId,
            StudentId = e.StudentId,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        }).ToList();
    }
}