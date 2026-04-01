using eVisaPlatform.Application.DTOs.Consultants;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eVisaPlatform.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Employee")]
public class ConsultantsController : ControllerBase
{
    private readonly ITravelConsultantService _consultantService;

    public ConsultantsController(ITravelConsultantService consultantService)
    {
        _consultantService = consultantService;
    }

    [HttpPost]
    public async Task<IActionResult> AddConsultant([FromBody] CreateTravelConsultantDto dto)
    {
        var consultant = await _consultantService.AddConsultantAsync(dto);
        return Ok(consultant);
    }

    [HttpGet]
    public async Task<IActionResult> GetConsultants()
    {
        var consultants = await _consultantService.GetConsultantsAsync();
        return Ok(consultants);
    }

    [HttpPut("{id}/assign/{applicationId}")]
    public async Task<IActionResult> AssignConsultant(Guid id, Guid applicationId)
    {
        await _consultantService.AssignConsultantAsync(id, applicationId);
        return NoContent();
    }
}
