namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;

public interface IFacultyRepository
{
    Task<Domain.Models.Faculty.Faculty> GetByIdAsync(int id);
    Task<IEnumerable<Domain.Models.Faculty.Faculty>> GetByUniversityAsync(int universityId);
    Task<Domain.Models.Faculty.Faculty> AddAsync(Domain.Models.Faculty.Faculty faculty);
    Task UpdateAsync(Domain.Models.Faculty.Faculty faculty);
    Task DeleteAsync(Domain.Models.Faculty.Faculty faculty);
}