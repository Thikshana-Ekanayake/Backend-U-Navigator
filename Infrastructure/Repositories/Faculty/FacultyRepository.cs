using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;

namespace u_navigator_backend.Infrastructure.Repositories.Faculty;

public class FacultyRepository : IFacultyRepository
{
    private readonly IMongoCollection<Domain.Models.Faculty.Faculty> _faculties;

    public FacultyRepository(MongoDBContext dbContext)
    {
        _faculties = dbContext.Faculties;

        // unique (UniversityId, Name)
        var keys = Builders<Domain.Models.Faculty.Faculty>.IndexKeys
            .Ascending(f => f.UniversityId)
            .Ascending(f => f.Name);
        _faculties.Indexes.CreateOne(
            new CreateIndexModel<Domain.Models.Faculty.Faculty>(keys,
                new CreateIndexOptions { Unique = true, Name = "ux_faculty_uni_name" })
        );
    }

    public async Task<Domain.Models.Faculty.Faculty> GetByIdAsync(string id) =>
        await _faculties.Find(f => f.Id == id).FirstOrDefaultAsync();

    //  batch fetch to avoid N+1
    public async Task<List<Domain.Models.Faculty.Faculty>> GetByIdsAsync(IEnumerable<string> ids)
    {
        var list = ids.Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .ToList();
        if (list.Count == 0)
            return new List<Domain.Models.Faculty.Faculty>();

        return await _faculties.Find(f => list.Contains(f.Id)).ToListAsync();
    }

    public async Task<List<string>> GetIdsByUniversityIdAsync(string universityId)
    {
        universityId = (universityId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(universityId))
            return new List<string>();

        return await _faculties
            .Find(f => f.UniversityId == universityId)
            .Project(f => f.Id)
            .ToListAsync();
    }

    public async Task<List<Domain.Models.Faculty.Faculty>> GetByUniversityAsync(string universityId) =>
        await _faculties.Find(f => f.UniversityId == universityId).ToListAsync();

    public async Task AddAsync(Domain.Models.Faculty.Faculty faculty) =>
        await _faculties.InsertOneAsync(faculty);

    public async Task UpdateAsync(string id, Domain.Models.Faculty.Faculty faculty) =>
        await _faculties.ReplaceOneAsync(f => f.Id == id, faculty);

    public async Task DeleteAsync(string id) =>
        await _faculties.DeleteOneAsync(f => f.Id == id);
}