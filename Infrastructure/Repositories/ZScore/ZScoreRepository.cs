using MongoDB.Bson;
using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ZScore;

namespace u_navigator_backend.Infrastructure.Repositories.ZScore;

public class ZScoreRepository : IZScoreRepository
{
    private readonly IMongoCollection<Domain.Models.ZScore.ZScore> _zscores;
    private readonly IMongoCollection<Domain.Models.District.District> _districts;
    private readonly IMongoCollection<Domain.Models.Degree.Degree> _degrees;

    // Case-insensitive collation for code lookups
    private static readonly Collation _ci = new("en", strength: CollationStrength.Secondary);

    public ZScoreRepository(MongoDBContext db)
    {
        _zscores = db.ZScores;
        _districts = db.Districts;
        _degrees = db.Degrees;

        // ---- Indexes on ZScores (and optional unique triplet) ----
        _zscores.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Domain.Models.ZScore.ZScore>(
                Builders<Domain.Models.ZScore.ZScore>.IndexKeys.Ascending(z => z.Year)),
            new CreateIndexModel<Domain.Models.ZScore.ZScore>(
                Builders<Domain.Models.ZScore.ZScore>.IndexKeys.Ascending(z => z.DistrictId)),
            new CreateIndexModel<Domain.Models.ZScore.ZScore>(
                Builders<Domain.Models.ZScore.ZScore>.IndexKeys.Ascending(z => z.DegreeId)),
            new CreateIndexModel<Domain.Models.ZScore.ZScore>(
                Builders<Domain.Models.ZScore.ZScore>.IndexKeys
                    .Ascending(z => z.DistrictId).Ascending(z => z.DegreeId).Ascending(z => z.Year),
                new CreateIndexOptions { Unique = false, Name = "ix_zscore_district_degree_year" })
            // If you want to strictly prevent duplicates, set Unique = true above.
        });

        // Index code fields on source collections (with collation)
        _districts.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.District.District>(
                Builders<Domain.Models.District.District>.IndexKeys.Ascending(d => d.MetaCode),
                new CreateIndexOptions { Name = "ix_district_metacode", Collation = _ci }
            )
        );
        _degrees.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Degree.Degree>(
                Builders<Domain.Models.Degree.Degree>.IndexKeys.Ascending(g => g.UniCode),
                new CreateIndexOptions { Name = "ix_degree_unicode", Collation = _ci }
            )
        );
    }

    public async Task<Domain.Models.ZScore.ZScore> CreateAsync(Domain.Models.ZScore.ZScore entity)
    {
        await _zscores.InsertOneAsync(entity);
        return entity;
    }

    public async Task<Domain.Models.ZScore.ZScore?> GetByIdAsync(string id)
    {
        return await _zscores.Find(x => x.Id == id).Limit(1).FirstOrDefaultAsync();
    }

    // GET with optional filters (typed-only): resolve codes -> IDs, then filter by IDs
    public async Task<List<Domain.Models.ZScore.ZScore>> GetAllAsync(
        string? districtMetaCode = null,
        string? degreeUniCode = null,
        int? year = null,
        int skip = 0,
        int limit = 100)
    {
        var filters = new List<FilterDefinition<Domain.Models.ZScore.ZScore>>();

        if (!string.IsNullOrWhiteSpace(districtMetaCode))
        {
            var dId = await _districts
                .Find(d => d.MetaCode == districtMetaCode,
                    new FindOptions { Collation = _ci })
                .Project(d => d.Id)
                .Limit(1)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(dId)) return new(); // no matches
            filters.Add(Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(z => z.DistrictId, dId));
        }

        if (!string.IsNullOrWhiteSpace(degreeUniCode))
        {
            var gId = await _degrees
                .Find(g => g.UniCode == degreeUniCode, new FindOptions { Collation = _ci })
                .Project(g => g.Id)
                .Limit(1)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(gId)) return new();
            filters.Add(Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(z => z.DegreeId, gId));
        }

        if (year is not null)
            filters.Add(Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(z => z.Year, year.Value));

        var filter = filters.Count == 0
            ? Builders<Domain.Models.ZScore.ZScore>.Filter.Empty
            : Builders<Domain.Models.ZScore.ZScore>.Filter.And(filters);

        return await _zscores
            .Find(filter)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync();
    }
    
    public async Task<List<Domain.Models.ZScore.ZScore>> GetByDegreeIdAsync(
        string degreeId, int skip = 0, int limit = 100)
    {
        var filter = Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(z => z.DegreeId, degreeId);

        // Sort to make results deterministic/useful:
        // 1) Newest year first
        // 2) Then most recently created (in case multiples exist per year)
        return await _zscores
            .Find(filter)
            .SortByDescending(z => z.Year)
            .ThenByDescending(z => z.CreatedAt)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(Domain.Models.ZScore.ZScore entity)
    {
        var filter = Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(x => x.Id, entity.Id);
        var opts = new FindOneAndReplaceOptions<Domain.Models.ZScore.ZScore>
        {
            ReturnDocument = ReturnDocument.After,
            IsUpsert = false
        };
        var replaced = await _zscores.FindOneAndReplaceAsync(filter, entity, opts);
        return replaced is not null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _zscores.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<(string DistrictId, string DegreeId)> ResolveIdsAsync(string districtMetaCode,
        string degreeUniCode)
    {
        var dId = await _districts
            .Find(d => d.MetaCode == districtMetaCode,
                new FindOptions { Collation = _ci })
            .Project(d => d.Id)
            .Limit(1)
            .FirstOrDefaultAsync();
        if (string.IsNullOrEmpty(dId))
            throw new KeyNotFoundException($"District with metacode '{districtMetaCode}' not found.");

        var gId = await _degrees
            .Find(g => g.UniCode == degreeUniCode, new FindOptions { Collation = _ci })
            .Project(g => g.Id)
            .Limit(1)
            .FirstOrDefaultAsync();
        if (string.IsNullOrEmpty(gId))
            throw new KeyNotFoundException($"Degree with uni_code '{degreeUniCode}' not found.");

        return (dId, gId);
    }

    public async Task<bool> TripletExistsAsync(string districtId, string degreeId, int year, string? excludeId = null)
    {
        var and = new List<FilterDefinition<Domain.Models.ZScore.ZScore>>
        {
            Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(z => z.DistrictId, districtId),
            Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(z => z.DegreeId, degreeId),
            Builders<Domain.Models.ZScore.ZScore>.Filter.Eq(z => z.Year, year),
        };
        if (!string.IsNullOrWhiteSpace(excludeId))
            and.Add(Builders<Domain.Models.ZScore.ZScore>.Filter.Ne(z => z.Id, excludeId));

        var filter = Builders<Domain.Models.ZScore.ZScore>.Filter.And(and);
        var count = await _zscores.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
        return count > 0;
    }
}