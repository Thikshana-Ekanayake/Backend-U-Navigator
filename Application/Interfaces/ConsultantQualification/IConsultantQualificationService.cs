using u_navigator_backend.Application.DTOs.ConsultantQualification;

namespace u_navigator_backend.Application.Interfaces.ConsultantQualification;

public interface IConsultantQualificationService
{
    Task<ConsultantQualificationDto> CreateAsync(CreateConsultantQualificationDto dto);
    Task<bool> UpdateAsync(string id, UpdateConsultantQualificationDto dto);
    Task<bool> DeleteAsync(string id);
    Task<ConsultantQualificationDto?> GetByIdAsync(string id);
    Task<List<ConsultantQualificationDto>> GetAllAsync();
    Task<List<ConsultantQualificationDto>> GetByConsultantIdAsync(string consultantId);
}