using eVisaPlatform.Application.DTOs.Consultants;

namespace eVisaPlatform.Application.Interfaces;

public interface ITravelConsultantService
{
    Task<TravelConsultantResponseDto> AddConsultantAsync(CreateTravelConsultantDto dto);
    Task<IEnumerable<TravelConsultantResponseDto>> GetConsultantsAsync();
    Task AssignConsultantAsync(Guid consultantId, Guid applicationId);
}
