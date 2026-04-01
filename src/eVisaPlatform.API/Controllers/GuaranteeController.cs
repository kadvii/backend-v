using eVisaPlatform.Application.DTOs.Guarantee;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eVisaPlatform.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Employee")]
public class GuaranteeController : ControllerBase
{
    private readonly IVisaGuaranteeService _guaranteeService;

    public GuaranteeController(IVisaGuaranteeService guaranteeService)
    {
        _guaranteeService = guaranteeService;
    }

    /// <summary>Get all guarantee requests</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _guaranteeService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>Get a specific guarantee request by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _guaranteeService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGuaranteeRequest([FromBody] Guid applicationId)
    {
        var guarantee = await _guaranteeService.CreateGuaranteeRequestAsync(applicationId);
        return Ok(guarantee);
    }

    [HttpPut("{id}/evaluate")]
    public async Task<IActionResult> EvaluateRisk(Guid id, [FromBody] EvaluateGuaranteeDto dto)
    {
        var evaluate = await _guaranteeService.EvaluateRiskAsync(id, dto);
        return Ok(evaluate);
    }

    [HttpPut("{id}/approve")]
    public async Task<IActionResult> ApproveGuarantee(Guid id)
    {
        await _guaranteeService.ApproveGuaranteeAsync(id);
        return NoContent();
    }

    [HttpPut("{id}/reject")]
    public async Task<IActionResult> RejectGuarantee(Guid id)
    {
        await _guaranteeService.RejectGuaranteeAsync(id);
        return NoContent();
    }
}
