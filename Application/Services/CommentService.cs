using u_navigator_backend.Application.DTOs.Comment;
using u_navigator_backend.Application.Interfaces.Comment;
using u_navigator_backend.Domain.Models.Comment;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Comment;

namespace u_navigator_backend.Application.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repo;

    public CommentService(ICommentRepository repo)
    {
        _repo = repo;
    }

    public async Task<CommentDto?> GetByIdAsync(string id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : MapToDto(e);
    }

    public async Task<List<CommentDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(MapToDto).ToList();
    }

    public async Task<List<CommentDto>> GetByPostIdAsync(string postId)
    {
        var list = await _repo.GetByPostIdAsync(postId);
        return list.Select(MapToDto).ToList();
    }

    public async Task<List<CommentDto>> GetByUserIdAsync(string userId) // 🔹 Added
    {
        var list = await _repo.GetByUserIdAsync(userId);
        return list.Select(MapToDto).ToList();
    }

    public async Task<CommentDto> CreateAsync(CreateCommentDto dto)
    {
        var entity = new Comment
        {
            UserId = dto.UserId,
            PostId = dto.PostId,
            CommentText = dto.CommentText,
            ActiveStatus = dto.ActiveStatus,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repo.CreateAsync(entity);
        return MapToDto(created);
    }

    public async Task<bool> UpdateAsync(string id, UpdateCommentDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;

        if (!string.IsNullOrEmpty(dto.CommentText))
            existing.CommentText = dto.CommentText;
        if (!string.IsNullOrEmpty(dto.ActiveStatus))
            existing.ActiveStatus = dto.ActiveStatus;

        existing.UpdatedAt = DateTime.UtcNow;
        return await _repo.UpdateAsync(id, existing);
    }

    public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);

    private static CommentDto MapToDto(Comment e) =>
        new CommentDto
        {
            Id = e.Id,
            UserId = e.UserId,
            PostId = e.PostId,
            CommentText = e.CommentText,
            ActiveStatus = e.ActiveStatus,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        };
}