using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.University;
using u_navigator_backend.Application.Interfaces.University;
using u_navigator_backend.Domain.Models.University;
using System.ComponentModel.DataAnnotations;
using u_navigator_backend.Application.Interfaces.Degree;

namespace u_navigator_backend.API.Controllers;

[Route("api/university")]
[ApiController]
public class UniversityController : ControllerBase
{
    private readonly IUniversityService _service;
    private readonly IDegreeService _degreeService;

    public UniversityController(IUniversityService service, IDegreeService degreeService)
    {
        _service = service;
        _degreeService = degreeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<University>>> GetAll() =>
        await _service.GetAllAsync();

    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<University>> GetById(string id)
    {
        var uni = await _service.GetByIdAsync(id);
        if (uni == null) return NotFound();
        return uni;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UniversityDto dto)
    {
        await _service.AddAsync(dto);
        return Created("", null);
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, [FromBody] UniversityDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }


    // Cursor-paginated list of degrees that belong to the given university.
    // Sort: CreatedAt desc, Id desc. Use 'nextCursor' to fetch the next page.
    [HttpGet("{universityId}/degrees")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<ActionResult<object>> GetDegreesByUniversity(
        string universityId,
        [FromQuery, Range(1, 200)] int limit = 30,
        [FromQuery] string? cursor = null)
    {
        if (string.IsNullOrWhiteSpace(universityId))
            return BadRequest(new { error = "universityId is required." });

        var (items, nextCursor) = await _degreeService.GetByUniversityPagedAsync(universityId, limit, cursor);

        return Ok(new
        {
            items,
            nextCursor
        });
    }

    [HttpGet("{universityId}/degreeswithcount")]
    public async Task<IActionResult> GetDegreesByUniversity(
        string universityId,
        CancellationToken ct)
    {
        var items = await _service.GetDegreesByUniversityIdWithCountsAsync(universityId, ct);
        return Ok(items);
    }

    [HttpGet("{universityId}/overview")]
    [ProducesResponseType(typeof(UniversityOverviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOverview(string universityId, CancellationToken ct)
    {
        var result = await _service.GetOverviewWithDegreeInterestAsync(universityId, ct);
        if (result is null) return NotFound();
        return Ok(result);
    }
}