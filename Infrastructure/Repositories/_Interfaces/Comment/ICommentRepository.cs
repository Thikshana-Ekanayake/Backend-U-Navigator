namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.Comment;

public interface ICommentRepository
{
    Task<Domain.Models.Comment.Comment> CreateAsync(Domain.Models.Comment.Comment entity);
    Task<bool> UpdateAsync(string id, Domain.Models.Comment.Comment entity);
    Task<bool> DeleteAsync(string id);
    Task<Domain.Models.Comment.Comment?> GetByIdAsync(string id);
    Task<List<Domain.Models.Comment.Comment>> GetAllAsync();
    Task<List<Domain.Models.Comment.Comment>> GetByPostIdAsync(string postId);
    Task<List<Domain.Models.Comment.Comment>> GetByUserIdAsync(string userId);
}