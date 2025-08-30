using u_navigator_backend.Application.DTOs.ConsultantComment;

namespace u_navigator_backend.Application.Interfaces.ConsultantComment;

public interface IConsultantCommentService
{
    Task<ConsultantCommentDto> CreateAsync(CreateConsultantCommentDto dto);
    Task<bool> UpdateAsync(string id, UpdateConsultantCommentDto dto);
    Task<bool> DeleteAsync(string id);
    Task<ConsultantCommentDto?> GetByIdAsync(string id);
    Task<List<ConsultantCommentDto>> GetAllAsync();
    Task<List<ConsultantCommentDto>> GetByConsultantIdAsync(string consultantId);
    Task<List<ConsultantCommentDto>> GetByUserIdAsync(string userId);
    Task<List<ConsultantCommentDto>> GetByDegreeIdAsync(string degreeId);
}