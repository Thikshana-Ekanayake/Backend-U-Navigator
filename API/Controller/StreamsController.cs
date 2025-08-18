using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Stream;
using u_navigator_backend.Application.Interfaces.Stream;

namespace u_navigator_backend.API.Controllers;

[Route("api/stream")]
[ApiController]
public class StreamsController : ControllerBase
{
    private readonly IStreamsService _service;

    public StreamsController(IStreamsService service)
    {
        _service = service;
    }

    // GET: api/streams?skip=0&limit=100
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StreamsDto>>> GetAll([FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        var res = await _service.GetAllAsync(skip, limit);
        return Ok(res);
    }

    // GET: api/streams/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<StreamsDto>> GetById(string id)
    {
        var res = await _service.GetByIdAsync(id);
        if (res is null) return NotFound();
        return Ok(res);
    }

    // GET: api/streams/by-meta/{metaCode}
    [HttpGet("by-meta/{metaCode}")]
    public async Task<ActionResult<StreamsDto>> GetByMeta(string metaCode)
    {
        var res = await _service.GetByMetaCodeAsync(metaCode);
        if (res is null) return NotFound();
        return Ok(res);
    }

    // POST: api/streams
    [HttpPost]
    public async Task<ActionResult<StreamsDto>> Create([FromBody] CreateStreamsDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/streams/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<StreamsDto>> Update(string id, [FromBody] UpdateStreamsDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var updated = await _service.UpdateAsync(id, dto);
        if (updated is null) return NotFound();
        return Ok(updated);
    }

    // DELETE: api/streams/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _service.DeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}