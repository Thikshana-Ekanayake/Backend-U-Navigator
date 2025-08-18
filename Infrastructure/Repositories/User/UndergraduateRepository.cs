using MongoDB.Driver;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.User;

namespace u_navigator_backend.Infrastructure.Repositories.User
{
    public class UndergraduateRepository : IUndergraduateRepository
    {
        private readonly IMongoCollection<Undergraduate> _undergraduates;

        public UndergraduateRepository(MongoDBContext dbContext)
        {
            _undergraduates = dbContext.Undergraduates;
        }

        public async Task AddUndergraduateAsync(Undergraduate undergraduate)
        {
            await _undergraduates.InsertOneAsync(undergraduate);
        }

        public async Task<Undergraduate?> GetUndergraduateByUserIdAsync(string userId)
        {
            return await _undergraduates.Find(s => s.UserId == userId).FirstOrDefaultAsync();
        }
    }

}
