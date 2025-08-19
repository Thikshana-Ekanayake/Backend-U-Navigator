namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.Student;

public interface IStudentRepository
{
    Task<Domain.Models.User.Student> CreateAsync(Domain.Models.User.Student student);
    Task<Domain.Models.User.Student?> GetByIdAsync(string id);
    Task<List<Domain.Models.User.Student>> GetAllAsync();
    Task UpdateAsync(string id, Domain.Models.User.Student student);
    Task DeleteAsync(string id);
}