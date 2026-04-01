using eVisaPlatform.Application.DTOs.Guarantee;

namespace eVisaPlatform.Application.Interfaces;

public interface IVisaGuaranteeService
{
    Task<IEnumerable<GuaranteeRequestResponseDto>> GetAllAsync();
    Task<GuaranteeRequestResponseDto> GetByIdAsync(Guid guaranteeId);
    Task<GuaranteeRequestResponseDto> CreateGuaranteeRequestAsync(Guid applicationId);
    Task<GuaranteeRequestResponseDto> EvaluateRiskAsync(Guid guaranteeId, EvaluateGuaranteeDto dto);
    Task ApproveGuaranteeAsync(Guid guaranteeId);
    Task RejectGuaranteeAsync(Guid guaranteeId);
}
