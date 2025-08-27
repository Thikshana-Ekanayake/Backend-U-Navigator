using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.University;

namespace u_navigator_backend.Infrastructure.Repositories.University;

public class UniversityRepository : IUniversityRepository
{
    private readonly IMongoCollection<Domain.Models.University.University> _universities;

    public UniversityRepository(MongoDBContext dbContext)
    {
        _universities = dbContext.Universities;
    }

    public async Task<List<Domain.Models.University.University>> GetAllAsync() =>
        await _universities.Find(_ => true).ToListAsync();

    public async Task<Domain.Models.University.University> GetByIdAsync(string id) =>
        await _universities.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task AddAsync(Domain.Models.University.University university) =>
        await _universities.InsertOneAsync(university);

    public async Task UpdateAsync(string id, Domain.Models.University.University university) =>
        await _universities.ReplaceOneAsync(u => u.Id == id, university);

    public async Task DeleteAsync(string id) =>
        await _universities.DeleteOneAsync(u => u.Id == id);
    
    public async Task<IReadOnlyList<Domain.Models.University.University>> GetByIdsAsync(IEnumerable<string> ids)
    {
        var idList = ids?
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct()
            .ToList() ?? new List<string>();

        if (idList.Count == 0)
            return System.Array.Empty<Domain.Models.University.University>();

        var filter = Builders<Domain.Models.University.University>.Filter.In(u => u.Id, idList);
        var list = await _universities.Find(filter).ToListAsync();
        return list;
    }
}