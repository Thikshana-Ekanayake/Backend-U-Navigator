using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.District;
using u_navigator_backend.Application.Interfaces.District;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/district")]
public class DistrictController : ControllerBase
{
    private readonly IDistrictService _service;

    public DistrictController(IDistrictService service)
    {
        _service = service;
    }

    // POST: /api/districts
    [HttpPost]
    public async Task<ActionResult<DistrictDto>> Create([FromBody] CreateDistrictDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // POST: /api/districts/bulk
    [HttpPost("bulk")]
    public async Task<ActionResult<BulkCreateDistrictResultDto>> BulkCreate([FromBody] List<CreateDistrictDto> items)
    {
        var res = await _service.BulkCreateAsync(items ?? new List<CreateDistrictDto>());
        return Ok(res);
    }
    
    // GET: /api/districts/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<DistrictDto>> GetById(string id)
    {
        var dto = await _service.GetByIdAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    // GET: /api/districts/by-meta/{metaCode}
    [HttpGet("by-meta/{metaCode}")]
    public async Task<ActionResult<DistrictDto>> GetByMeta(string metaCode)
    {
        var dto = await _service.GetByMetaCodeAsync(metaCode);
        return dto is null ? NotFound() : Ok(dto);
    }

    // GET: /api/districts?skip=0&limit=100
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DistrictDto>>> GetAll([FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        var list = await _service.GetAllAsync(skip, limit);
        return Ok(list);
    }
}