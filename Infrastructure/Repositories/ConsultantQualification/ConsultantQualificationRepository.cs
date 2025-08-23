using MongoDB.Driver;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.ConsultantQualification;

namespace u_navigator_backend.Infrastructure.Repositories.ConsultantQualification;

public class ConsultantQualificationRepository:IConsultantQualificationRepository
{
    private readonly IMongoCollection<Domain.Models.ConsultantQualification.ConsultantQualification> _consultantQualifications;

    public ConsultantQualificationRepository(MongoDBContext dbContext)
    {
        _consultantQualifications = dbContext.ConsultantQualifications;
    }

    public async Task<string> CreateAsync(Domain.Models.ConsultantQualification.ConsultantQualification entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = entity.CreatedAt;
        await _consultantQualifications.InsertOneAsync(entity);
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(string id, Domain.Models.ConsultantQualification.ConsultantQualification entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        var res = await _consultantQualifications.ReplaceOneAsync(x => x.Id == id, entity);
        return res.MatchedCount == 1 && res.ModifiedCount == 1;
    }

    public async Task<bool> DeleteAsync(string id)
        => (await _consultantQualifications.DeleteOneAsync(x => x.Id == id)).DeletedCount == 1;

    public async Task<Domain.Models.ConsultantQualification.ConsultantQualification?> GetByIdAsync(string id)
        => await _consultantQualifications.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task<List<Domain.Models.ConsultantQualification.ConsultantQualification>> GetAllAsync()
        => await _consultantQualifications.Find(_ => true).SortByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<List<Domain.Models.ConsultantQualification.ConsultantQualification>> GetByConsultantIdAsync(string consultantId)
        => await _consultantQualifications.Find(x => x.ConsultantId == consultantId)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync();
}