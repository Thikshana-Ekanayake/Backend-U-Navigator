using u_navigator_backend.Application.DTOs;
using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Application.Interfaces;
using u_navigator_backend.Application.Interfaces.Posts;
using u_navigator_backend.Domain.Models;
using u_navigator_backend.Domain.Models.Posts;
using u_navigator_backend.Infrastructure.Repositories;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Posts;

namespace u_navigator_backend.Application.Services
{
    public class CommunityPostService : ICommunityPostService
    {
        private readonly ICommunityPostRepository _repository;

        public CommunityPostService(ICommunityPostRepository repository)
        {
            _repository = repository;
        }

        public async Task AddPostAsync(CreateCommunityPostDto dto, string userId)
        {
            var post = new CommunityPost
            {
                UserId = userId,
                DegreeId = dto.DegreeId,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddPostAsync(post);
        }

        public async Task<List<CommunityPost>> GetPostsByDegreeAsync(string degreeId)
        {
            return await _repository.GetPostsByDegreeIdAsync(degreeId);
        }

        public async Task<List<CommunityPost>> GetPostsByUserAsync(string userId)
        {
            return await _repository.GetPostsByUserIdAsync(userId);
        }
    }
}
