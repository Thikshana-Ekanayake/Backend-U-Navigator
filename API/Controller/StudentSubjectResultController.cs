using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.StudentSubjectResult;
using u_navigator_backend.Application.Interfaces.StudentSubjectResult;

namespace u_navigator_backend.API.Controllers;

[Route("api/studentSubjectResult")]
[ApiController]
public class StudentSubjectResultController : ControllerBase
{
    private readonly IStudentSubjectResultService _service;
    public StudentSubjectResultController(IStudentSubjectResultService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentSubjectResultDto dto)
    {
        var id = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
        => (await _service.GetByIdAsync(id)) is { } x ? Ok(x) : NotFound();
    
    [HttpGet("by-student/{studentId}")]
    public async Task<IActionResult> GetByStudentId(string studentId)
    {
        var list = await _service.GetByStudentIdAsync(studentId);
        return Ok(list);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateStudentSubjectResultDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}