using MongoDB.Driver;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Infrastructure.Repositories.Interfaces;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.User;

namespace u_navigator_backend.Infrastructure.Repositories.User
{
    public class ConsultantRepository : IConsultantRepository
    {
        private readonly IMongoCollection<Consultant> _consultants;

        public ConsultantRepository(MongoDBContext dbContext)
        {
            _consultants = dbContext.Consultants;
        }

        public async Task AddConsultantAsync(Consultant consultant)
        {
            await _consultants.InsertOneAsync(consultant);
        }

        public async Task<Consultant?> GetConsultantByUserIdAsync(string userId)
        {
            return await _consultants.Find(c => c.UserId == userId).FirstOrDefaultAsync();
        }
    }
}
