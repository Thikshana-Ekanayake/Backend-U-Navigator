namespace u_navigator_backend.Infrastructure.Repositories._Interfaces.ZScore;

public interface IZScoreRepository
{
    Task<Domain.Models.ZScore.ZScore> CreateAsync(Domain.Models.ZScore.ZScore entity);
    Task<Domain.Models.ZScore.ZScore?> GetByIdAsync(string id);

    // Optional paging; supports filters by codes and year
    Task<List<Domain.Models.ZScore.ZScore>> GetAllAsync(
        string? districtMetaCode = null,
        string? degreeUniCode = null,
        int? year =  null,
        int skip = 0,
        int limit = 100);

    Task<bool> UpdateAsync(Domain.Models.ZScore.ZScore entity);
    Task<bool> DeleteAsync(string id);

    // Helpers for POST by codes
    Task<(string DistrictId, string DegreeId)> ResolveIdsAsync(string districtMetaCode, string degreeUniCode);

    // Optional: check duplicate triplet
    Task<bool> TripletExistsAsync(string districtId, string degreeId, int year, string? excludeId = null);
    
    Task<List<Domain.Models.ZScore.ZScore>> GetByDegreeIdAsync(
        string degreeId,
        int skip = 0,
        int limit = 100);
}