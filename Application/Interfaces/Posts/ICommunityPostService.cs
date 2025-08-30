using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Domain.Models.Posts;

namespace u_navigator_backend.Application.Interfaces.Posts
{
    public interface ICommunityPostService
    {
        Task<CommunityPostDto> CreateFromFileAsync(CreateCommunityPostForm form, CancellationToken ct = default);
        Task<List<CommunityPostDto>> GetAllAsync();
        Task<List<CommunityPostDto>> GetByUserIdAsync(string userId);
        Task<List<CommunityPostDto>> GetByDegreeIdAsync(string degreeId);

    }
}
