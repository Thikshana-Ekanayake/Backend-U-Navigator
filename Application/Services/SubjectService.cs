using u_navigator_backend.Application.DTOs.Subject;
using u_navigator_backend.Application.Interfaces.Subject;
using u_navigator_backend.Domain.Models.Subject;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Subject;

namespace u_navigator_backend.Application.Services;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _repo;

        public SubjectService(ISubjectRepository repo)
        {
            _repo = repo;
        }

        public async Task<SubjectDto> CreateAsync(CreateSubjectDto dto)
        {
            var now = DateTime.UtcNow;

            var meta = (dto.MetaCode ?? string.Empty).Trim();
            var name = (dto.Name ?? string.Empty).Trim();

            // Guard: unique MetaCode
            if (await _repo.ExistsByMetaCodeAsync(meta))
                throw new InvalidOperationException($"Subject with MetaCode '{meta}' already exists.");

            var entity = new Subject
            {
                MetaCode = meta,
                Name = name,
                CreatedAt = now,
                UpdatedAt = now
            };

            var id = await _repo.CreateAsync(entity);

            return new SubjectDto
            {
                Id = id,
                MetaCode = entity.MetaCode,
                Name = entity.Name
            };
        }

        public async Task<SubjectDto?> GetByIdAsync(string id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e is null ? null : new SubjectDto
            {
                Id = e.Id,
                MetaCode = e.MetaCode,
                Name = e.Name
            };
        }

        public async Task<SubjectDto?> GetByMetaCodeAsync(string metaCode)
        {
            var e = await _repo.GetByMetaCodeAsync((metaCode ?? string.Empty).Trim());
            return e is null ? null : new SubjectDto
            {
                Id = e.Id,
                MetaCode = e.MetaCode,
                Name = e.Name
            };
        }

        public async Task<IReadOnlyList<SubjectDto>> GetAllAsync(int skip = 0, int limit = 100)
        {
            // clamp to avoid huge page sizes accidentally
            limit = Math.Clamp(limit, 1, 500);

            var items = await _repo.GetAllAsync(skip, limit);
            return items
                .Select(e => new SubjectDto
                {
                    Id = e.Id,
                    MetaCode = e.MetaCode,
                    Name = e.Name
                })
                .ToList();
        }

        public async Task<SubjectDto?> UpdateAsync(string id, UpdateSubjectDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return null;

            var newMeta = (dto.MetaCode ?? string.Empty).Trim();
            var newName = (dto.Name ?? string.Empty).Trim();

            // If MetaCode changes (ignoring case), ensure uniqueness
            if (!string.Equals(existing.MetaCode, newMeta, StringComparison.OrdinalIgnoreCase))
            {
                if (await _repo.ExistsByMetaCodeAsync(newMeta))
                    throw new InvalidOperationException($"Subject with MetaCode '{newMeta}' already exists.");
            }

            existing.MetaCode = newMeta;
            existing.Name = newName;
            existing.UpdatedAt = DateTime.UtcNow;

            var ok = await _repo.UpdateAsync(existing);
            if (!ok) return null;

            return new SubjectDto
            {
                Id = existing.Id,
                MetaCode = existing.MetaCode,
                Name = existing.Name
            };
        }

        public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);
}