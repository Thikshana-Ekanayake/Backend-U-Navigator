using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Subject;
using u_navigator_backend.Application.Interfaces.Subject;

namespace u_navigator_backend.API.Controllers;

[Route("api/subject")]
[ApiController]
public class SubjectController : ControllerBase
{
    private readonly ISubjectService _service;

    public SubjectController(ISubjectService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SubjectDto>>> GetAll([FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        var res = await _service.GetAllAsync(skip, limit);
        return Ok(res);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<SubjectDto>> GetById(string id)
    {
        var res = await _service.GetByIdAsync(id);
        if (res is null) return NotFound();
        return Ok(res);
    }


    [HttpGet("by-meta/{metaCode}")]
    public async Task<ActionResult<SubjectDto>> GetByMeta(string metaCode)
    {
        var res = await _service.GetByMetaCodeAsync(metaCode);
        if (res is null) return NotFound();
        return Ok(res);
    }

  
    public async Task<ActionResult<SubjectDto>> Create([FromBody] CreateSubjectDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

 
    [HttpPut("{id}")]
    public async Task<ActionResult<SubjectDto>> Update(string id, [FromBody] UpdateSubjectDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var updated = await _service.UpdateAsync(id, dto);
        if (updated is null) return NotFound();
        return Ok(updated);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _service.DeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}