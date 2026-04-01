using eVisaPlatform.Application.DTOs.Payment;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eVisaPlatform.API.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());

    /// <summary>
    /// POST /api/payments
    /// Process a visa fee payment for an application.
    /// Returns 201 Created with the new payment record.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ProcessPayment([FromBody] CreatePaymentDto dto)
    {
        // Validate model binding first
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _paymentService.ProcessPaymentAsync(CurrentUserId, dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// GET /api/payments/{id}
    /// Track the status of a specific payment.
    /// Returns 404 if not found.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _paymentService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// GET /api/payments/application/{applicationId}
    /// Get all payments for a specific visa application.
    /// </summary>
    [HttpGet("application/{applicationId:guid}")]
    public async Task<IActionResult> GetByApplication(Guid applicationId)
    {
        var result = await _paymentService.GetByApplicationIdAsync(applicationId);
        return Ok(result);
    }
}
