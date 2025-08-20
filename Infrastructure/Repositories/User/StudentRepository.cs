using MongoDB.Driver;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.User;

namespace u_navigator_backend.Infrastructure.Repositories.User
{
    public class StudentRepository : IStudentRepository
    {
        private readonly IMongoCollection<Student> _students;

        public StudentRepository(MongoDBContext dbContext)
        {
            _students = dbContext.Students; // Ensure MongoDBContext exposes this property
        }

        public async Task AddStudentAsync(Student student)
        {
            await _students.InsertOneAsync(student);
        }

        public async Task<Student?> GetStudentByUserIdAsync(string userId)
        {
            return await _students.Find(s => s.UserId == userId).FirstOrDefaultAsync();
        }
    }
}
