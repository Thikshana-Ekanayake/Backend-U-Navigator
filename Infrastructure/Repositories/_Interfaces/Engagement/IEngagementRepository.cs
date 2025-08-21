namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.Engagement;

public interface IEngagementRepository
{
    public Task<string> CreateAsync(Domain.Models.Engagement.Engagement entity);
    Task<List<Domain.Models.Engagement.Engagement>> GetAllAsync();
}