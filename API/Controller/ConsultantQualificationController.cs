using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.DTOs.ConsultantQualification;
using u_navigator_backend.Application.Interfaces.ConsultantQualification;

namespace u_navigator_backend.API.Controllers;

[ApiController]
[Route("api/consultantQualification")]
public class ConsultantQualificationController : ControllerBase
{
    private readonly IConsultantQualificationService _service;
    public ConsultantQualificationController(IConsultantQualificationService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create(CreateConsultantQualificationDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
        => (await _service.GetByIdAsync(id)) is { } x ? Ok(x) : NotFound();

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("by-consultant/{consultantId}")]
    public async Task<IActionResult> GetByConsultant(string consultantId)
        => Ok(await _service.GetByConsultantIdAsync(consultantId));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateConsultantQualificationDto dto)
        => await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}