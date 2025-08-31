namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.Reaction;

public interface IReactionRepository
{
    Task<Domain.Models.Reaction.Reaction> CreateAsync(Domain.Models.Reaction.Reaction entity);
    Task<bool> DeleteAsync(string id);
    Task<Domain.Models.Reaction.Reaction?> GetByIdAsync(string id);
    Task<List<Domain.Models.Reaction.Reaction>> GetAllAsync();
    Task<List<Domain.Models.Reaction.Reaction>> GetByUserIdAsync(string userId);
    Task<List<Domain.Models.Reaction.Reaction>> GetByPostIdAsync(string postId);
    Task<List<Domain.Models.Reaction.Reaction>> GetByCommentIdAsync(string commentId);
    Task<List<Domain.Models.Reaction.Reaction>> GetByConsultantCommentIdAsync(string consultantCommentId);
    
}