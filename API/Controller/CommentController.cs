using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.Comment;
using u_navigator_backend.Application.Interfaces.Comment;

namespace u_navigator_backend.API.Controllers;
[Route("api/comment")]
[ApiController]
//[Authorize]
public class CommentController : ControllerBase
{
    private readonly ICommentService _service;

    public CommentController(ICommentService service)
    {
        _service = service;
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCommentDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }

    // GET BY POST ID
    [HttpGet("by-post/{postId}")]
    public async Task<IActionResult> GetByPostId(string postId)
    {
        var items = await _service.GetByPostIdAsync(postId);
        return Ok(items);
    }

    // GET BY USER ID
    [HttpGet("by-user/{userId}")]
    public async Task<IActionResult> GetByUserId(string userId)
    {
        var items = await _service.GetByUserIdAsync(userId);
        return Ok(items);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateCommentDto dto)
    {
        var ok = await _service.UpdateAsync(id, dto);
        return ok ? NoContent() : NotFound();
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}