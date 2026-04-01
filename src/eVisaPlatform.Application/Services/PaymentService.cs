using AutoMapper;
using eVisaPlatform.Application.DTOs.Payment;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;
using eVisaPlatform.Domain.Enums;

namespace eVisaPlatform.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PaymentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    /// <summary>
    /// Validates the application exists, creates a Payment record in Pending state,
    /// simulates external gateway confirmation, and marks it Paid.
    /// </summary>
    public async Task<PaymentResponseDto> ProcessPaymentAsync(Guid userId, CreatePaymentDto dto)
    {
        // 1. Verify the linked application exists
        var app = await _unitOfWork.VisaApplications.GetByIdAsync(dto.ApplicationId)
            ?? throw new KeyNotFoundException("Visa application not found.");

        // 2. Prevent duplicate payment for same application (optional business rule)
        var existing = await _unitOfWork.Payments.GetByApplicationIdAsync(dto.ApplicationId);
        if (existing.Any(p => p.Status == PaymentStatus.Paid))
            throw new InvalidOperationException("A successful payment already exists for this application.");

        // 3. Create payment record
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            ApplicationId = dto.ApplicationId,
            UserId = userId,
            Amount = dto.Amount,
            Currency = dto.Currency,
            Method = dto.Method,
            Notes = dto.Notes,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            // Simulate a transaction reference from a payment gateway
            TransactionReference = $"TXN-{Guid.NewGuid():N}".ToUpper()[..20]
        };

        // 4. In production this is where you'd call a payment gateway (Stripe, PayPal, etc.)
        // For now we simulate success and mark as Paid immediately.
        payment.Status = PaymentStatus.Paid;
        payment.PaidAt = DateTime.UtcNow;

        await _unitOfWork.Payments.AddAsync(payment);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<PaymentResponseDto>(payment);
    }

    /// <summary>Fetch a single payment with its current status.</summary>
    public async Task<PaymentResponseDto> GetByIdAsync(Guid id)
    {
        var payment = await _unitOfWork.Payments.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Payment not found.");
        return _mapper.Map<PaymentResponseDto>(payment);
    }

    /// <summary>Fetch all payments linked to a visa application.</summary>
    public async Task<IEnumerable<PaymentResponseDto>> GetByApplicationIdAsync(Guid applicationId)
    {
        var payments = await _unitOfWork.Payments.GetByApplicationIdAsync(applicationId);
        return _mapper.Map<IEnumerable<PaymentResponseDto>>(payments);
    }
}
