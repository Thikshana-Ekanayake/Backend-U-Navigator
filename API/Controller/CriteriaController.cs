using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Criteria;
using u_navigator_backend.Application.Interfaces.Criteria;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/criteria")]
public class CriteriaController : ControllerBase
{
    private readonly ICriteriaService _service;

    public CriteriaController(ICriteriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CriteriaDto>>> GetAll([FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
        => Ok(await _service.GetAllAsync(skip, limit));

    [HttpGet("{id}")]
    public async Task<ActionResult<CriteriaDto>> GetById(string id)
    {
        var res = await _service.GetByIdAsync(id);
        return res is null ? NotFound() : Ok(res);
    }

    // POST body now expects degreeUniCode
    [HttpPost]
    public async Task<ActionResult<CriteriaDto>> Create([FromBody] CreateCriteriaDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CriteriaDto>> Update(string id, [FromBody] UpdateCriteriaDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
        => (await _service.DeleteAsync(id)) ? NoContent() : NotFound();

    // -------- queries --------

    // degree uni_code based query
    // GET: api/criteria/by-degree/{degreeUniCode}?skip=0&limit=100
    [HttpGet("by-degree/{degreeUniCode}")]
    public async Task<ActionResult<IReadOnlyList<CriteriaDto>>> GetByDegreeUniCode(
        string degreeUniCode, [FromQuery] int skip = 0, [FromQuery] int limit = 100)
        => Ok(await _service.GetByDegreeUniCodeAsync(degreeUniCode, skip, limit));

    // subject meta code based query (unchanged)
    // GET: api/criteria/by-subject/{subjectMetaCode}?skip=0&limit=100
    [HttpGet("by-subject/{subjectMetaCode}")]
    public async Task<ActionResult<IReadOnlyList<CriteriaDto>>> GetBySubjectMeta(
        string subjectMetaCode, [FromQuery] int skip = 0, [FromQuery] int limit = 100)
        => Ok(await _service.GetBySubjectMetaAsync(subjectMetaCode, skip, limit));
    
    // GET: api/criteria/by-degree/{degreeId}?skip=0&limit=100
    [HttpGet("by-degree-id/{degreeId}")]
    public async Task<ActionResult<IReadOnlyList<CriteriaDto>>> GetByDegreeId(
        string degreeId, [FromQuery] int skip = 0, [FromQuery] int limit = 100)
        => Ok(await _service.GetByDegreeIdAsync(degreeId, skip, limit));
}