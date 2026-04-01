using eVisaPlatform.Application.DTOs.Visa;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eVisaPlatform.API.Controllers;

[ApiController]
[Route("api/visa")]
[Authorize]
[Produces("application/json")]
public class VisaController : ControllerBase
{
    private readonly IVisaApplicationService _visaService;

    public VisaController(IVisaApplicationService visaService)
    {
        _visaService = visaService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                   User.FindFirstValue("sub") ?? Guid.Empty.ToString());

    private string CurrentUserEmail =>
        User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email") ?? string.Empty;

    /// <summary>Get all visa applications (Admin/Employee)</summary>
    [HttpGet]
    [Authorize(Policy = "AdminOrEmployee")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _visaService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>Get visa application by ID</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "AdminOrEmployee")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _visaService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Submit a new visa application</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVisaApplicationDto dto)
    {
        var result = await _visaService.CreateAsync(CurrentUserId, dto);
        return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) : BadRequest(result);
    }

    /// <summary>Update an existing visa application (owner only, Pending status)</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVisaApplicationDto dto)
    {
        var result = await _visaService.UpdateAsync(id, CurrentUserId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Approve a visa application (Admin/Employee)</summary>
    [HttpPut("{id:guid}/approve")]
    [Authorize(Policy = "AdminOrEmployee")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ReviewVisaApplicationDto dto)
    {
        var result = await _visaService.ApproveAsync(id, CurrentUserEmail, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Reject a visa application (Admin/Employee)</summary>
    [HttpPut("{id:guid}/reject")]
    [Authorize(Policy = "AdminOrEmployee")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] ReviewVisaApplicationDto dto)
    {
        var result = await _visaService.RejectAsync(id, CurrentUserEmail, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// GET /api/visa/applications/{id}/status
    /// Lightweight status check for an applicant to track their application progress.
    /// Returns current status, submission date, and review date without full details.
    /// </summary>
    [HttpGet("applications/{id:guid}/status")]
    public async Task<IActionResult> GetStatus(Guid id)
    {
        // Reuse the existing service method; extract only status-relevant fields
        var result = await _visaService.GetByIdAsync(id);
        if (!result.Success) return NotFound(result);

        var status = new
        {
            result.Data!.Id,
            result.Data.Status,
            result.Data.SubmissionDate,
            result.Data.ReviewDate,
            result.Data.ReviewedBy,
            result.Data.Notes
        };
        return Ok(status);
    }
}
