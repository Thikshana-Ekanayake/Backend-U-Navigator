namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.User
{
    using u_navigator_backend.Domain.Models.User;
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User> GetByIdAsync(string id);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user); // Add Update Method
    }
}
