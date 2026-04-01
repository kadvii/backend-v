using eVisaPlatform.Application.DTOs.Visa;
using eVisaPlatform.Application.Common;

namespace eVisaPlatform.Application.Interfaces;

public interface IVisaApplicationService
{
    Task<ApiResponse<IEnumerable<VisaApplicationResponseDto>>> GetAllAsync();
    Task<ApiResponse<IEnumerable<VisaApplicationResponseDto>>> GetMyRequestsAsync(Guid userId);
    Task<ApiResponse<VisaApplicationResponseDto>> GetByIdAsync(Guid id, Guid requestingUserId, bool isAdmin);
    Task<ApiResponse<VisaApplicationResponseDto>> CreateAsync(Guid userId, CreateVisaApplicationDto dto);
    Task<ApiResponse<VisaApplicationResponseDto>> UpdateAsync(Guid id, Guid userId, UpdateVisaApplicationDto dto);
    Task<ApiResponse<VisaApplicationResponseDto>> ApproveAsync(Guid id, string reviewerEmail, ReviewVisaApplicationDto dto);
    Task<ApiResponse<VisaApplicationResponseDto>> RejectAsync(Guid id, string reviewerEmail, ReviewVisaApplicationDto dto);
}
