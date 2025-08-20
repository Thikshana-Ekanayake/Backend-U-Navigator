namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.StudentSubjectResult;

public interface IStudentSubjectResultRepository
{
    Task<string> CreateAsync(Domain.Models.StudentSubjectResult.StudentSubjectResult entity);
    Task<bool> UpdateAsync(string id, Domain.Models.StudentSubjectResult.StudentSubjectResult entity);
    Task<bool> DeleteAsync(string id);
    Task<Domain.Models.StudentSubjectResult.StudentSubjectResult?> GetByIdAsync(string id);
    Task<List<Domain.Models.StudentSubjectResult.StudentSubjectResult>> GetByStudentIdAsync(string studentId);
}