using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Degree;
using u_navigator_backend.Application.Interfaces.Degree;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/degree")]
public class DegreeController : ControllerBase
{
    private readonly IDegreeService _service;

    public DegreeController(IDegreeService service)
    {
        _service = service;
    }

    // GET: api/degrees
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DegreeDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    // GET: api/degrees/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<DegreeDto>> GetById(string id)
    {
        var res = await _service.GetByIdAsync(id);
        return res is null ? NotFound() : Ok(res);
    }

    // GET: api/degrees/by-uni/{uniCode}
    [HttpGet("by-uni/{uniCode}")]
    public async Task<ActionResult<DegreeDto>> GetByUniCode(string uniCode)
    {
        var res = await _service.GetByUniCodeAsync(uniCode);
        return res is null ? NotFound() : Ok(res);
    }

    // GET: api/degrees/by-faculty/{facultyId}
    [HttpGet("by-faculty/{facultyId}")]
    public async Task<ActionResult<IReadOnlyList<DegreeDto>>> GetByFaculty(string facultyId)
        => Ok(await _service.GetByFacultyAsync(facultyId));

    // POST: api/degrees
    [HttpPost]
    public async Task<ActionResult<DegreeDto>> Create([FromBody] CreateDegreeDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/degrees/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<DegreeDto>> Update(string id, [FromBody] UpdateDegreeDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE: api/degrees/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}