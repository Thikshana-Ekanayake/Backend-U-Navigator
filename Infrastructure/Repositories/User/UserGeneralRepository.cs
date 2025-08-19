using u_navigator_backend.Domain.Models.User;
using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.User;

namespace u_navigator_backend.Infrastructure.Repositories.User
{
    public class UserGeneralRepository : IUserGeneralRepository
    {
        private readonly IMongoCollection<UserGeneral> _usergeneral;

        public UserGeneralRepository(MongoDBContext dbContext)
        {
            _usergeneral = dbContext.UsersGeneral;
        }

        public async Task AddUserGeneralAsync(UserGeneral usergeneral)
        {
            await _usergeneral.InsertOneAsync(usergeneral);
        }

        public async Task<UserGeneral?> GetUserGeneralByUserIdAsync(string userId)
        {
            return await _usergeneral.Find(s => s.UserId == userId).FirstOrDefaultAsync();
        }


    }
}
