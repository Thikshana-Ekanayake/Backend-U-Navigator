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

            _communityPosts.Indexes.CreateMany(new[]
            {
                new CreateIndexModel<CommunityPost>(
                    Builders<CommunityPost>.IndexKeys.Descending(x => x.CreatedAt),
                    new CreateIndexOptions { Name = "ix_created_at" }),
                new CreateIndexModel<CommunityPost>(
                    Builders<CommunityPost>.IndexKeys.Ascending(x => x.UserId).Descending(x => x.CreatedAt),
                    new CreateIndexOptions { Name = "ix_user_created" }),
                new CreateIndexModel<CommunityPost>(
                    Builders<CommunityPost>.IndexKeys.Ascending(x => x.DegreeId).Descending(x => x.CreatedAt),
                    new CreateIndexOptions { Name = "ix_degree_created" }),
                
                
            });
        }

        public async Task<string> CreateAsync(CommunityPost entity)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = entity.CreatedAt;
            await _communityPosts.InsertOneAsync(entity);
            return entity.Id;
        }

        public async Task<List<CommunityPost>> GetAllAsync()
            => await _communityPosts.Find(_ => true).SortByDescending(x => x.CreatedAt).ToListAsync();

        public async Task<List<CommunityPost>> GetByUserIdAsync(string userId)
            => await _communityPosts.Find(x => x.UserId == userId).SortByDescending(x => x.CreatedAt).ToListAsync();

        public async Task<CommunityPost?> GetByIdAsync(string id)
            => await _communityPosts.Find(x => x.Id == id).FirstOrDefaultAsync();
        
        public async Task<List<CommunityPost>> GetByDegreeIdAsync(string degreeId)
            => await _communityPosts
                .Find(x => x.DegreeId == degreeId)
                .SortByDescending(x => x.CreatedAt)
                .ToListAsync();
    }
}
