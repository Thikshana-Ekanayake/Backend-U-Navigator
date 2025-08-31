using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Reaction;
using u_navigator_backend.Application.Interfaces.Reaction;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/reaction")]
public class ReactionController:ControllerBase
{
    private readonly IReactionService _service;
    public ReactionController(IReactionService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReactionDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
        => (await _service.GetByIdAsync(id)) is { } r ? Ok(r) : NotFound();

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("by-user/{userId}")]
    public async Task<IActionResult> GetByUser(string userId) => Ok(await _service.GetByUserIdAsync(userId));

    [HttpGet("by-post/{postId}")]
    public async Task<IActionResult> GetByPost(string postId) => Ok(await _service.GetByPostIdAsync(postId));

    [HttpGet("by-comment/{commentId}")]
    public async Task<IActionResult> GetByComment(string commentId) => Ok(await _service.GetByCommentIdAsync(commentId));

    [HttpGet("by-consultant-comment/{consultantCommentId}")]
    public async Task<IActionResult> GetByConsultantComment(string consultantCommentId)
        => Ok(await _service.GetByConsultantCommentIdAsync(consultantCommentId));
}