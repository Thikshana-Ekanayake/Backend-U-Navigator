namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;

public interface IDegreeRepository
{
    Task<Domain.Models.Degree.Degree> GetByIdAsync(string id);  // <-- add/keep this

    Task<List<Domain.Models.Degree.Degree>> GetAllAsync();
    Task<List<Domain.Models.Degree.Degree>> GetByFacultyAsync(string facultyId);
    Task<List<Domain.Models.Degree.Degree>> GetByFacultyIdsAsync(IEnumerable<string> facultyIds);
    Task AddAsync(Domain.Models.Degree.Degree degree);
    Task UpdateAsync(string id, Domain.Models.Degree.Degree degree);
    Task DeleteAsync(string id);  
}