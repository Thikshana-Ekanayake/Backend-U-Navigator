using u_navigator_backend.Application.DTOs.ConsultantQualification;
using u_navigator_backend.Application.Interfaces.ConsultantQualification;
using u_navigator_backend.Domain.Models.ConsultantQualification;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantQualification;

namespace u_navigator_backend.Application.Services;

public class ConsultantQualificationService : IConsultantQualificationService
{
    private readonly IConsultantQualificationRepository _repo;

    public ConsultantQualificationService(IConsultantQualificationRepository repo) => _repo = repo;

    public async Task<ConsultantQualificationDto> CreateAsync(CreateConsultantQualificationDto dto)
    {
        var entity = new ConsultantQualification
        {
            ConsultantId = dto.ConsultantId,
            UniversityId = dto.UniversityId,
            Designation = dto.Designation,
            ActiveStatus = dto.ActiveStatus
        };

        var id = await _repo.CreateAsync(entity);
        var saved = await _repo.GetByIdAsync(id) ?? entity;
        return ToDto(saved);
    }

    public async Task<bool> UpdateAsync(string id, UpdateConsultantQualificationDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;

        if (!string.IsNullOrEmpty(dto.UniversityId)) existing.UniversityId = dto.UniversityId;
        if (!string.IsNullOrEmpty(dto.Designation)) existing.Designation = dto.Designation;
        if (!string.IsNullOrEmpty(dto.ActiveStatus)) existing.ActiveStatus = dto.ActiveStatus;

        return await _repo.UpdateAsync(id, existing);
    }

    public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);

    public async Task<ConsultantQualificationDto?> GetByIdAsync(string id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : ToDto(e);
    }

    public async Task<List<ConsultantQualificationDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(ToDto).ToList();
    }

    public async Task<List<ConsultantQualificationDto>> GetByConsultantIdAsync(string consultantId)
    {
        var list = await _repo.GetByConsultantIdAsync(consultantId);
        return list.Select(ToDto).ToList();
    }

    private static ConsultantQualificationDto ToDto(ConsultantQualification e) => new()
    {
        Id = e.Id,
        ConsultantId = e.ConsultantId,
        UniversityId = e.UniversityId,
        Designation = e.Designation,
        ActiveStatus = e.ActiveStatus,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}