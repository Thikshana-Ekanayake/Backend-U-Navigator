using MongoDB.Bson;
using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;

namespace u_navigator_backend.Infrastructure.Repositories.Degree;

public class DegreeRepository : IDegreeRepository
{
    private readonly IMongoCollection<Domain.Models.Degree.Degree> _degrees;
    private static readonly Collation Ci = new("en", strength: CollationStrength.Secondary);

    public DegreeRepository(MongoDBContext dbContext)
    {
        _degrees = dbContext.Degrees;

        // Unique on UniCode (case-insensitive)
        var uniCodeKeys = Builders<Domain.Models.Degree.Degree>.IndexKeys
            .Ascending(x => x.UniCode);

        _degrees.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Degree.Degree>(
                uniCodeKeys,
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_degree_uni_code_ci",
                    Collation = Ci
                }
            )
        );

        // Unique on (FacultyId + Name) so one faculty cannot have two degrees with same name
        var facultyNameKeys = Builders<Domain.Models.Degree.Degree>.IndexKeys
            .Ascending(x => x.FacultyId)
            .Ascending(x => x.Name);

        _degrees.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Degree.Degree>(
                facultyNameKeys,
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_degree_faculty_name", // ← kept your existing name
                    Collation = Ci
                }
            )
        );

        // Non-unique helper index on Name
        var nameKeys = Builders<Domain.Models.Degree.Degree>.IndexKeys
            .Ascending(x => x.Name);

        _degrees.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Degree.Degree>(
                nameKeys,
                new CreateIndexOptions
                {
                    Name = "ix_degree_name_ci",
                    Collation = Ci
                }
            )
        );

        // NEW: helper index for cursor pagination (FacultyId asc, CreatedAt desc, Id desc)
        var facCreatedIdx = Builders<Domain.Models.Degree.Degree>.IndexKeys
            .Ascending(x => x.FacultyId)
            .Descending(x => x.CreatedAt)
            .Descending(x => x.Id);

        _degrees.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Degree.Degree>(
                facCreatedIdx,
                new CreateIndexOptions { Name = "ix_degree_facultyid_createdat_id" }
            )
        );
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

    public async Task AddAsync(Domain.Models.Degree.Degree degree)
        => await _degrees.InsertOneAsync(degree);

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

    public async Task<Domain.Models.Degree.Degree?> GetByUniCodeAsync(string uniCode)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.UniCode, uniCode);
        var opts = new FindOptions { Collation = Ci };
        return await _degrees.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<string?> GetIdByUniCodeAsync(string uniCode)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.UniCode, uniCode);
        var opts = new FindOptions { Collation = Ci };
        return await _degrees.Find(filter, opts).Project(x => x.Id).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByUniCodeAsync(string uniCode)
    {
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.Eq(x => x.UniCode, uniCode);
        var count = await _degrees.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
        return count > 0;
    }

    // NEW: Cursor-based pagination: order by CreatedAt desc, then Id desc (seek pagination)
    public async Task<List<Domain.Models.Degree.Degree>> GetByFacultyIdsPagedAsync(
        IEnumerable<string> facultyIds,
        int limit,
        DateTime? afterCreatedAt,
        string? afterId)
    {
        var facList = (facultyIds ?? Array.Empty<string>())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (facList.Count == 0) return new List<Domain.Models.Degree.Degree>();
        if (limit < 1) limit = 1;
        if (limit > 200) limit = 200;

        var builder = Builders<Domain.Models.Degree.Degree>.Filter;
        var filter = builder.In(d => d.FacultyId, facList);

        if (afterCreatedAt.HasValue && !string.IsNullOrEmpty(afterId))
        {
            var created = afterCreatedAt.Value;
            var id = afterId;

            // Sorting is DESC; "after" means older CreatedAt OR (same CreatedAt AND smaller Id)
            var ltCreated = builder.Lt(d => d.CreatedAt, created);
            var eqCreatedAndLtId = builder.And(
                builder.Eq(d => d.CreatedAt, created),
                builder.Lt(d => d.Id, id)
            );

            filter = builder.And(filter, builder.Or(ltCreated, eqCreatedAndLtId));
        }

        var sort = Builders<Domain.Models.Degree.Degree>.Sort
            .Descending(d => d.CreatedAt)
            .Descending(d => d.Id);

        // Project only fields needed for the DTO / mapping
        var projection = Builders<Domain.Models.Degree.Degree>.Projection
            .Include(d => d.Id)
            .Include(d => d.FacultyId)
            .Include(d => d.Name)
            .Include(d => d.UniCode)
            .Include(d => d.Description)
            .Include(d => d.ImageUrl)
            .Include(d => d.OlCriteriaDescription)
            .Include(d => d.AlCriteriaDescription)
            .Include(d => d.CreatedAt)
            .Include(d => d.UpdatedAt);

        return await _degrees
            .Find(filter)
            .Sort(sort)
            .Limit(limit)
            .Project<Domain.Models.Degree.Degree>(projection)
            .ToListAsync();
    }
}