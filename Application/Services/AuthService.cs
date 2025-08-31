using u_navigator_backend.Application.DTOs.Auth;
using u_navigator_backend.Application.Interfaces.Auth;
using u_navigator_backend.Common.Helpers;
using u_navigator_backend.Domain.Models.User;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.User;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.User;

namespace u_navigator_backend.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserGeneralRepository _userGeneralRepository;
        private readonly IUndergraduateRepository _undergraduateRepository;
        private readonly IConsultantRepository _consultantRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IUserGeneralRepository userGeneralRepository, IUndergraduateRepository undergraduateRepository, IConsultantRepository consultantRepository, IStudentRepository studentRepository ,IConfiguration configuration)
        {
            _userRepository = userRepository;
            _userGeneralRepository = userGeneralRepository;
            _undergraduateRepository = undergraduateRepository;
            _consultantRepository = consultantRepository;
            _studentRepository = studentRepository;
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

            var usergeneral = new UserGeneral
            {
                UserId = user.Id,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                ContactNumber = registerDto.ContactNumber,
                DateOfBirth = registerDto.DateOfBirth,
                NIC = registerDto.NIC,
            };

            await _userGeneralRepository.AddUserGeneralAsync(usergeneral);



            // Store role-specific data and update user with RoleDataId
            if (user.Role == "Undergraduate")
            {
                var undergraduate = new Undergraduate
                {
                    UserId = user.Id,
                    UniversityId = registerDto.UniversityId!,
                    DegreeId = registerDto.DegreeId!,
                    FacultyId = registerDto.FacultyId!,
                    UniversityEmail = registerDto.UniversityEmail!
                    
                };
                await _undergraduateRepository.AddUndergraduateAsync(undergraduate);
                user.RoleDataId = undergraduate.Id; // Store reference to Undergraduate data
            }
            else if (user.Role == "Consultant")
            {
                var consultant = new Consultant
                {
                    UserId = user.Id,
                    ConsultantUniversityId = registerDto.ConsultantUniversityId!,
                    ConsultantUniversityMail = registerDto.ConsultantUniversityMail!
                };
                await _consultantRepository.AddConsultantAsync(consultant);
                user.RoleDataId = consultant.Id; // Store reference to consultant data
            }

            else if (user.Role == "Student")
            {
               var student = new Student
                {
                    UserId = user.Id,
                    StreamId = registerDto.StreamId!,
                    DistrictId = registerDto.DistrictId!,
                    ZScore = registerDto.ZScore,
                };
                await _studentRepository.AddStudentAsync(student);
                user.RoleDataId = student.Id; // Store reference to student data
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
