using u_navigator_backend.Application.DTOs.Comment;

namespace u_navigator_backend.Application.Interfaces.Comment;

public interface ICommentService
{
    Task<CommentDto?> GetByIdAsync(string id);
    Task<List<CommentDto>> GetAllAsync();
    Task<List<CommentDto>> GetByPostIdAsync(string postId);
    Task<List<CommentDto>> GetByUserIdAsync(string userId);
    Task<CommentDto> CreateAsync(CreateCommentDto dto);
    Task<bool> UpdateAsync(string id, UpdateCommentDto dto);
    Task<bool> DeleteAsync(string id);
}