using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Interest;
using u_navigator_backend.Application.Interfaces.Interest;

namespace u_navigator_backend.API.Controllers;
[ApiController]
[Route("api/interest")]
public class InterestController : ControllerBase
{
    private readonly IInterestService _service;
    public InterestController(IInterestService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInterestDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), null, created);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("by-student/{studentId}")]
    public async Task<IActionResult> GetByStudent(string studentId)
        => Ok(await _service.GetByStudentIdAsync(studentId));
}