using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Degree;
using u_navigator_backend.Application.Interfaces.Degree;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/degree")]
public class DegreeController : ControllerBase
{
    private readonly IDegreeService _service;
    public DegreeController(IDegreeService service) => _service = service;

    // NEW: get all degrees
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("faculty/{facultyId:length(24)}")]
    public async Task<IActionResult> GetByFaculty(string facultyId) =>
        Ok(await _service.GetByFacultyAsync(facultyId));

    // NEW: get degrees by university (via faculties)
    [HttpGet("university/{universityId:length(24)}")]
    public async Task<IActionResult> GetByUniversity(string universityId) =>
        Ok(await _service.GetByUniversityAsync(universityId));

    [HttpGet("{id:length(24)}")]
    public async Task<IActionResult> GetById(string id)
    {
        var deg = await _service.GetByIdAsync(id);
        return deg == null ? NotFound() : Ok(deg);
    }

    [HttpPost]
    [Consumes("application/json")]
    public async Task<IActionResult> Create([FromBody] CreateDegreeDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:length(24)}")]
    [Consumes("application/json")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateDegreeDto dto) =>
        await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}