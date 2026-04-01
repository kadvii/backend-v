using eVisaPlatform.Application.DTOs.Agents;

namespace eVisaPlatform.Application.Interfaces;

public interface IVisaAgentService
{
    Task<VisaAgentResponseDto> AddAgentAsync(CreateVisaAgentDto dto);
    Task<IEnumerable<VisaAgentResponseDto>> GetAgentsAsync();
    Task AssignAgentAsync(Guid agentId, Guid applicationId);
}
