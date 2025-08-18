using u_navigator_backend.Application.DTOs.Auth;
using u_navigator_backend.Application.Interfaces.Auth;
using u_navigator_backend.Common.Helpers;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.User;

namespace u_navigator_backend.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUndergraduateRepository _undergraduateRepository;
        private readonly IConsultantRepository _consultantRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IUndergraduateRepository undergraduateRepository, IConsultantRepository consultantRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _undergraduateRepository = undergraduateRepository;
            _consultantRepository = consultantRepository;
            _configuration = configuration;
        }

        public async Task<string?> RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(registerDto.Email);
            if (existingUser != null) return null;

            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = PasswordHasher.HashPassword(registerDto.Password),
                Role = registerDto.Role // Ensure DTO includes Role
            };

            await _userRepository.AddUserAsync(user);

            // Store role-specific data and update user with RoleDataId
            if (user.Role == "Undergraduate")
            {
                var undergraduate = new Undergraduate
                {
                    UserId = user.Id,
                    University = registerDto.University!,
                    Degree = registerDto.Degree!
                };
                await _undergraduateRepository.AddUndergraduateAsync(undergraduate);
                user.RoleDataId = undergraduate.Id; // Store reference to Undergraduate data
            }
            else if (user.Role == "Consultant")
            {
                var consultant = new Consultant
                {
                    UserId = user.Id,
                    Expertise = registerDto.Expertise!,
                    YearsOfExperience = registerDto.YearsOfExperience
                };
                await _consultantRepository.AddConsultantAsync(consultant);
                user.RoleDataId = consultant.Id; // Store reference to consultant data
            }

            // Update user document with RoleDataId
            await _userRepository.UpdateUserAsync(user);

            return JwtTokenHelper.GenerateToken(user, _configuration);
        }

        public async Task<string?> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetUserByEmailAsync(loginDto.Email);
            if (user == null || !PasswordHasher.VerifyPassword(loginDto.Password, user.PasswordHash))
                return null;

            return JwtTokenHelper.GenerateToken(user, _configuration);
        }
    }
}
