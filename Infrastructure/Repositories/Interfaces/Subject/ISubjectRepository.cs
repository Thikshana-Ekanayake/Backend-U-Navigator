namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;

public interface ISubjectRepository
{
    Task<List<u_navigator_backend.Domain.Models.Subject.Subject>> GetAllAsync();
    Task<u_navigator_backend.Domain.Models.Subject.Subject> GetByIdAsync(string id);
    Task AddAsync(u_navigator_backend.Domain.Models.Subject.Subject subject);
    Task UpdateAsync(string id, u_navigator_backend.Domain.Models.Subject.Subject subject);
    Task DeleteAsync(string id);
}