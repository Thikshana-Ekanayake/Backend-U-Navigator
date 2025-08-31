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

        public async Task<bool> UpdateProfileImageAsync(string userId, string fileId, string contentType, long size, string publicUrl)
        {
            var update = Builders<UserGeneral>.Update
                .Set(x => x.ProfileImageFileId, fileId)
                .Set(x => x.ProfileImageContentType, contentType)
                .Set(x => x.ProfileImageSize, size)
                .Set(x => x.ProfileImageUrl, publicUrl);

            var result = await _usergeneral.UpdateOneAsync(
                Builders<UserGeneral>.Filter.Eq(x => x.UserId, userId),
                update);

            return result.MatchedCount > 0 && result.ModifiedCount > 0;
        }

        // Optional: clear profile image fields
        public async Task<bool> RemoveProfileImageAsync(string userId)
        {
            var update = Builders<UserGeneral>.Update
                .Unset(x => x.ProfileImageFileId)
                .Unset(x => x.ProfileImageContentType)
                .Unset(x => x.ProfileImageSize)
                .Unset(x => x.ProfileImageUrl);

            var result = await _usergeneral.UpdateOneAsync(
                Builders<UserGeneral>.Filter.Eq(x => x.UserId, userId),
                update);

            return result.MatchedCount > 0 && result.ModifiedCount > 0;
        }



    }
}
