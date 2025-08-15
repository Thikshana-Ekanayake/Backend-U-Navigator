using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.SubjectStream;
using u_navigator_backend.Application.Interfaces.SubjectStream;

namespace u_navigator_backend.API.Controllers;

[Route("api/subjectStream")]
[ApiController]
public class SubjectStreamController : ControllerBase
{
    private readonly ISubjectStreamService _service;

    public SubjectStreamController(ISubjectStreamService service)
    {
        _service = service;
    }

    // GET: api/subjectstreams/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<SubjectStreamDto>> GetById(string id)
    {
        var res = await _service.GetByIdAsync(id);
        return res is null ? NotFound() : Ok(res);
    }

    // GET: api/subjectstreams?skip=0&limit=100
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SubjectStreamDto>>> GetAll([FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        var res = await _service.GetAllAsync(skip, limit);
        return Ok(res);
    }

    [HttpPost]
    public async Task<ActionResult<SubjectStreamDto>> Create([FromBody] CreateSubjectStreamDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }


    // PUT: api/subjectstreams/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<SubjectStreamDto>> Update(string id, [FromBody] UpdateSubjectStreamDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE: api/subjectstreams/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }


    // GET: api/subjectstreams/subjects-by-stream/{streamMetaCode}
    [HttpGet("subjects-by-stream/{streamMetaCode}")]
    public async Task<ActionResult<IReadOnlyList<SubjectBriefDto>>> GetSubjectsByStream(string streamMetaCode)
    {
        var res = await _service.GetSubjectsByStreamMetaAsync(streamMetaCode);
        return Ok(res);
    }

    // GET: api/subjectstreams/streams-by-subject/{subjectMetaCode}
    [HttpGet("streams-by-subject/{subjectMetaCode}")]
    public async Task<ActionResult<IReadOnlyList<StreamBriefDto>>> GetStreamsBySubject(string subjectMetaCode)
    {
        var res = await _service.GetStreamsBySubjectMetaAsync(subjectMetaCode);
        return Ok(res);
    }

    [HttpPost("bulk")]
    public async Task<ActionResult<BulkCreateSubjectStreamResultDto>> BulkCreate(
        [FromBody] BulkCreateSubjectStreamDto dto)
    {
        if (dto is null || dto.Items is null)
            return BadRequest("Body must contain 'items'.");

        var res = await _service.BulkCreateAsync(dto);
        return Ok(res);
    }
}