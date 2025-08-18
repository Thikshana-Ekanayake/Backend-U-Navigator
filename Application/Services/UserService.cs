using u_navigator_backend.Domain.Models;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.User;
using u_navigator_backend.Application.Interfaces.Auth;

namespace u_navigator_backend.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUndergraduateRepository _undergraduateRepository;
        private readonly IConsultantRepository _consultantRepository;

        public UserService(IUserRepository userRepository, IUndergraduateRepository undergraduateRepository, IConsultantRepository consultantRepository)
        {
            _userRepository = userRepository;
            _undergraduateRepository = undergraduateRepository;
            _consultantRepository = consultantRepository;
        }

        public async Task<object?> GetUserByIdAsync(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return null;

            if (user.Role == "Undergraduate")
            {
                var undergraduate = await _undergraduateRepository.GetUndergraduateByUserIdAsync(userId);
                return new { user, undergraduate };
            }
            else if (user.Role == "Consultant")
            {
                var consultant = await _consultantRepository.GetConsultantByUserIdAsync(userId);
                return new { user, consultant };
            }

            return user;
        }
    }
}
