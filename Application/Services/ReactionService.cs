using u_navigator_backend.Application.DTOs.Reaction;
using u_navigator_backend.Application.Interfaces.Reaction;
using u_navigator_backend.Domain.Models.Reaction;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Reaction;

namespace u_navigator_backend.Application.Services;

public class ReactionService : IReactionService
{
    private readonly IReactionRepository _repo;

    public ReactionService(IReactionRepository repo) => _repo = repo;

    public async Task<ReactionDto> CreateAsync(CreateReactionDto dto)
    {
        // Require exactly one target: post OR comment OR consultant_comment
        var targets =
            new[] { dto.PostId, dto.CommentId, dto.ConsultantCommentId }.Count(x => !string.IsNullOrWhiteSpace(x));
        if (targets != 1)
            throw new ArgumentException("Provide exactly one of postId, commentId, or consultantCommentId.");

        if (!Enum.TryParse<ReactionType>(dto.ReactionType, ignoreCase: true, out var rt))
            throw new ArgumentException("Invalid reactionType.");

        var entity = new Reaction
        {
            UserId = dto.UserId,
            PostId = dto.PostId,
            CommentId = dto.CommentId,
            ConsultantCommentId = dto.ConsultantCommentId,
            ReactionType = rt
        };

        var created = await _repo.CreateAsync(entity);
        return ToDto(created);
    }

    public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);

    public async Task<ReactionDto?> GetByIdAsync(string id)
        => (await _repo.GetByIdAsync(id)) is { } e ? ToDto(e) : null;

    public async Task<List<ReactionDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(ToDto).ToList();

    public async Task<List<ReactionDto>> GetByUserIdAsync(string userId)
        => (await _repo.GetByUserIdAsync(userId)).Select(ToDto).ToList();

    public async Task<List<ReactionDto>> GetByPostIdAsync(string postId)
        => (await _repo.GetByPostIdAsync(postId)).Select(ToDto).ToList();

    public async Task<List<ReactionDto>> GetByCommentIdAsync(string commentId)
        => (await _repo.GetByCommentIdAsync(commentId)).Select(ToDto).ToList();

    public async Task<List<ReactionDto>> GetByConsultantCommentIdAsync(string consultantCommentId)
        => (await _repo.GetByConsultantCommentIdAsync(consultantCommentId)).Select(ToDto).ToList();

    private static ReactionDto ToDto(Reaction e) => new()
    {
        Id = e.Id,
        UserId = e.UserId,
        PostId = e.PostId,
        CommentId = e.CommentId,
        ConsultantCommentId = e.ConsultantCommentId,
        ReactionType = e.ReactionType.ToString(),
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}