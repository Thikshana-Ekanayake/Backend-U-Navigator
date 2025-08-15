using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;

namespace u_navigator_backend.Infrastructure.Repositories.Subject;

public class SubjectRepository:ISubjectRepository
{
    private readonly IMongoCollection<u_navigator_backend.Domain.Models.Subject.Subject> _subjects;

    public SubjectRepository(MongoDBContext dbContext)
    {
        _subjects = dbContext.Subjects; // from resultData DB in your context
    }

    public async Task<List<u_navigator_backend.Domain.Models.Subject.Subject>> GetAllAsync() =>
        await _subjects.Find(FilterDefinition<u_navigator_backend.Domain.Models.Subject.Subject>.Empty).ToListAsync();

    public async Task<u_navigator_backend.Domain.Models.Subject.Subject> GetByIdAsync(string id) =>
        await _subjects.Find(s => s.Id == id).FirstOrDefaultAsync();

    public Task AddAsync(u_navigator_backend.Domain.Models.Subject.Subject subject) =>
        _subjects.InsertOneAsync(subject);

    public Task UpdateAsync(string id, u_navigator_backend.Domain.Models.Subject.Subject subject) =>
        _subjects.ReplaceOneAsync(s => s.Id == id, subject);

    public Task DeleteAsync(string id) =>
        _subjects.DeleteOneAsync(s => s.Id == id);

}