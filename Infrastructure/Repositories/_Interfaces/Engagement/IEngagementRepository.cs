namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.Engagement;

public interface IEngagementRepository
{
    public Task<string> CreateAsync(Domain.Models.Engagement.Engagement entity);
    Task<List<Domain.Models.Engagement.Engagement>> GetAllAsync();
    
    // Count engagements for a given degree
    Task<long> CountByDegreeIdAsync(string degreeId, CancellationToken ct = default);
}