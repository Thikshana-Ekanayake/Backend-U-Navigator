using u_navigator_backend.Application.DTOs.Auth;

namespace u_navigator_backend.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<string?> RegisterAsync(RegisterDto registerDto);
        Task<string?> LoginAsync(LoginDto loginDto);
    }
}
