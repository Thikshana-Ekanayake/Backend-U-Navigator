using MongoDB.Driver;
using u_navigator_backend.Domain.Models.Result;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Result;

namespace u_navigator_backend.Infrastructure.Repositories.Result;

public class ResultsRepository : IResultsRepository
{
    private readonly IMongoCollection<EResults> _results;

    // Case-insensitive (English) collation
    private static readonly Collation _ci = new("en", strength: CollationStrength.Secondary);

    public ResultsRepository(MongoDBContext dbContext)
    {
        _results = dbContext.Results; 

        // Unique index on MetaCode (case-insensitive)
        var metaCodeKeys = Builders<EResults>.IndexKeys.Ascending(x => x.MetaCode);
        _results.Indexes.CreateOne(new CreateIndexModel<EResults>(
            metaCodeKeys,
            new CreateIndexOptions { Unique = true, Name = "ux_result_metacode", Collation = _ci }
        ));

        // Helpful index on Name (case-insensitive)
        var nameKeys = Builders<EResults>.IndexKeys.Ascending(x => x.Name);
        _results.Indexes.CreateOne(new CreateIndexModel<EResults>(
            nameKeys,
            new CreateIndexOptions { Name = "ix_result_name_ci", Collation = _ci }
        ));
    }

    public async Task<string> CreateAsync(EResults entity)
    {
        await _results.InsertOneAsync(entity);
        return entity.Id;
    }

    public async Task<EResults?> GetByIdAsync(string id)
    {
        var filter = Builders<EResults>.Filter.Eq(x => x.Id, id);
        var opts = new FindOptions { Collation = _ci }; 
        return await _results.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<EResults>> GetByIdsAsync(IEnumerable<string> ids)
    {
        var idList = ids.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        if (idList.Count == 0) return new List<EResults>();
        var filter = Builders<EResults>.Filter.In(r => r.Id, idList);
        return await _results.Find(filter).ToListAsync();
    }

    public async Task<EResults?> GetByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<EResults>.Filter.Eq(x => x.MetaCode, metaCode);
        var opts = new FindOptions { Collation = _ci }; 
        return await _results.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<EResults>> GetAllAsync(int skip = 0, int limit = 100)
    {
        var opts = new FindOptions { Collation = _ci }; 
        return await _results
            .Find(Builders<EResults>.Filter.Empty, opts)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(EResults entity)
    {
        var filter = Builders<EResults>.Filter.Eq(x => x.Id, entity.Id);
        var opts = new FindOneAndReplaceOptions<EResults>
        {
            ReturnDocument = ReturnDocument.After,
            IsUpsert = false,
            Collation = _ci
        };
        var replaced = await _results.FindOneAndReplaceAsync(filter, entity, opts);
        return replaced is not null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var filter = Builders<EResults>.Filter.Eq(x => x.Id, id);
        var delOpts = new DeleteOptions { Collation = _ci };
        var res = await _results.DeleteOneAsync(filter, delOpts);
        return res.DeletedCount > 0;
    }

    public async Task<string?> GetIdByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<EResults>.Filter.Eq(x => x.MetaCode, metaCode);
        var opts = new FindOptions { Collation = _ci }; 
        return await _results
            .Find(filter, opts)
            .Project(x => x.Id)
            .Limit(1)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<EResults>.Filter.Eq(x => x.MetaCode, metaCode);
        var countOpts = new CountOptions { Limit = 1 /* Collation optional */ };
        var count = await _results.CountDocumentsAsync(filter, countOpts);
        return count > 0;
    }
}