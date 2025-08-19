using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Student;

namespace u_navigator_backend.Infrastructure.Repositories.Student;

public class StudentRepository : IStudentRepository
{
    private readonly IMongoCollection<Domain.Models.User.Student> _students;

    public StudentRepository(MongoDBContext dbContext)
    {
        _students = dbContext.Students;

        // Helpful indexes
        var idxs = new[]
        {
            new CreateIndexModel<Domain.Models.User.Student>(Builders<Domain.Models.User.Student>.IndexKeys.Ascending(s => s.UserId)),
            new CreateIndexModel<Domain.Models.User.Student>(Builders<Domain.Models.User.Student>.IndexKeys.Ascending(s => s.StreamId)),
            new CreateIndexModel<Domain.Models.User.Student>(Builders<Domain.Models.User.Student>.IndexKeys.Ascending(s => s.DistrictId)),
            // Prevent multiple student rows for the same user (optional—enable if your business rule requires 1:1)
            // new CreateIndexModel<Student>(Builders<Student>.IndexKeys.Ascending(s => s.UserId), new CreateIndexOptions { Unique = true, Name = "ux_student_user" })
        };
        _students.Indexes.CreateMany(idxs);
    }

    public async Task<Domain.Models.User.Student> CreateAsync(Domain.Models.User.Student student)
    {
        await _students.InsertOneAsync(student);
        return student;
    }

    public async Task<Domain.Models.User.Student?> GetByIdAsync(string id)
    {
        return await _students.Find(s => s.Id == id).FirstOrDefaultAsync();
    }

    public async Task<List<Domain.Models.User.Student>> GetAllAsync()
    {
        return await _students.Find(_ => true).ToListAsync();
    }

    public async Task UpdateAsync(string id, Domain.Models.User.Student student)
    {
        await _students.ReplaceOneAsync(s => s.Id == id, student);
    }

    public async Task DeleteAsync(string id)
    {
        await _students.DeleteOneAsync(s => s.Id == id);
    }
}