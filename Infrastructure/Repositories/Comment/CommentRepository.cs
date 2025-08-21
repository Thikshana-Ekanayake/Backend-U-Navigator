using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Comment;

namespace u_navigator_backend.Infrastructure.Repositories.Comment;

public class CommentRepository : ICommentRepository
{
    private readonly IMongoCollection<Domain.Models.Comment.Comment> _comments;

    public CommentRepository(MongoDBContext dbContext)
    {
        _comments = dbContext.Comments;
    }

    public async Task<Domain.Models.Comment.Comment> CreateAsync(Domain.Models.Comment.Comment entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        await _comments.InsertOneAsync(entity);
        return entity;
    }

    public async Task<bool> UpdateAsync(string id, Domain.Models.Comment.Comment entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        var result = await _comments.ReplaceOneAsync(c => c.Id == id, entity);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _comments.DeleteOneAsync(c => c.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<Domain.Models.Comment.Comment?> GetByIdAsync(string id) =>
        await _comments.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task<List<Domain.Models.Comment.Comment>> GetAllAsync() =>
        await _comments.Find(_ => true).ToListAsync();

    public async Task<List<Domain.Models.Comment.Comment>> GetByPostIdAsync(string postId) =>
        await _comments.Find(c => c.PostId == postId).ToListAsync();
    
    public async Task<List<Domain.Models.Comment.Comment>> GetByUserIdAsync(string userId)
        => await _comments.Find(x => x.UserId == userId)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync();
}