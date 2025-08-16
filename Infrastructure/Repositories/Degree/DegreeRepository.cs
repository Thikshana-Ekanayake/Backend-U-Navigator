using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;

namespace u_navigator_backend.Infrastructure.Repositories.Degree;

public class DegreeRepository : IDegreeRepository
{
    private readonly IMongoCollection<Domain.Models.Degree.Degree> _degrees;
    private static readonly Collation _ci = new("en", strength: CollationStrength.Secondary);

    public DegreeRepository(MongoDBContext dbContext)
    {
        _degrees = dbContext.Degrees;

        // Unique index on UniCode (case-insensitive)
        var uniCodeKeys = Builders<Domain.Models.Degree.Degree>.IndexKeys.Ascending(x => x.UniCode);
        _degrees.Indexes.CreateOne(new CreateIndexModel<Domain.Models.Degree.Degree>(
            uniCodeKeys,
            new CreateIndexOptions { Unique = true, Name = "ux_degree_unicode_ci", Collation = _ci }
        ));

        // Useful index on Name (optional)
        var nameKeys = Builders<Domain.Models.Degree.Degree>.IndexKeys.Ascending(x => x.Name);
        _degrees.Indexes.CreateOne(new CreateIndexModel<Domain.Models.Degree.Degree>(
            nameKeys,
            new CreateIndexOptions { Name = "ix_degree_name_ci", Collation = _ci }
        ));
    }

    public async Task<Domain.Models.Degree.Degree> GetByIdAsync(string id)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.Id, id);
        return await _degrees.Find(filter).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<Domain.Models.Degree.Degree>> GetAllAsync()
        => await _degrees.Find(Builders<Domain.Models.Degree.Degree>.Filter.Empty).ToListAsync();

    public async Task<List<Domain.Models.Degree.Degree>> GetByFacultyAsync(string facultyId)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.FacultyId, facultyId);
        return await _degrees.Find(filter).ToListAsync();
    }

    public async Task<List<Domain.Models.Degree.Degree>> GetByFacultyIdsAsync(IEnumerable<string> facultyIds)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.In(x => x.FacultyId, facultyIds);
        return await _degrees.Find(filter).ToListAsync();
    }

    public async Task AddAsync(Domain.Models.Degree.Degree degree) => await _degrees.InsertOneAsync(degree);

    public async Task UpdateAsync(string id, Domain.Models.Degree.Degree degree)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.Id, id);
        await _degrees.ReplaceOneAsync(filter, degree);
    }

    public async Task DeleteAsync(string id)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.Id, id);
        await _degrees.DeleteOneAsync(filter);
    }

    // ----  unicode helpers ----
    public async Task<Domain.Models.Degree.Degree?> GetByUniCodeAsync(string uniCode)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.UniCode, uniCode);
        var opts = new FindOptions { Collation = _ci };
        return await _degrees.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<string?> GetIdByUniCodeAsync(string uniCode)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.UniCode, uniCode);
        var opts = new FindOptions { Collation = _ci };
        return await _degrees.Find(filter, opts).Project(x => x.Id).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByUniCodeAsync(string uniCode)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.UniCode, uniCode);
        var count = await _degrees.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
        return count > 0;
    }
}