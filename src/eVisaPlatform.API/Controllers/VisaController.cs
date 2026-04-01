using eVisaPlatform.Application.DTOs.Visa;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eVisaPlatform.API.Controllers;

/// <summary>
/// Visa application lifecycle: apply, track, approve/reject.
/// Route convention: /api/visa
/// </summary>
[ApiController]
[Route("api/visa")]
[Authorize]
[Produces("application/json")]
public class VisaController : ControllerBase
{
    private readonly IVisaApplicationService _visaService;
    private readonly IVisaGuaranteeService _guaranteeService;

    public VisaController(
        IVisaApplicationService visaService,
        IVisaGuaranteeService guaranteeService)
    {
        _visaService    = visaService;
        _guaranteeService = guaranteeService;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User.FindFirstValue("sub")
                   ?? Guid.Empty.ToString());

    private string CurrentUserEmail =>
        User.FindFirstValue(ClaimTypes.Email)
        ?? User.FindFirstValue("email")
        ?? string.Empty;

    private bool IsAdminOrEmployee =>
        User.IsInRole("Admin") || User.IsInRole("Employee");

    // ── Admin: list all ───────────────────────────────────────────────────────
    /// <summary>Get all visa applications [Admin/Employee only]</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _visaService.GetAllAsync();
        return Ok(result);
    }

    // ── User: my own requests ─────────────────────────────────────────────────
    /// <summary>Get the authenticated user's own visa applications</summary>
    [HttpGet("my-requests")]
    public async Task<IActionResult> GetMyRequests()
    {
        var result = await _visaService.GetMyRequestsAsync(CurrentUserId);
        return Ok(result);
    }

    // ── GET single (owner or admin) ───────────────────────────────────────────
    /// <summary>Get a single visa application by ID — owner or Admin/Employee only</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _visaService.GetByIdAsync(id, CurrentUserId, IsAdminOrEmployee);
        return result.Success ? Ok(result) : NotFound(result);
    }

    // ── APPLY ─────────────────────────────────────────────────────────────────
    /// <summary>Submit a new visa application</summary>
    [HttpPost("apply")]
    public async Task<IActionResult> Apply([FromBody] CreateVisaApplicationDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _visaService.CreateAsync(CurrentUserId, dto);
        return result.Success
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
            : BadRequest(result);
    }

    // ── UPDATE ────────────────────────────────────────────────────────────────
    /// <summary>Update a Pending visa application [Owner only]</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVisaApplicationDto dto)
    {
        var result = await _visaService.UpdateAsync(id, CurrentUserId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // ── APPROVE (Admin/Employee) ──────────────────────────────────────────────
    /// <summary>Approve a visa application [Admin/Employee only]</summary>
    [HttpPut("{id:guid}/approve")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ReviewVisaApplicationDto dto)
    {
        var result = await _visaService.ApproveAsync(id, CurrentUserEmail, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // ── REJECT (Admin/Employee) ───────────────────────────────────────────────
    /// <summary>Reject a visa application [Admin/Employee only]</summary>
    [HttpPut("{id:guid}/reject")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] ReviewVisaApplicationDto dto)
    {
        var result = await _visaService.RejectAsync(id, CurrentUserEmail, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // ── STATUS (public lightweight check for applicant) ───────────────────────
    /// <summary>Lightweight status check for an applicant — returns status, dates, notes</summary>
    [HttpGet("{id:guid}/status")]
    public async Task<IActionResult> GetStatus(Guid id)
    {
        var result = await _visaService.GetByIdAsync(id, CurrentUserId, IsAdminOrEmployee);
        if (!result.Success) return NotFound(result);

        return Ok(new
        {
            result.Data!.Id,
            result.Data.Status,
            result.Data.SubmissionDate,
            result.Data.ReviewDate,
            result.Data.ReviewedBy,
            result.Data.Notes
        });
    }

    // ── GUARANTEE ─────────────────────────────────────────────────────────────

    /// <summary>Add a guarantee to a visa application [Owner only]</summary>
    [HttpPost("{id:guid}/add-guarantee")]
    public async Task<IActionResult> AddGuarantee(Guid id)
    {
        var result = await _guaranteeService.AddGuaranteeToVisaAsync(id, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id }, result);
    }

    /// <summary>Request a refund on the guarantee when visa is Rejected [Owner only]</summary>
    [HttpPost("{id:guid}/refund")]
    public async Task<IActionResult> RequestRefund(Guid id)
    {
        var result = await _guaranteeService.RequestRefundAsync(id, CurrentUserId);
        return Ok(result);
    }
}
