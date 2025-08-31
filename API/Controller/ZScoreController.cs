using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.ZScore;
using u_navigator_backend.Application.Interfaces.ZScore;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/zscore")]
public class ZScoreController : ControllerBase
{
    private readonly IZScoreService _service;

    public ZScoreController(IZScoreService service)
    {
        _service = service;
    }

    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateZScoreDto payload)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var created = await _service.CreateAsync(payload);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var dto = await _service.GetByIdAsync(id);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    /// <summary>List ZScores (optional filters by meta/university codes + year).</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ZScoreDto>>> GetAll(
        [FromQuery] string? districtMetaCode = null,
        [FromQuery] string? degreeUniCode = null,
        [FromQuery] int? year = null,
        [FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        var list = await _service.GetAllAsync(districtMetaCode, degreeUniCode, year, skip, limit);
        return Ok(list);
    }

    [HttpGet("by-degree/{degreeId}")]
    public async Task<IActionResult> GetByDegreeId(
        string degreeId,
        [FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        if (string.IsNullOrWhiteSpace(degreeId))
            return BadRequest("degreeId is required.");

        var items = await _service.GetByDegreeIdAsync(degreeId, skip, limit);
        return Ok(items);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateZScoreDto payload)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var ok = await _service.UpdateAsync(id, payload);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _service.DeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}