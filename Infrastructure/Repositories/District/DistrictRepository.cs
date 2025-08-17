using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.District;

namespace u_navigator_backend.Infrastructure.Repositories.District;

public class DistrictRepository:IDistrictRepository
{
    private readonly IMongoCollection<Domain.Models.District.District> _districts;
    private static readonly Collation Ci = new("en", strength: CollationStrength.Secondary);

    public DistrictRepository(MongoDBContext dbContext)
    {
        _districts = dbContext.Districts;

        // Unique index on metacode (case-insensitive)
        var metaKeys = Builders<Domain.Models.District.District>.IndexKeys.Ascending(x => x.MetaCode);
        _districts.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.District.District>(
                metaKeys,
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_district_metacode_ci",
                    Collation = Ci
                }
            )
        );

        // Optional helper index on name (case-insensitive)
        var nameKeys = Builders<Domain.Models.District.District>.IndexKeys.Ascending(x => x.Name);
        _districts.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.District.District>(
                nameKeys,
                new CreateIndexOptions
                {
                    Name = "ix_district_name_ci",
                    Collation = Ci
                }
            )
        );
    }

    public async Task<string> CreateAsync(Domain.Models.District.District entity)
    {
        await _districts.InsertOneAsync(entity);
        return entity.Id;
    }

    public async Task<Domain.Models.District.District?> GetByIdAsync(string id)
    {
        var filter = Builders<Domain.Models.District.District>.Filter.Eq(x => x.Id, id);
        return await _districts.Find(filter).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<Domain.Models.District.District?> GetByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<Domain.Models.District.District>.Filter.Eq(x => x.MetaCode, metaCode);
        var opts = new FindOptions { Collation = Ci };
        return await _districts.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<Domain.Models.District.District>> GetAllAsync(int skip = 0, int limit = 100)
    {
        var opts = new FindOptions { Collation = Ci };
        return await _districts
            .Find(Builders<Domain.Models.District.District>.Filter.Empty, opts)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync();
    }

    public async Task<bool> ExistsByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<Domain.Models.District.District>.Filter.Eq(x => x.MetaCode, metaCode);
        var count = await _districts.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
        return count > 0;
    }

    public async Task<string?> GetIdByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<Domain.Models.District.District>.Filter.Eq(x => x.MetaCode, metaCode);
        var opts = new FindOptions { Collation = Ci };
        return await _districts.Find(filter, opts).Project(x => x.Id).Limit(1).FirstOrDefaultAsync();
    }
    
    public async Task<(int inserted, int failed)> BulkInsertIgnoreDuplicatesAsync(List<Domain.Models.District.District> entities)
    {
        if (entities == null || entities.Count == 0) return (0, 0);

        try
        {
            await _districts.InsertManyAsync(entities as IEnumerable<Domain.Models.District.District>, new InsertManyOptions { IsOrdered = false });
            return (entities.Count, 0); // all good
        }
        catch (MongoBulkWriteException<Domain.Models.District.District> ex)
        {
            var inserted = (int)ex.Result.InsertedCount;
            var failed = ex.WriteErrors?.Count ?? 0; // typically duplicate key due to unique metacode
            return (inserted, failed);
        }
    }

}
