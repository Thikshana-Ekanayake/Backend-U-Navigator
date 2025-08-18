using MongoDB.Driver;
using u_navigator_backend.Domain.Models.Posts;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Posts;

namespace u_navigator_backend.Infrastructure.Repositories.Posts
{
    public class CommunityPostRepository : ICommunityPostRepository
    {
        private readonly IMongoCollection<CommunityPost> _communityPosts;

        public CommunityPostRepository(MongoDBContext dbContext)
        {
            _communityPosts = dbContext.CommunityPosts;
        }

        public async Task AddPostAsync(CommunityPost post)
        {
            await _communityPosts.InsertOneAsync(post);
        }

        public async Task<List<CommunityPost>> GetPostsByDegreeIdAsync(string degreeId)
        {
            return await _communityPosts.Find(p => p.DegreeId == degreeId).ToListAsync();
        }

        public async Task<List<CommunityPost>> GetPostsByUserIdAsync(string userId)
        {
            return await _communityPosts.Find(p => p.UserId == userId).ToListAsync();
        }
    }
}
