using AutoMapper;
using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Guarantee;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;
using eVisaPlatform.Domain.Enums;

namespace eVisaPlatform.Application.Services;

public class VisaGuaranteeService : IVisaGuaranteeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VisaGuaranteeService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GuaranteeRequestResponseDto>> GetAllAsync()
    {
        var all = await _unitOfWork.GuaranteeRequests.GetAllAsync();
        return _mapper.Map<IEnumerable<GuaranteeRequestResponseDto>>(all);
    }

    public async Task<GuaranteeRequestResponseDto> GetByIdAsync(Guid guaranteeId)
    {
        var guarantee = await _unitOfWork.GuaranteeRequests.GetByIdAsync(guaranteeId);
        if (guarantee == null)
            throw new Exception("Guarantee request not found.");
        return _mapper.Map<GuaranteeRequestResponseDto>(guarantee);
    }

    public async Task<GuaranteeRequestResponseDto> CreateGuaranteeRequestAsync(Guid applicationId)
    {
        var application = await _unitOfWork.VisaApplications.GetByIdAsync(applicationId);
        if (application == null)
            throw new Exception("Application not found.");

        var existingGuarantee = await _unitOfWork.GuaranteeRequests.GetByApplicationIdAsync(applicationId);
        if (existingGuarantee != null)
            throw new Exception("Guarantee request already exists for this application.");

        var guarantee = new GuaranteeRequest
        {
            Id = Guid.NewGuid(),
            ApplicationId = applicationId,
            RiskScore = 0,
            Status = GuaranteeStatus.Pending,
            Notes = "Awaiting evaluation"
        };

        await _unitOfWork.GuaranteeRequests.AddAsync(guarantee);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<GuaranteeRequestResponseDto>(guarantee);
    }

    public async Task<GuaranteeRequestResponseDto> EvaluateRiskAsync(Guid guaranteeId, EvaluateGuaranteeDto dto)
    {
        var guarantee = await _unitOfWork.GuaranteeRequests.GetByIdAsync(guaranteeId);
        if (guarantee == null)
            throw new Exception("Guarantee request not found.");

        guarantee.RiskScore = dto.RiskScore;
        if (!string.IsNullOrEmpty(dto.Notes))
        {
            guarantee.Notes = dto.Notes;
        }

        _unitOfWork.GuaranteeRequests.Update(guarantee);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<GuaranteeRequestResponseDto>(guarantee);
    }

    public async Task ApproveGuaranteeAsync(Guid guaranteeId)
    {
        var guarantee = await _unitOfWork.GuaranteeRequests.GetByIdAsync(guaranteeId);
        if (guarantee == null)
            throw new Exception("Guarantee request not found.");

        guarantee.Status = GuaranteeStatus.Approved;
        
        _unitOfWork.GuaranteeRequests.Update(guarantee);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RejectGuaranteeAsync(Guid guaranteeId)
    {
        var guarantee = await _unitOfWork.GuaranteeRequests.GetByIdAsync(guaranteeId);
        if (guarantee == null)
            throw new Exception("Guarantee request not found.");

        guarantee.Status = GuaranteeStatus.Rejected;
        
        _unitOfWork.GuaranteeRequests.Update(guarantee);
        await _unitOfWork.SaveChangesAsync();
    }
}
