using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Reaction;

namespace u_navigator_backend.Infrastructure.Repositories.Reaction;

public class ReactionRepository : IReactionRepository
{
    private readonly IMongoCollection<Domain.Models.Reaction.Reaction> _reactions;

    public ReactionRepository(MongoDBContext db)
    {
        _reactions = db.Reactions;

        _reactions.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_created_at" }),
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Ascending(x => x.UserId)
                    .Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_user_created" }),
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Ascending(x => x.PostId)
                    .Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_post_created" }),
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Ascending(x => x.CommentId)
                    .Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_comment_created" }),
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Ascending(x => x.ConsultantCommentId)
                    .Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_consultant_comment_created" }),

            // query by PostId (count reactions per post)
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Ascending(x => x.PostId),
                new CreateIndexOptions { Name = "ix_post" }),

            // query by UserId (optional: "all reactions by a user")
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Ascending(x => x.UserId)
                    .Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_user_created" }),

            // fallback sort index
            new CreateIndexModel<Domain.Models.Reaction.Reaction>(
                Builders<Domain.Models.Reaction.Reaction>.IndexKeys.Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_created_at" })
        });
    }

    public async Task<Domain.Models.Reaction.Reaction> CreateAsync(Domain.Models.Reaction.Reaction entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = entity.CreatedAt;
        await _reactions.InsertOneAsync(entity);
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
        => (await _reactions.DeleteOneAsync(x => x.Id == id)).DeletedCount == 1;

    public async Task<Domain.Models.Reaction.Reaction?> GetByIdAsync(string id)
        => await _reactions.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task<List<Domain.Models.Reaction.Reaction>> GetAllAsync()
        => await _reactions.Find(_ => true).SortByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<List<Domain.Models.Reaction.Reaction>> GetByUserIdAsync(string userId)
        => await _reactions.Find(x => x.UserId == userId).SortByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<List<Domain.Models.Reaction.Reaction>> GetByPostIdAsync(string postId)
        => await _reactions.Find(x => x.PostId == postId).SortByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<List<Domain.Models.Reaction.Reaction>> GetByCommentIdAsync(string commentId)
        => await _reactions.Find(x => x.CommentId == commentId).SortByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<List<Domain.Models.Reaction.Reaction>> GetByConsultantCommentIdAsync(string consultantCommentId)
        => await _reactions.Find(x => x.ConsultantCommentId == consultantCommentId).SortByDescending(x => x.CreatedAt)
            .ToListAsync();
    
 
}