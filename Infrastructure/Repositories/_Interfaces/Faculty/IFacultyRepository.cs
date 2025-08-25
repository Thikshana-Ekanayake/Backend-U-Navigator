namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;

public interface IFacultyRepository
{
    Task<Domain.Models.Faculty.Faculty> GetByIdAsync(string id);
    Task<List<Domain.Models.Faculty.Faculty>> GetByUniversityAsync(string universityId);
    Task AddAsync(Domain.Models.Faculty.Faculty faculty);
    Task UpdateAsync(string id, Domain.Models.Faculty.Faculty faculty);
    Task DeleteAsync(string id);
    
    //  batch fetch for scalability when mapping large degree lists
    Task<List<Domain.Models.Faculty.Faculty>> GetByIdsAsync(IEnumerable<string> ids);
    
    // Get all Faculty IDs for a given University
    Task<List<string>> GetIdsByUniversityIdAsync(string universityId);
}