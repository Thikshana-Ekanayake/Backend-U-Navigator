using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Engagement;

namespace u_navigator_backend.Infrastructure.Repositories.Engagement;

public class EngagementRepository : IEngagementRepository
{
    private readonly IMongoCollection<Domain.Models.Engagement.Engagement> _engagements;

    public EngagementRepository(MongoDBContext dbContext)
    {
        _engagements = dbContext.Engagements;

        //index on DegreeId for fast counts
        var idx = Builders<Domain.Models.Engagement.Engagement>.IndexKeys.Ascending(x => x.DegreeId);
        _engagements.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Engagement.Engagement>(idx,
                new CreateIndexOptions { Name = "ix_engagement_degreeid" })
        );

        // Optional helpful index
        var keys = Builders<Domain.Models.Engagement.Engagement>.IndexKeys
            .Ascending(x => x.DegreeId)
            .Ascending(x => x.UndergraduateId);
        _engagements.Indexes.CreateOne(new CreateIndexModel<Domain.Models.Engagement.Engagement>(keys,
            new CreateIndexOptions { Name = "ix_degree_undergraduate" }));
    }

    public async Task<string> CreateAsync(Domain.Models.Engagement.Engagement entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = entity.CreatedAt;
        await _engagements.InsertOneAsync(entity);
        return entity.Id;
    }

    public async Task<List<Domain.Models.Engagement.Engagement>> GetAllAsync()
        => await _engagements.Find(_ => true)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<long> CountByDegreeIdAsync(string degreeId, CancellationToken ct = default)
    {
        degreeId = (degreeId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(degreeId)) return 0;

        var filter = Builders<Domain.Models.Engagement.Engagement>.Filter.Eq(e => e.DegreeId, degreeId);
        return await _engagements.CountDocumentsAsync(filter, cancellationToken: ct);
    }
}