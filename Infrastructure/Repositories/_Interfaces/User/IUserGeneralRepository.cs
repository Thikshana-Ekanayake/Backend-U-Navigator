using u_navigator_backend.Domain.Models.User;

namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.User
{
    public interface IUserGeneralRepository
    {
        Task AddUserGeneralAsync(UserGeneral usergeneral);
        Task<UserGeneral?> GetUserGeneralByUserIdAsync(string userId);
    }
}
