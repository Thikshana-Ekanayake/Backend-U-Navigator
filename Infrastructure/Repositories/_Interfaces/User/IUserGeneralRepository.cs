using u_navigator_backend.Domain.Models.User;

namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.User
{
    public interface IUserGeneralRepository
    {
        Task AddUserGeneralAsync(UserGeneral usergeneral);
        Task<UserGeneral?> GetUserGeneralByUserIdAsync(string userId);

        // + new
        Task<bool> UpdateProfileImageAsync(
            string userId,
            string fileId,
            string contentType,
            long size,
            string publicUrl);

        // + optional remove method if you want DELETE support
        Task<bool> RemoveProfileImageAsync(string userId);
    }

}
