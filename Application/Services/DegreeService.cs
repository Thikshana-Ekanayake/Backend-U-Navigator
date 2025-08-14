using u_navigator_backend.Application.DTOs.Degree;
using u_navigator_backend.Application.Interfaces.Degree;
using u_navigator_backend.Domain.Models.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Degree;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.Faculty;
using System.Linq;

namespace u_navigator_backend.Application.Services;

public class DegreeService : IDegreeService
{
           private readonly IDegreeRepository _degreeRepo;
        private readonly IFacultyRepository _facultyRepo;

        public DegreeService(IDegreeRepository degreeRepo, IFacultyRepository facultyRepo)
        {
            _degreeRepo = degreeRepo ?? throw new ArgumentNullException(nameof(degreeRepo));
            _facultyRepo = facultyRepo ?? throw new ArgumentNullException(nameof(facultyRepo));
        }

        // Return DTOs (not entities)
        public async Task<List<DegreeDto>> GetAllAsync()
        {
            var list = await _degreeRepo.GetAllAsync();
            return list.Select(MapToDto).ToList();
        }

        public async Task<DegreeDto> GetByIdAsync(string id)
        {
            var d = await _degreeRepo.GetByIdAsync(id);
            return MapToDto(d);
        }

        public async Task<List<DegreeDto>> GetByFacultyAsync(string facultyId)
        {
            var list = await _degreeRepo.GetByFacultyAsync(facultyId);
            return list.Select(MapToDto).ToList();
        }

        public async Task<List<DegreeDto>> GetByUniversityAsync(string universityId)
        {
            var faculties = await _facultyRepo.GetByUniversityAsync(universityId);
            if (faculties == null || faculties.Count == 0) return new List<DegreeDto>();

            var facIds = faculties.Select(f => f.Id).ToList();
            var list = await _degreeRepo.GetByFacultyIdsAsync(facIds);
            return list.Select(MapToDto).ToList();
        }

        public async Task<DegreeDto> CreateAsync(CreateDegreeDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            // validate FK → Faculty
            var fac = await _facultyRepo.GetByIdAsync(dto.FacultyId);
            if (fac == null) throw new ArgumentException("Invalid FacultyId", nameof(dto.FacultyId));

            var entity = new Degree
            {
                FacultyId = dto.FacultyId,
                Name = dto.Name,
                UniCode = dto.UniCode,
                Description = dto.Description,
                OlCriteriaDescription = dto.OlCriteriaDescription,
                AlCriteriaDescription = dto.AlCriteriaDescription,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _degreeRepo.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task<bool> UpdateAsync(string id, UpdateDegreeDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var entity = await _degreeRepo.GetByIdAsync(id);
            if (entity == null) return false;

            entity.Name = string.IsNullOrWhiteSpace(dto.Name) ? entity.Name : dto.Name;
            entity.UniCode = string.IsNullOrWhiteSpace(dto.UniCode) ? entity.UniCode : dto.UniCode;
            entity.Description = dto.Description ?? entity.Description;
            entity.OlCriteriaDescription = dto.OlCriteriaDescription ?? entity.OlCriteriaDescription;
            entity.AlCriteriaDescription = dto.AlCriteriaDescription ?? entity.AlCriteriaDescription;
            entity.UpdatedAt = DateTime.UtcNow;

            await _degreeRepo.UpdateAsync(id, entity);
            return true;
            }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _degreeRepo.GetByIdAsync(id);
            if (entity == null) return false;

            await _degreeRepo.DeleteAsync(id);
            return true;
        }

        // --- Mapping helper ---
        private static DegreeDto MapToDto(Degree d)
        {
            if (d == null) return null;
            return new DegreeDto
            {
                Id = d.Id,
                FacultyId = d.FacultyId,
                Name = d.Name,
                UniCode = d.UniCode,
                Description = d.Description,
                OlCriteriaDescription = d.OlCriteriaDescription,
                AlCriteriaDescription = d.AlCriteriaDescription
            };
        }
}