using eVisaPlatform.Application.DTOs.Payment;

namespace eVisaPlatform.Application.Interfaces;

public interface IPaymentService
{
    /// <summary>Process a new visa fee payment for an application.</summary>
    Task<PaymentResponseDto> ProcessPaymentAsync(Guid userId, CreatePaymentDto dto);

    /// <summary>Get payment details and current status by payment ID.</summary>
    Task<PaymentResponseDto> GetByIdAsync(Guid id);

    /// <summary>Get all payments for a specific visa application.</summary>
    Task<IEnumerable<PaymentResponseDto>> GetByApplicationIdAsync(Guid applicationId);
}
