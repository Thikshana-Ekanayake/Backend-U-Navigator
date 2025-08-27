namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.University;

public interface IUniversityRepository
{
    Task<List<Domain.Models.University.University>> GetAllAsync();
    Task<Domain.Models.University.University> GetByIdAsync(string id);
    Task AddAsync(Domain.Models.University.University university);
    Task UpdateAsync(string id, Domain.Models.University.University university);
    Task DeleteAsync(string id);
    Task<IReadOnlyList<Domain.Models.University.University>> GetByIdsAsync(IEnumerable<string> ids);
}