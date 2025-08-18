using u_navigator_backend.Application.DTOs.SubjectStream;
using u_navigator_backend.Application.Interfaces.SubjectStream;
using u_navigator_backend.Domain.Models.SubjectStream;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Stream;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.SubjectStream;

namespace u_navigator_backend.Application.Services;

public class SubjectStreamService : ISubjectStreamService
{
    private readonly ISubjectRepository _subjectRepo;
    private readonly IStreamsRepository _streamRepo;
    private readonly ISubjectStreamRepository _ssRepo;

    public SubjectStreamService(
        ISubjectRepository subjectRepo,
        IStreamsRepository streamRepo,
        ISubjectStreamRepository ssRepo)
    {
        _subjectRepo = subjectRepo;
        _streamRepo = streamRepo;
        _ssRepo = ssRepo;
    }

    // -------------------------
    // CRUD
    // -------------------------

    public async Task<SubjectStreamDto> CreateAsync(CreateSubjectStreamDto dto)
    {
        var subjMeta = (dto.SubjectMetaCode ?? string.Empty).Trim();
        var strmMeta = (dto.StreamMetaCode ?? string.Empty).Trim();

        var subjectId = await _subjectRepo.GetIdByMetaCodeAsync(subjMeta)
                        ?? throw new InvalidOperationException($"Subject meta code '{subjMeta}' not found.");

        var streamId = await _streamRepo.GetIdByMetaCodeAsync(strmMeta)
                       ?? throw new InvalidOperationException($"Stream meta code '{strmMeta}' not found.");

        if (await _ssRepo.PairExistsAsync(subjectId, streamId))
            throw new InvalidOperationException($"Pair already exists (subject='{subjMeta}', stream='{strmMeta}').");

        var now = DateTime.UtcNow;
        var entity = new SubjectStream
        {
            SubjectId = subjectId,
            StreamId = streamId,
            CreatedAt = now,
            UpdatedAt = now
        };

        var id = await _ssRepo.CreateAsync(entity);
        entity.Id = id;

        return await MapAsync(entity);
    }

    public async Task<SubjectStreamDto?> GetByIdAsync(string id)
    {
        var e = await _ssRepo.GetByIdAsync(id);
        return e is null ? null : await MapAsync(e);
    }

    public async Task<IReadOnlyList<SubjectStreamDto>> GetAllAsync(int skip = 0, int limit = 100)
    {
        var list = await _ssRepo.GetAllAsync(skip, Math.Clamp(limit, 1, 500));
        var mapped = await Task.WhenAll(list.Select(MapAsync));
        return mapped;
    }

    public async Task<SubjectStreamDto?> UpdateAsync(string id, UpdateSubjectStreamDto dto)
    {
        var existing = await _ssRepo.GetByIdAsync(id);
        if (existing is null) return null;

        var subjMeta = (dto.SubjectMetaCode ?? string.Empty).Trim();
        var strmMeta = (dto.StreamMetaCode ?? string.Empty).Trim();

        var subjectId = await _subjectRepo.GetIdByMetaCodeAsync(subjMeta)
                        ?? throw new InvalidOperationException($"Subject meta code '{subjMeta}' not found.");

        var streamId = await _streamRepo.GetIdByMetaCodeAsync(strmMeta)
                       ?? throw new InvalidOperationException($"Stream meta code '{strmMeta}' not found.");

        if (await _ssRepo.PairExistsAsync(subjectId, streamId, excludeId: id))
            throw new InvalidOperationException(
                $"Another record already has subject='{subjMeta}', stream='{strmMeta}'.");

        existing.SubjectId = subjectId;
        existing.StreamId = streamId;
        existing.UpdatedAt = DateTime.UtcNow;

        var ok = await _ssRepo.UpdateAsync(existing);
        return ok ? await MapAsync(existing) : null;
    }

    public Task<bool> DeleteAsync(string id) => _ssRepo.DeleteAsync(id);

    // -------------------------
    // Extra lookups
    // -------------------------

    public async Task<IReadOnlyList<SubjectBriefDto>> GetSubjectsByStreamMetaAsync(string streamMetaCode)
    {
        var streamMeta = (streamMetaCode ?? string.Empty).Trim();
        var streamId = await _streamRepo.GetIdByMetaCodeAsync(streamMeta)
                       ?? throw new InvalidOperationException($"Stream meta code '{streamMeta}' not found.");

        var subjectIds = await _ssRepo.GetSubjectIdsByStreamIdAsync(streamId);
        var results = new List<SubjectBriefDto>(subjectIds.Count);

        foreach (var sid in subjectIds)
        {
            var subj = await _subjectRepo.GetByIdAsync(sid);
            if (subj is null) continue;

            results.Add(new SubjectBriefDto
            {
                Id = subj.Id,
                MetaCode = subj.MetaCode,
                Name = subj.Name
            });
        }

        return results;
    }

