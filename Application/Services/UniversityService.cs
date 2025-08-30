using u_navigator_backend.Application.DTOs.University;
using u_navigator_backend.Application.Interfaces.University;
using u_navigator_backend.Domain.Models.University;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.University;
using System.Collections.Concurrent;
using u_navigator_backend.Application.DTOs.University;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.University;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Interest;
using u_navigator_backend.Infrastructure.Repositories._Interfaces.Engagement;

namespace u_navigator_backend.Application.Services;

public class UniversityService:IUniversityService
{
    private readonly IUniversityRepository _repository;

        
        private readonly IFacultyRepository _facultyRepo;
        private readonly IDegreeRepository _degreeRepo;
        private readonly IInterestRepository _interestRepo;
        private readonly IEngagementRepository _engagementRepo;

    
        public UniversityService(
            IUniversityRepository repository,
            IFacultyRepository facultyRepo,
            IDegreeRepository degreeRepo,
            IInterestRepository interestRepo,
            IEngagementRepository engagementRepo)
        {
            _repository = repository;
            _facultyRepo = facultyRepo;
            _degreeRepo = degreeRepo;
            _interestRepo = interestRepo;
            _engagementRepo = engagementRepo;
        }

        

        public async Task<List<University>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<University> GetByIdAsync(string id) => await _repository.GetByIdAsync(id);

        public async Task AddAsync(UniversityDto dto)
        {
            var university = new University
            {
                Name = dto.Name,
                Description = dto.Description,
                Address = dto.Address,
                ContactEmail = dto.ContactEmail,
                ContactPhone = dto.ContactPhone,
                Website = dto.Website,
                LogoUrl = dto.LogoUrl,
                ImageUrl = dto.ImageUrl,
                LocationUrl = dto.LocationUrl
            };

            await _repository.AddAsync(university);
        }

        public async Task UpdateAsync(string id, UniversityDto dto)
        {
            var university = new University
            {
                Id = id,
                Name = dto.Name,
                Description = dto.Description,
                Address = dto.Address,
                ContactEmail = dto.ContactEmail,
                ContactPhone = dto.ContactPhone,
                Website = dto.Website,
                LogoUrl = dto.LogoUrl,
                ImageUrl = dto.ImageUrl,
                LocationUrl = dto.LocationUrl
            };

            await _repository.UpdateAsync(id, university);
        }

        public async Task DeleteAsync(string id) => await _repository.DeleteAsync(id);

        // University overview with degree interest/engagement ranking ---

