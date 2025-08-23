namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantQualification;

public interface IConsultantQualificationRepository
{
    Task<string> CreateAsync(Domain.Models.ConsultantQualification.ConsultantQualification entity);
    Task<bool> UpdateAsync(string id, Domain.Models.ConsultantQualification.ConsultantQualification entity);
    Task<bool> DeleteAsync(string id);
    Task<Domain.Models.ConsultantQualification.ConsultantQualification?> GetByIdAsync(string id);
    Task<List<Domain.Models.ConsultantQualification.ConsultantQualification>> GetAllAsync();
    Task<List<Domain.Models.ConsultantQualification.ConsultantQualification>> GetByConsultantIdAsync(string consultantId);
}