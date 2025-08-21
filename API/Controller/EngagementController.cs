using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Engagement;
using u_navigator_backend.Application.Interfaces.Engagement;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/engagement")]
public class EngagementController : ControllerBase
{
    private readonly IEngagementService _service;
    public EngagementController(IEngagementService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEngagementDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), null, created); // returns created object
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());
}