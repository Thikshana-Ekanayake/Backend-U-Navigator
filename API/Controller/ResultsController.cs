using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Result;
using u_navigator_backend.Application.Interfaces.Result;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/result")]
public class ResultsController : ControllerBase
{
    private readonly IResultsService _service;

    public ResultsController(IResultsService service)
    {
        _service = service;
    }

    // GET: api/results?skip=0&limit=100
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ResultsDto>>> GetAll([FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        var res = await _service.GetAllAsync(skip, limit);
        return Ok(res);
    }

    // GET: api/results/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ResultsDto>> GetById(string id)
    {
        var res = await _service.GetByIdAsync(id);
        return res is null ? NotFound() : Ok(res);
    }

    // GET: api/results/by-meta/{metaCode}
    [HttpGet("by-meta/{metaCode}")]
    public async Task<ActionResult<ResultsDto>> GetByMeta(string metaCode)
    {
        var res = await _service.GetByMetaCodeAsync(metaCode);
        return res is null ? NotFound() : Ok(res);
    }

    // POST: api/results
    [HttpPost]
    public async Task<ActionResult<ResultsDto>> Create([FromBody] CreateResultsDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/results/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<ResultsDto>> Update(string id, [FromBody] UpdateResultsDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE: api/results/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}