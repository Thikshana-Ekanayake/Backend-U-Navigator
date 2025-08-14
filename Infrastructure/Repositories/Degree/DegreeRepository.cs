using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;

namespace u_navigator_backend.Infrastructure.Repositories.Degree;

public class DegreeRepository: IDegreeRepository
{
    private readonly IMongoCollection<Domain.Models.Degree.Degree> _degrees;

    public DegreeRepository(MongoDBContext dbContext)
    {
        _degrees = dbContext.Degrees;

        var keys = Builders<Domain.Models.Degree.Degree>.IndexKeys
            .Ascending(d => d.FacultyId)
            .Ascending(d => d.Name);

        _degrees.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Degree.Degree>(keys, new CreateIndexOptions { Unique = true, Name = "ux_degree_faculty_name" })
        );
    }

    public async Task<Domain.Models.Degree.Degree> GetByIdAsync(string id) =>
        await _degrees.Find(d => d.Id == id).FirstOrDefaultAsync();  // <-- implementation

    public async Task<List<Domain.Models.Degree.Degree>> GetAllAsync() =>
        await _degrees.Find(FilterDefinition<Domain.Models.Degree.Degree>.Empty).ToListAsync();

    public async Task<List<Domain.Models.Degree.Degree>> GetByFacultyAsync(string facultyId) =>
        await _degrees.Find(d => d.FacultyId == facultyId).ToListAsync();

    // For "by university" lookups
    public async Task<List<Domain.Models.Degree.Degree>> GetByFacultyIdsAsync(IEnumerable<string> facultyIds)
    {
        var ids = facultyIds?.ToList() ?? new List<string>();
        if (ids.Count == 0) return new List<Domain.Models.Degree.Degree>();
        var filter = Builders<Domain.Models.Degree.Degree>.Filter.In(d => d.FacultyId, ids);
        return await _degrees.Find(filter).ToListAsync();
    }

    public async Task AddAsync(Domain.Models.Degree.Degree degree) =>
        await _degrees.InsertOneAsync(degree);

    public async Task UpdateAsync(string id, Domain.Models.Degree.Degree degree) =>
        await _degrees.ReplaceOneAsync(d => d.Id == id, degree);

    public async Task DeleteAsync(string id) =>
        await _degrees.DeleteOneAsync(d => d.Id == id);

}