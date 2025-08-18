using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Domain.Models.Posts;

namespace u_navigator_backend.Application.Interfaces.Posts
{
    public interface ICommunityPostService
    {
        Task AddPostAsync(CreateCommunityPostDto dto, string userId);
        Task<List<CommunityPost>> GetPostsByDegreeAsync(string degreeId);
        Task<List<CommunityPost>> GetPostsByUserAsync(string userId);
    }
}
