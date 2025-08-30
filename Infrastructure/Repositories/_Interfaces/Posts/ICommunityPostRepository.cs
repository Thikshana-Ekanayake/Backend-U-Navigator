namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Posts
{
    
    using u_navigator_backend.Domain.Models.Posts;

    public interface ICommunityPostRepository
    {
        Task<string> CreateAsync(CommunityPost entity);
        Task<List<CommunityPost>> GetAllAsync();
        Task<List<CommunityPost>> GetByUserIdAsync(string userId);
        Task<CommunityPost?> GetByIdAsync(string id);
        Task<List<CommunityPost>> GetByDegreeIdAsync(string degreeId);
    }
}
