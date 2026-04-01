using AutoMapper;
using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Agents;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;

namespace eVisaPlatform.Application.Services;

public class VisaAgentService : IVisaAgentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VisaAgentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VisaAgentResponseDto> AddAgentAsync(CreateVisaAgentDto dto)
    {
        var agent = new VisaAgent
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Company = dto.Company,
            PerformanceScore = 100 // Starting default score
        };

        await _unitOfWork.VisaAgents.AddAsync(agent);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<VisaAgentResponseDto>(agent);
    }

    public async Task<IEnumerable<VisaAgentResponseDto>> GetAgentsAsync()
    {
        var agents = await _unitOfWork.VisaAgents.GetAllAsync();
        return _mapper.Map<IEnumerable<VisaAgentResponseDto>>(agents);
    }

    public async Task AssignAgentAsync(Guid agentId, Guid applicationId)
    {
        var application = await _unitOfWork.VisaApplications.GetByIdAsync(applicationId);
        if (application == null)
            throw new Exception("Application not found.");

        var agent = await _unitOfWork.VisaAgents.GetByIdAsync(agentId);
        if (agent == null)
            throw new Exception("Visa agent not found.");

        application.VisaAgentId = agentId;
        _unitOfWork.VisaApplications.Update(application);
        await _unitOfWork.SaveChangesAsync();
    }
}
