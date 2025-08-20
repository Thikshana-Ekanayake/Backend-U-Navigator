using u_navigator_backend.Domain.Models;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.User;
using u_navigator_backend.Application.Interfaces.Auth;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.User;

namespace u_navigator_backend.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserGeneralRepository _userGeneralRepository;
        private readonly IUndergraduateRepository _undergraduateRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IConsultantRepository _consultantRepository;

        public UserService(IUserRepository userRepository,IUserGeneralRepository userGeneralRepository ,IUndergraduateRepository undergraduateRepository,IStudentRepository studentRepository ,IConsultantRepository consultantRepository)
        {
            _userRepository = userRepository;
            _userGeneralRepository = userGeneralRepository;
            _undergraduateRepository = undergraduateRepository;
            _studentRepository = studentRepository;
            _consultantRepository = consultantRepository;
        }

        public async Task<object?> GetUserByIdAsync(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return null;

            var userGeneral = await _userGeneralRepository.GetUserGeneralByUserIdAsync(userId);
            if (userGeneral == null) return null;

            if (user.Role == "Undergraduate")
            {
                var undergraduate = await _undergraduateRepository.GetUndergraduateByUserIdAsync(userId);
                return new { user, userGeneral, undergraduate };
            }
            else if (user.Role == "Consultant")
            {
                var consultant = await _consultantRepository.GetConsultantByUserIdAsync(userId);
                return new { user, userGeneral, consultant };
            }
            else if (user.Role == "Student")
            {
                var student = await _studentRepository.GetStudentByUserIdAsync(userId);
                return new { user, userGeneral, student };
            }

            return user;
        }
    }
}
