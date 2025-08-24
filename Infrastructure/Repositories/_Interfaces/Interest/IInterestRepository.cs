namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.Interest;

public interface IInterestRepository
{
    Task<string> CreateAsync(Domain.Models.Interest.Interest entity);
    Task<List<Domain.Models.Interest.Interest>> GetAllAsync();
    Task<List<Domain.Models.Interest.Interest>> GetByStudentIdAsync(string studentId);
    
    // Count interests for a given degree
    Task<long> CountByDegreeIdAsync(string degreeId, CancellationToken ct = default);
}