using u_navigator_backend.Application.DTOs.Criteria;
using u_navigator_backend.Application.Interfaces.Criteria;
using u_navigator_backend.Domain.Models.Criteria;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Criteria;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Result;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;

namespace u_navigator_backend.Application.Services;

public class CriteriaService : ICriteriaService
{
    private readonly ICriteriaRepository _criteriaRepo;
    private readonly ISubjectRepository _subjectRepo;
    private readonly IDegreeRepository _degreeRepo;
    private readonly IResultsRepository _resultsRepo;

    public CriteriaService(
        ICriteriaRepository criteriaRepo,
        ISubjectRepository subjectRepo,
        IDegreeRepository degreeRepo,
        IResultsRepository resultsRepo)
    {
        _criteriaRepo = criteriaRepo;
        _subjectRepo = subjectRepo;
        _degreeRepo = degreeRepo;
        _resultsRepo = resultsRepo;
    }

    public async Task<CriteriaDto> CreateAsync(CreateCriteriaDto dto)
    {
        var subjMeta = (dto.SubjectMetaCode ?? string.Empty).Trim();
        var degUni = (dto.DegreeUniCode ?? string.Empty).Trim(); // CHANGED
        var resMeta = (dto.ResultMetaCode ?? string.Empty).Trim();

        var subjectId = await _subjectRepo.GetIdByMetaCodeAsync(subjMeta)
                        ?? throw new InvalidOperationException($"Subject meta code '{subjMeta}' not found.");
        var degreeId = await _degreeRepo.GetIdByUniCodeAsync(degUni)
                       ?? throw new InvalidOperationException($"Degree uni_code '{degUni}' not found.");
        var resultId = await _resultsRepo.GetIdByMetaCodeAsync(resMeta)
                       ?? throw new InvalidOperationException($"Result meta code '{resMeta}' not found.");

        if (await _criteriaRepo.ExistsAsync(subjectId, degreeId, resultId))
            throw new InvalidOperationException(
                $"Criteria already exists for subject='{subjMeta}', degreeUni='{degUni}', result='{resMeta}'.");

        var now = DateTime.UtcNow;
        var entity = new Criteria
        {
            SubjectId = subjectId,
            DegreeId = degreeId,
            ResultId = resultId,
            IsMandatory = dto.IsMandatory,
            CreatedAt = now,
            UpdatedAt = now
        };

        var id = await _criteriaRepo.CreateAsync(entity);
        entity.Id = id;
        return await MapAsync(entity);
    }

    public async Task<CriteriaDto?> GetByIdAsync(string id)
    {
        var e = await _criteriaRepo.GetByIdAsync(id);
        return e is null ? null : await MapAsync(e);
    }

    public async Task<IReadOnlyList<CriteriaDto>> GetAllAsync(int skip = 0, int limit = 100)
    {
        var list = await _criteriaRepo.GetAllAsync(skip, Math.Clamp(limit, 1, 500));
        var mapped = await Task.WhenAll(list.Select(MapAsync));
        return mapped;
    }

    public async Task<CriteriaDto?> UpdateAsync(string id, UpdateCriteriaDto dto)
    {
        var existing = await _criteriaRepo.GetByIdAsync(id);
        if (existing is null) return null;

        var subjMeta = (dto.SubjectMetaCode ?? string.Empty).Trim();
        var degUni = (dto.DegreeUniCode ?? string.Empty).Trim(); // CHANGED
        var resMeta = (dto.ResultMetaCode ?? string.Empty).Trim();

        var subjectId = await _subjectRepo.GetIdByMetaCodeAsync(subjMeta)
                        ?? throw new InvalidOperationException($"Subject meta code '{subjMeta}' not found.");
        var degreeId = await _degreeRepo.GetIdByUniCodeAsync(degUni)
                       ?? throw new InvalidOperationException($"Degree uni_code '{degUni}' not found.");
        var resultId = await _resultsRepo.GetIdByMetaCodeAsync(resMeta)
                       ?? throw new InvalidOperationException($"Result meta code '{resMeta}' not found.");

        if (await _criteriaRepo.ExistsAsync(subjectId, degreeId, resultId, excludeId: id))
            throw new InvalidOperationException(
                $"Another record already has subject='{subjMeta}', degreeUni='{degUni}', result='{resMeta}'.");

        existing.SubjectId = subjectId;
        existing.DegreeId = degreeId;
        existing.ResultId = resultId;
        existing.IsMandatory = dto.IsMandatory;
        existing.UpdatedAt = DateTime.UtcNow;

        var ok = await _criteriaRepo.UpdateAsync(existing);
        return ok ? await MapAsync(existing) : null;
    }

    public Task<bool> DeleteAsync(string id) => _criteriaRepo.DeleteAsync(id);

    public async Task<IReadOnlyList<CriteriaDto>> GetByDegreeUniCodeAsync(string degreeUniCode, int skip = 0,
        int limit = 100)
    {
        var degUni = (degreeUniCode ?? string.Empty).Trim();
        var degreeId = await _degreeRepo.GetIdByUniCodeAsync(degUni)
                       ?? throw new InvalidOperationException($"Degree uni_code '{degUni}' not found.");

        var list = await _criteriaRepo.GetByDegreeIdAsync(degreeId, skip, Math.Clamp(limit, 1, 500));
        var mapped = await Task.WhenAll(list.Select(MapAsync));
        return mapped;
    }

    public async Task<IReadOnlyList<CriteriaDto>> GetBySubjectMetaAsync(string subjectMetaCode, int skip = 0,
        int limit = 100)
    {
        var subjMeta = (subjectMetaCode ?? string.Empty).Trim();
        var subjectId = await _subjectRepo.GetIdByMetaCodeAsync(subjMeta)
                        ?? throw new InvalidOperationException($"Subject meta code '{subjMeta}' not found.");

        var list = await _criteriaRepo.GetBySubjectIdAsync(subjectId, skip, Math.Clamp(limit, 1, 500));
        var mapped = await Task.WhenAll(list.Select(MapAsync));
        return mapped;
    }
    
    public async Task<IReadOnlyList<CriteriaDto>> GetByDegreeIdAsync(string degreeId, int skip = 0, int limit = 100)
    {
        var degId = (degreeId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(degId))
            throw new InvalidOperationException("DegreeId is required.");

        var list = await _criteriaRepo.GetByDegreeIdAsync(degId, skip, Math.Clamp(limit, 1, 500));
        var mapped = await Task.WhenAll(list.Select(MapAsync));
        return mapped;
    }
    

    private async Task<CriteriaDto> MapAsync(Criteria e)
    {
        var subjTask = _subjectRepo.GetByIdAsync(e.SubjectId);
        var degTask = _degreeRepo.GetByIdAsync(e.DegreeId);
        var resTask = _resultsRepo.GetByIdAsync(e.ResultId);

        await Task.WhenAll(subjTask, degTask, resTask);

        var subj = subjTask.Result;
        var deg = degTask.Result;
        var res = resTask.Result;

        return new CriteriaDto
        {
            Id = e.Id,

            SubjectId = e.SubjectId,
            SubjectMetaCode = subj?.MetaCode ?? string.Empty,
            SubjectName = subj?.Name ?? string.Empty,         
            SubjectType = subj?.SubjectType ?? string.Empty, 

            DegreeId = e.DegreeId,
            DegreeUniCode = deg?.UniCode ?? string.Empty, // CHANGED

            ResultId = e.ResultId,
            ResultMetaCode = res?.MetaCode ?? string.Empty,

            IsMandatory = e.IsMandatory,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        };
    }
}