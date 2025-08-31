using MongoDB.Driver;
using u_navigator_backend.Domain.Models.Stream;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;

namespace u_navigator_backend.Infrastructure.Repositories.Subject;

public class SubjectRepository : ISubjectRepository
{
    private readonly IMongoCollection<Domain.Models.Subject.Subject> _subjects;

    // Case-insensitive collation
    private static readonly Collation Ci = new("en", strength: CollationStrength.Secondary);

    public SubjectRepository(MongoDBContext dbContext)
    {
        _subjects = dbContext.Subjects;

        // Unique index on MetaCode
        var metaCodeKeys = Builders<Domain.Models.Subject.Subject>.IndexKeys.Ascending(s => s.MetaCode);
        _subjects.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Subject.Subject>(
                metaCodeKeys,
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_subject_metaCode",
                    Collation = Ci
                }
            )
        );

        // Helpful index on Name
        var nameKeys = Builders<Domain.Models.Subject.Subject>.IndexKeys.Ascending(s => s.Name);
        _subjects.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Subject.Subject>(
                nameKeys,
                new CreateIndexOptions
                {
                    Name = "ix_subject_name_ci",
                    Collation = Ci
                }
            )
        );
    }

    public async Task<string> CreateAsync(Domain.Models.Subject.Subject subject)
    {
        await _subjects.InsertOneAsync(subject);
        return subject.Id;
    }

    public async Task<Domain.Models.Subject.Subject?> GetByIdAsync(string id)
    {
        var filter = Builders<Domain.Models.Subject.Subject>.Filter.Eq(s => s.Id, id);
        var opts = new FindOptions { Collation = Ci };
        return await _subjects.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<Domain.Models.Subject.Subject?>> GetByIdsAsync(IEnumerable<string> ids)
    {
        var idList = ids.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        if (idList.Count == 0) return new List<Domain.Models.Subject.Subject?>();
        var filter = Builders<Domain.Models.Subject.Subject?>.Filter.In(s => s.Id, idList);
        return await _subjects.Find(filter).ToListAsync();
    }

    public async Task<Domain.Models.Subject.Subject?> GetByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<Domain.Models.Subject.Subject>.Filter.Eq(s => s.MetaCode, metaCode);
        var opts = new FindOptions { Collation = Ci };
        return await _subjects.Find(filter, opts).Limit(1).FirstOrDefaultAsync();
    }

    public async Task<List<Domain.Models.Subject.Subject>> GetAllAsync(int skip = 0, int limit = 100)
    {
        var opts = new FindOptions { Collation = Ci };
        return await _subjects
            .Find(Builders<Domain.Models.Subject.Subject>.Filter.Empty, opts)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(Domain.Models.Subject.Subject subject)
    {
        var filter = Builders<Domain.Models.Subject.Subject>.Filter.Eq(s => s.Id, subject.Id);
        var opts = new FindOneAndReplaceOptions<Domain.Models.Subject.Subject>
        {
            Collation = Ci,
            ReturnDocument = ReturnDocument.After,
            IsUpsert = false
        };
        var replaced = await _subjects.FindOneAndReplaceAsync(filter, subject, opts);
        return replaced is not null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var filter = Builders<Domain.Models.Subject.Subject>.Filter.Eq(s => s.Id, id);
        var delOpts = new DeleteOptions { Collation = Ci };
        var result = await _subjects.DeleteOneAsync(filter, delOpts);
        return result.DeletedCount > 0;
    }

    public async Task<string?> GetIdByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<Domain.Models.Subject.Subject>.Filter.Eq(s => s.MetaCode, metaCode);
        var opts = new FindOptions { Collation = Ci };
        return await _subjects
            .Find(filter, opts)
            .Limit(1)
            .Project(s => s.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByMetaCodeAsync(string metaCode)
    {
        var filter = Builders<Domain.Models.Subject.Subject>.Filter.Eq(s => s.MetaCode, metaCode);
        var countOpts = new CountOptions { Collation = Ci, Limit = 1 };
        var count = await _subjects.CountDocumentsAsync(filter, countOpts);
        return count > 0;
    }
}