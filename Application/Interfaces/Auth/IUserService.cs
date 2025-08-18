using u_navigator_backend.Domain.Models.User;

namespace u_navigator_backend.Application.Interfaces.Auth
{
    public interface IUserService
    {
        Task<object?> GetUserByIdAsync(string userId);
    }
}
