namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.User
{
    using u_navigator_backend.Domain.Models.User;
    public interface IUndergraduateRepository
    {
        Task AddUndergraduateAsync(Undergraduate student);
        Task<Undergraduate?> GetUndergraduateByUserIdAsync(string userId);
    }
}
