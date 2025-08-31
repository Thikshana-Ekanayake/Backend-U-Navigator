using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantComment;

namespace u_navigator_backend.Infrastructure.Repositories.ConsultantComment;

public class ConsultantCommentRepository : IConsultantCommentRepository
{
    private readonly IMongoCollection<Domain.Models.ConsultantComment.ConsultantComment> _consultantComments;

    public ConsultantCommentRepository(MongoDBContext db)
    {
        _consultantComments = db.ConsultantComments;
        
        

        _consultantComments.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Domain.Models.ConsultantComment.ConsultantComment>(
                Builders<Domain.Models.ConsultantComment.ConsultantComment>.IndexKeys.Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_created_at" }),
            new CreateIndexModel<Domain.Models.ConsultantComment.ConsultantComment>(
                Builders<Domain.Models.ConsultantComment.ConsultantComment>.IndexKeys.Ascending(x => x.UserId)
                    .Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_user_created" }),
            new CreateIndexModel<Domain.Models.ConsultantComment.ConsultantComment>(
                Builders<Domain.Models.ConsultantComment.ConsultantComment>.IndexKeys.Ascending(x => x.ConsultantId)
                    .Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_consultant_created" }),
            new CreateIndexModel<Domain.Models.ConsultantComment.ConsultantComment>(
            Builders<Domain.Models.ConsultantComment.ConsultantComment>.IndexKeys.Ascending(x => x.DegreeId).Descending(x => x.CreatedAt),
            new CreateIndexOptions { Name = "ix_degree_created" })
        });
    }

    public async Task<Domain.Models.ConsultantComment.ConsultantComment> CreateAsync(
        Domain.Models.ConsultantComment.ConsultantComment entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = entity.CreatedAt;
        await _consultantComments.InsertOneAsync(entity);
        return entity;
    }

    public async Task<bool> UpdateAsync(string id, Domain.Models.ConsultantComment.ConsultantComment entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        var res = await _consultantComments.ReplaceOneAsync(x => x.Id == id, entity);
        return res.MatchedCount == 1 && res.ModifiedCount == 1;
    }

    public async Task<bool> DeleteAsync(string id)
        => (await _consultantComments.DeleteOneAsync(x => x.Id == id)).DeletedCount == 1;

    public async Task<Domain.Models.ConsultantComment.ConsultantComment?> GetByIdAsync(string id)
        => await _consultantComments.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetAllAsync()
        => await _consultantComments.Find(_ => true).SortByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetByConsultantIdAsync(
        string consultantId)
        => await _consultantComments.Find(x => x.ConsultantId == consultantId).SortByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetByUserIdAsync(string userId)
        => await _consultantComments.Find(x => x.UserId == userId).SortByDescending(x => x.CreatedAt).ToListAsync();
    
    public async Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetByDegreeIdAsync(string degreeId)
        => await _consultantComments
            .Find(x => x.DegreeId == degreeId)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync();
    


}