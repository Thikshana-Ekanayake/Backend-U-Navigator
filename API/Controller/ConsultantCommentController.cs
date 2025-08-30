using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.ConsultantComment;
using u_navigator_backend.Application.Interfaces.ConsultantComment;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/consultantComment")]
public class ConsultantCommentController : ControllerBase
{
    private readonly IConsultantCommentService _service;
    public ConsultantCommentController(IConsultantCommentService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateConsultantCommentDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateConsultantCommentDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
        => (await _service.GetByIdAsync(id)) is { } c ? Ok(c) : NotFound();

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("by-consultant/{consultantId}")]
    public async Task<IActionResult> GetByConsultantId(string consultantId)
        => Ok(await _service.GetByConsultantIdAsync(consultantId));

    [HttpGet("by-user/{userId}")]
    public async Task<IActionResult> GetByUserId(string userId)
        => Ok(await _service.GetByUserIdAsync(userId));
    
    [HttpGet("by-degree/{degreeId}")]
    public async Task<IActionResult> GetByDegreeId(string degreeId)
        => Ok(await _service.GetByDegreeIdAsync(degreeId));
}