using u_navigator_backend.Application.DTOs.ConsultantComment;
using u_navigator_backend.Application.Interfaces.ConsultantComment;
using u_navigator_backend.Domain.Models.ConsultantComment;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantComment;

namespace u_navigator_backend.Application.Services;

public class ConsultantCommentService : IConsultantCommentService
{
    private readonly IConsultantCommentRepository _repo;

    public ConsultantCommentService(IConsultantCommentRepository repo) => _repo = repo;

    public async Task<ConsultantCommentDto> CreateAsync(CreateConsultantCommentDto dto)
    {
        var entity = new ConsultantComment
        {
            UserId = dto.UserId,
            DegreeId = dto.DegreeId,
            ConsultantId = dto.ConsultantId,
            Comment = dto.Comment,
            ActiveStatus = dto.ActiveStatus
        };

        var saved = await _repo.CreateAsync(entity);
        return ToDto(saved);
    }

    public async Task<bool> UpdateAsync(string id, UpdateConsultantCommentDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;

        if (!string.IsNullOrWhiteSpace(dto.Comment)) existing.Comment = dto.Comment;
        if (!string.IsNullOrWhiteSpace(dto.ActiveStatus)) existing.ActiveStatus = dto.ActiveStatus;

        return await _repo.UpdateAsync(id, existing);
    }

    public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);

    public async Task<ConsultantCommentDto?> GetByIdAsync(string id)
        => (await _repo.GetByIdAsync(id)) is { } e ? ToDto(e) : null;

    public async Task<List<ConsultantCommentDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(ToDto).ToList();

    public async Task<List<ConsultantCommentDto>> GetByConsultantIdAsync(string consultantId)
        => (await _repo.GetByConsultantIdAsync(consultantId)).Select(ToDto).ToList();

    public async Task<List<ConsultantCommentDto>> GetByUserIdAsync(string userId)
        => (await _repo.GetByUserIdAsync(userId)).Select(ToDto).ToList();
    
    public async Task<List<ConsultantCommentDto>> GetByDegreeIdAsync(string degreeId)
    {
        var list = await _repo.GetByDegreeIdAsync(degreeId);
        return list.Select(ToDto).ToList();
    }

    private static ConsultantCommentDto ToDto(ConsultantComment e) => new()
    {
        Id = e.Id,
        UserId = e.UserId,
        DegreeId = e.DegreeId,
        ConsultantId = e.ConsultantId,
        Comment = e.Comment,
        ActiveStatus = e.ActiveStatus,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}