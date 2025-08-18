namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Posts
{
    
    using u_navigator_backend.Domain.Models.Posts;

    public interface ICommunityPostRepository
    {
        Task AddPostAsync(CommunityPost post);
        Task<List<CommunityPost>> GetPostsByDegreeIdAsync(string degreeId);
        Task<List<CommunityPost>> GetPostsByUserIdAsync(string userId);
    }
}
