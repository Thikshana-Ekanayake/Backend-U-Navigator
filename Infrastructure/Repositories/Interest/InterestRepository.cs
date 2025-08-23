using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Interest;

namespace u_navigator_backend.Infrastructure.Repositories.Interest;

public class InterestRepository : IInterestRepository
{
    private readonly IMongoCollection<Domain.Models.Interest.Interest> _interests;

    public InterestRepository(MongoDBContext dbContext)
    {
        _interests = dbContext.Interests;

        var keys = Builders<Domain.Models.Interest.Interest>.IndexKeys
            .Ascending(x => x.StudentId)
            .Ascending(x => x.DegreeId);
        _interests.Indexes.CreateOne(new CreateIndexModel<Domain.Models.Interest.Interest>(keys,
            new CreateIndexOptions { Name = "ix_student_degree" }));
    }

    public async Task<string> CreateAsync(Domain.Models.Interest.Interest entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = entity.CreatedAt;
        await _interests.InsertOneAsync(entity);
        return entity.Id;
    }
    

    public async Task<List<Domain.Models.Interest.Interest>> GetAllAsync()
        => await _interests.Find(_ => true)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<List<Domain.Models.Interest.Interest>> GetByStudentIdAsync(string studentId)
        => await _interests.Find(x => x.StudentId == studentId)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync();
}

