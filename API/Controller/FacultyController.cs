using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Faculty;
using u_navigator_backend.Application.Interfaces.Faculty;
using u_navigator_backend.Domain.Models.Faculty;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/faculty")]
public class FacultyController: ControllerBase
{
    private readonly IFacultyService _service;
    public FacultyController(IFacultyService service) => _service = service;
    

    [HttpGet("university/{universityId:length(24)}")]
    public async Task<IActionResult> GetByUniversity(string universityId) =>
        Ok(await _service.GetByUniversityAsync(universityId));

    [HttpGet("{id:length(24)}")]
    public async Task<IActionResult> GetById(string id)
    {
        var fac = await _service.GetByIdAsync(id);
        return fac == null ? NotFound() : Ok(fac);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFacultyDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateFacultyDto dto) =>
        await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}