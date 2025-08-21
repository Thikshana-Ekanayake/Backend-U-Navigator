using u_navigator_backend.Application.DTOs.Reaction;

namespace u_navigator_backend.Application.Interfaces.Reaction;

public interface IReactionService
{
    Task<ReactionDto> CreateAsync(CreateReactionDto dto);
    Task<bool> DeleteAsync(string id);
    Task<ReactionDto?> GetByIdAsync(string id);
    Task<List<ReactionDto>> GetAllAsync();
    Task<List<ReactionDto>> GetByUserIdAsync(string userId);
    Task<List<ReactionDto>> GetByPostIdAsync(string postId);
    Task<List<ReactionDto>> GetByCommentIdAsync(string commentId);
    Task<List<ReactionDto>> GetByConsultantCommentIdAsync(string consultantCommentId);
}