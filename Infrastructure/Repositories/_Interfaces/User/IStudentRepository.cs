namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.User
{
    using u_navigator_backend.Domain.Models.User;
    public interface IStudentRepository
        {
            Task AddStudentAsync(Student student);
            Task<Student?> GetStudentByUserIdAsync(string userId);
        }
}