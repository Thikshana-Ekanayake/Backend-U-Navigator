using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.University;
using u_navigator_backend.Application.Interfaces.University;
using u_navigator_backend.Domain.Models.University;

namespace u_navigator_backend.API.Controllers;


[Route("api/university")]
[ApiController]
public class UniversityController: ControllerBase
{ 
    private readonly IUniversityService _service;

    public UniversityController(IUniversityService service)
    {
        _service = service;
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
}