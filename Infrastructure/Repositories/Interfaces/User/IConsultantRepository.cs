namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.User
{
    using u_navigator_backend.Domain.Models.User;
    public interface IConsultantRepository
    {
        Task AddConsultantAsync(Consultant consultant);
        Task<Consultant?> GetConsultantByUserIdAsync(string userId);

    }
}
