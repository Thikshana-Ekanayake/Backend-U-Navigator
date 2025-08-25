namespace u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;

public interface IDegreeRepository
{
    Task<Domain.Models.Degree.Degree> GetByIdAsync(string id);

    Task<List<Domain.Models.Degree.Degree>> GetAllAsync();
    Task<List<Domain.Models.Degree.Degree>> GetByFacultyAsync(string facultyId);
    Task AddAsync(Domain.Models.Degree.Degree degree);
    Task UpdateAsync(string id, Domain.Models.Degree.Degree degree);
    Task DeleteAsync(string id);

    // NEW (for Criteria lookups)
    Task<Domain.Models.Degree.Degree?> GetByUniCodeAsync(string uniCode);
    Task<string?> GetIdByUniCodeAsync(string uniCode);
    Task<bool> ExistsByUniCodeAsync(string uniCode);
    
    Task<List<Domain.Models.Degree.Degree>> GetByFacultyIdsAsync(IEnumerable<string> facultyIds);
    // Cursor-based pagination across multiple faculties
    Task<List<Domain.Models.Degree.Degree>> GetByFacultyIdsPagedAsync(
        IEnumerable<string> facultyIds,
        int limit,
        DateTime? afterCreatedAt,
        string? afterId);
}