    public async Task<IReadOnlyList<StreamBriefDto>> GetStreamsBySubjectMetaAsync(string subjectMetaCode)
    {
        var subjectMeta = (subjectMetaCode ?? string.Empty).Trim();
        var subjectId = await _subjectRepo.GetIdByMetaCodeAsync(subjectMeta)
                        ?? throw new InvalidOperationException($"Subject meta code '{subjectMeta}' not found.");

        var streamIds = await _ssRepo.GetStreamIdsBySubjectIdAsync(subjectId);
        var results = new List<StreamBriefDto>(streamIds.Count);

        foreach (var sid in streamIds)
        {
            var stream = await _streamRepo.GetByIdAsync(sid);
            if (stream is null) continue;

            results.Add(new StreamBriefDto
            {
                Id = stream.Id,
                MetaCode = stream.MetaCode,
                Name = stream.Name
            });
        }

        return results;
    }

    // -------------------------
    // Bulk create
    // -------------------------

    public async Task<BulkCreateSubjectStreamResultDto> BulkCreateAsync(BulkCreateSubjectStreamDto dto)
    {
        var result = new BulkCreateSubjectStreamResultDto
        {
            Requested = dto?.Items?.Count ?? 0
        };

        if (dto?.Items == null || dto.Items.Count == 0)
            return result;

        // 1) Gather unique meta codes
        var subjectMetaSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var streamMetaSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in dto.Items)
        {
            var sm = (item.SubjectMetaCode ?? string.Empty).Trim();
            var tm = (item.StreamMetaCode ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(sm)) subjectMetaSet.Add(sm);
            if (!string.IsNullOrEmpty(tm)) streamMetaSet.Add(tm);
        }

        // 2) Resolve meta -> id
        var subjectIdByMeta = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var sm in subjectMetaSet)
        {
            var id = await _subjectRepo.GetIdByMetaCodeAsync(sm);
            if (id is null) result.NotFoundSubjectMeta.Add(sm);
            else subjectIdByMeta[sm] = id;
        }

        var streamIdByMeta = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var tm in streamMetaSet)
        {
            var id = await _streamRepo.GetIdByMetaCodeAsync(tm);
            if (id is null) result.NotFoundStreamMeta.Add(tm);
            else streamIdByMeta[tm] = id;
        }

        // 3) Prepare entities (dedupe inside payload)
        var toInsert = new List<SubjectStream>(dto.Items.Count);
        var seenPairs = new HashSet<string>(StringComparer.Ordinal); // subjectId|streamId

        foreach (var item in dto.Items)
        {
            var sm = (item.SubjectMetaCode ?? string.Empty).Trim();
            var tm = (item.StreamMetaCode ?? string.Empty).Trim();

            if (!subjectIdByMeta.TryGetValue(sm, out var subjectId)) continue;
            if (!streamIdByMeta.TryGetValue(tm, out var streamId)) continue;

            var key = subjectId + "|" + streamId;
            if (!seenPairs.Add(key))
            {
                result.DuplicatePairsInPayload.Add($"{sm}|{tm}");
                continue;
            }

            var now = DateTime.UtcNow;
            toInsert.Add(new SubjectStream
            {
                SubjectId = subjectId,
                StreamId = streamId,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        result.Prepared = toInsert.Count;

        if (toInsert.Count == 0)
            return result;

        // 4) Bulk insert (unordered), rely on unique index to skip already-existing pairs
        var (inserted, failed) = await _ssRepo.BulkInsertIgnoreDuplicatesAsync(toInsert);
        result.Inserted = inserted;
        result.SkippedDuplicates = failed;

        return result;
    }

    // -------------------------
    // Mapping helper
    // -------------------------
    private async Task<SubjectStreamDto> MapAsync(SubjectStream e)
    {
        // Fetch related docs in parallel
        var subjectTask = _subjectRepo.GetByIdAsync(e.SubjectId);
        var streamTask = _streamRepo.GetByIdAsync(e.StreamId);
        await Task.WhenAll(subjectTask, streamTask);

        var subject = subjectTask.Result;
        var stream = streamTask.Result;

        return new SubjectStreamDto
        {
            Id = e.Id,
            SubjectId = e.SubjectId,
            SubjectMetaCode = subject?.MetaCode,
            StreamId = e.StreamId,
            StreamMetaCode = stream?.MetaCode,
            CreatedAtDatetime = e.CreatedAt,
            UpdatedAtDatetime = e.UpdatedAt
        };
    }
}