        public async Task<UniversityOverviewDto?> GetOverviewWithDegreeInterestAsync(string universityId, CancellationToken ct = default)
        {
            universityId = (universityId ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(universityId))
                return null;

            // 1) University
            var uni = await _repository.GetByIdAsync(universityId);
            if (uni is null) return null;

            // 2) Faculty IDs for that university
            var facultyIds = await _facultyRepo.GetIdsByUniversityIdAsync(universityId);
            if (facultyIds.Count == 0)
            {
                return new UniversityOverviewDto
                {
                    Id = uni.Id,
                    Name = uni.Name,
                    Description = uni.Description,
                    Address = uni.Address,
                    ContactEmail = uni.ContactEmail,
                    ContactPhone = uni.ContactPhone,
                    Website = uni.Website,
                    LogoUrl = uni.LogoUrl,
                    ImageUrl = uni.ImageUrl,
                    LocationUrl = uni.LocationUrl,
                    CreatedAt = uni.CreatedAt,
                    UpdatedAt = uni.UpdatedAt,
                    MostInterested = new List<DegreeWithCountsDto>()
                };
            }

            // 3) Degrees under those faculties
            var degrees = await _degreeRepo.GetByFacultyIdsAsync(facultyIds);
            if (degrees.Count == 0)
            {
                return new UniversityOverviewDto
                {
                    Id = uni.Id,
                    Name = uni.Name,
                    Description = uni.Description,
                    Address = uni.Address,
                    ContactEmail = uni.ContactEmail,
                    ContactPhone = uni.ContactPhone,
                    Website = uni.Website,
                    LogoUrl = uni.LogoUrl,
                    ImageUrl = uni.ImageUrl,
                    LocationUrl = uni.LocationUrl,
                    CreatedAt = uni.CreatedAt,
                    UpdatedAt = uni.UpdatedAt,
                    MostInterested = new List<DegreeWithCountsDto>()
                };
            }

            // 4) Count interest & engagement per degree (bounded parallelism)
            var bag = new ConcurrentBag<DegreeWithCountsDto>();
            using var throttler = new SemaphoreSlim(12); // tune if needed

            var tasks = degrees.Select(async d =>
            {
                await throttler.WaitAsync(ct);
                try
                {
                    var interestTask = _interestRepo.CountByDegreeIdAsync(d.Id, ct);
                    var engagementTask = _engagementRepo.CountByDegreeIdAsync(d.Id, ct);
                    await Task.WhenAll(interestTask, engagementTask);

                    bag.Add(new DegreeWithCountsDto
                    {
                        Id = d.Id,
                        Name = d.Name,
                        ImageUrl = d.ImageUrl ?? string.Empty,
                        InterestCount = interestTask.Result,
                        EngagementCount = engagementTask.Result
                    });
                }
                finally
                {
                    throttler.Release();
                }
            }).ToList();

            await Task.WhenAll(tasks);

            // 5) Sort by interest desc, then engagement desc
            var ordered = bag
                .OrderByDescending(x => x.InterestCount)
                .ThenByDescending(x => x.EngagementCount)
                .ToList();

            // 6) Final payload
            return new UniversityOverviewDto
            {
                Id = uni.Id,
                Name = uni.Name,
                Description = uni.Description,
                Address = uni.Address,
                ContactEmail = uni.ContactEmail,
                ContactPhone = uni.ContactPhone,
                Website = uni.Website,
                LogoUrl = uni.LogoUrl,
                ImageUrl = uni.ImageUrl,
                LocationUrl = uni.LocationUrl,
                CreatedAt = uni.CreatedAt,
                UpdatedAt = uni.UpdatedAt,
                MostInterested = ordered
            };
        }

    public async Task<List<DegreeWithCountsDto>> GetDegreesByUniversityIdWithCountsAsync(string universityId, CancellationToken ct = default)
    {
        universityId = (universityId ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(universityId))
            return new List<DegreeWithCountsDto>();

        // Ensure university exists (optional but nice)
        var uni = await _repository.GetByIdAsync(universityId);
        if (uni is null) return new List<DegreeWithCountsDto>();

        // Faculties for this university
        var facultyIds = await _facultyRepo.GetIdsByUniversityIdAsync(universityId);
        if (facultyIds.Count == 0) return new List<DegreeWithCountsDto>();

        // Degrees under those faculties
        var degrees = await _degreeRepo.GetByFacultyIdsAsync(facultyIds);
        if (degrees.Count == 0) return new List<DegreeWithCountsDto>();

        // Count per degree (bounded parallelism to avoid hammering the DB)
        var bag = new System.Collections.Concurrent.ConcurrentBag<DegreeWithCountsDto>();
        using var throttler = new SemaphoreSlim(12); // tune as needed

        var tasks = degrees.Select(async d =>
        {
            await throttler.WaitAsync(ct);
            try
            {
                var interestTask = _interestRepo.CountByDegreeIdAsync(d.Id, ct);
                var engagementTask = _engagementRepo.CountByDegreeIdAsync(d.Id, ct);
                await Task.WhenAll(interestTask, engagementTask);

                bag.Add(new DegreeWithCountsDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    ImageUrl = d.ImageUrl ?? string.Empty,
                    InterestCount = interestTask.Result,
                    EngagementCount = engagementTask.Result
                });
            }
            finally
            {
                throttler.Release();
            }
        }).ToList();

        await Task.WhenAll(tasks);

        // Sort: interest desc, then engagement desc
        return bag
            .OrderByDescending(x => x.InterestCount)
            .ThenByDescending(x => x.EngagementCount)
            .ToList();
    }

}