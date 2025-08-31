namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantComment;

public interface IConsultantCommentRepository
{
    Task<Domain.Models.ConsultantComment.ConsultantComment> CreateAsync(Domain.Models.ConsultantComment.ConsultantComment entity);
    Task<bool> UpdateAsync(string id, Domain.Models.ConsultantComment.ConsultantComment entity);
    Task<bool> DeleteAsync(string id);
    Task<Domain.Models.ConsultantComment.ConsultantComment?> GetByIdAsync(string id);
    Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetAllAsync();
    Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetByConsultantIdAsync(string consultantId);
    Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetByUserIdAsync(string userId);
    Task<List<Domain.Models.ConsultantComment.ConsultantComment>> GetByDegreeIdAsync(string degreeId);


}