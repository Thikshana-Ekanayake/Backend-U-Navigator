using u_navigator_backend.Application.DTOs.Interest;

namespace u_navigator_backend.Application.Interfaces.Interest;

public interface IInterestService
{
    Task<InterestDto> CreateAsync(CreateInterestDto dto);
    Task<List<InterestDto>> GetAllAsync();
    Task<List<InterestDto>> GetByStudentIdAsync(string studentId);
}