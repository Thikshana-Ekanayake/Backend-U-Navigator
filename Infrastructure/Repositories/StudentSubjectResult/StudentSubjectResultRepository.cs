using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.StudentSubjectResult;

namespace u_navigator_backend.Infrastructure.Repositories.StudentSubjectResult;

public class StudentSubjectResultRepository : IStudentSubjectResultRepository
{
    private readonly IMongoCollection<Domain.Models.StudentSubjectResult.StudentSubjectResult> _studentSubjectResults;

    public StudentSubjectResultRepository(MongoDBContext dbContext)
    {
        _studentSubjectResults = dbContext.StudentSubjectResults;
    }

    public async Task<string> CreateAsync(Domain.Models.StudentSubjectResult.StudentSubjectResult entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = entity.CreatedAt;
        await _studentSubjectResults.InsertOneAsync(entity);
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(string id, Domain.Models.StudentSubjectResult.StudentSubjectResult entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        var res = await _studentSubjectResults.ReplaceOneAsync(x => x.Id == id, entity);
        return res.MatchedCount == 1 && res.ModifiedCount == 1;
    }

    public async Task<bool> DeleteAsync(string id)
        => (await _studentSubjectResults.DeleteOneAsync(x => x.Id == id)).DeletedCount == 1;

    public async Task<Domain.Models.StudentSubjectResult.StudentSubjectResult?> GetByIdAsync(string id)
        => await _studentSubjectResults.Find(x => x.Id == id).FirstOrDefaultAsync();
    
    public async Task<List<Domain.Models.StudentSubjectResult.StudentSubjectResult>> GetByStudentIdAsync(string studentId)
    {
        return await _studentSubjectResults.Find(x => x.StudentId == studentId)
            .SortByDescending(x => x.CreatedAt) // optional: newest first
            .ToListAsync();
    }
}