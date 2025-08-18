using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Criteria;

namespace u_navigator_backend.Infrastructure.Repositories.Criteria;

public class CriteriaRepository : ICriteriaRepository
{
    private readonly IMongoCollection<Domain.Models.Criteria.Criteria> _criteria;

    public CriteriaRepository(MongoDBContext dbContext)
    {
        _criteria = dbContext.Criteria;

        // Unique compound index on (subject_id, degree_id, result_id)
        var keys = Builders<Domain.Models.Criteria.Criteria>.IndexKeys
            .Ascending(x => x.SubjectId)
            .Ascending(x => x.DegreeId)
            .Ascending(x => x.ResultId);

        _criteria.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Criteria.Criteria>(
                keys,
                new CreateIndexOptions { Unique = true, Name = "ux_criteria_subject_degree_result" }
            )
        );
    }

    public async Task<string> CreateAsync(Domain.Models.Criteria.Criteria entity)
    {
        await _criteria.InsertOneAsync(entity);
        return entity.Id;
    }

    public async Task<Domain.Models.Criteria.Criteria?> GetByIdAsync(string id)
    {
        var filter = Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.Id, id);
        return await _criteria.Find(filter).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<Domain.Models.Criteria.Criteria>> GetAllAsync(int skip = 0, int limit = 100)
    {
        return await _criteria
            .Find(Builders<Domain.Models.Criteria.Criteria>.Filter.Empty)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(Domain.Models.Criteria.Criteria entity)
    {
        var filter = Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.Id, entity.Id);
        var opts = new FindOneAndReplaceOptions<Domain.Models.Criteria.Criteria>
        {
            ReturnDocument = ReturnDocument.After,
            IsUpsert = false
        };
        var replaced = await _criteria.FindOneAndReplaceAsync(filter, entity, opts);
        return replaced is not null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var filter = Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.Id, id);
        var res = await _criteria.DeleteOneAsync(filter);
        return res.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string subjectId, string degreeId, string resultId, string? excludeId = null)
    {
        var filter = Builders<Domain.Models.Criteria.Criteria>.Filter.And(
            Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.SubjectId, subjectId),
            Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.DegreeId, degreeId),
            Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.ResultId, resultId)
        );

        if (!string.IsNullOrWhiteSpace(excludeId))
        {
            filter = Builders<Domain.Models.Criteria.Criteria>.Filter.And(
                filter,
                Builders<Domain.Models.Criteria.Criteria>.Filter.Ne(x => x.Id, excludeId)
            );
        }

        var count = await _criteria.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
        return count > 0;
    }

    public async Task<List<Domain.Models.Criteria.Criteria>> GetByDegreeIdAsync(string degreeId, int skip = 0,
        int limit = 100)
    {
        var filter = Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.DegreeId, degreeId);
        return await _criteria.Find(filter).Skip(skip).Limit(limit).ToListAsync();
    }

    public async Task<List<Domain.Models.Criteria.Criteria>> GetBySubjectIdAsync(string subjectId, int skip = 0,
        int limit = 100)
    {
        var filter = Builders<Domain.Models.Criteria.Criteria>.Filter.Eq(x => x.SubjectId, subjectId);
        return await _criteria.Find(filter).Skip(skip).Limit(limit).ToListAsync();
    }
}