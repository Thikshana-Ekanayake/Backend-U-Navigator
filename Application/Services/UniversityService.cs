using u_navigator_backend.Application.DTOs.University;
using u_navigator_backend.Application.Interfaces.University;
using u_navigator_backend.Domain.Models.University;
using u_navigator_backend.Infrastructure.Repositories.Interfaces.University;

namespace u_navigator_backend.Application.Services;

public class UniversityService:IUniversityService
{
    private readonly IUniversityRepository _repository;

    public UniversityService(IUniversityRepository repository)
    {
        _repository = repository;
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
}