using eVisaPlatform.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace eVisaPlatform.Application.DTOs.Payment;

/// <summary>Input for initiating a visa fee payment.</summary>
public class CreatePaymentDto
{
    [Required] public Guid ApplicationId { get; set; }

    [Required, Range(0.01, 100000)]
    public decimal Amount { get; set; }

    [MaxLength(3)] public string Currency { get; set; } = "USD";

    [Required] public PaymentMethod Method { get; set; }

    [MaxLength(500)] public string? Notes { get; set; }
}

/// <summary>API response shape for payment details.</summary>
public class PaymentResponseDto
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string? TransactionReference { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
