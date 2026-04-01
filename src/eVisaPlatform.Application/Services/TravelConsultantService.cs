using AutoMapper;
using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Consultants;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;

namespace eVisaPlatform.Application.Services;

public class TravelConsultantService : ITravelConsultantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TravelConsultantService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TravelConsultantResponseDto> AddConsultantAsync(CreateTravelConsultantDto dto)
    {
        var consultant = new TravelConsultant
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone
        };

        await _unitOfWork.TravelConsultants.AddAsync(consultant);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TravelConsultantResponseDto>(consultant);
    }

    public async Task<IEnumerable<TravelConsultantResponseDto>> GetConsultantsAsync()
    {
        var consultants = await _unitOfWork.TravelConsultants.GetAllAsync();
        return _mapper.Map<IEnumerable<TravelConsultantResponseDto>>(consultants);
    }

    public async Task AssignConsultantAsync(Guid consultantId, Guid applicationId)
    {
        var application = await _unitOfWork.VisaApplications.GetByIdAsync(applicationId);
        if (application == null)
            throw new Exception("Application not found.");

        var consultant = await _unitOfWork.TravelConsultants.GetByIdAsync(consultantId);
        if (consultant == null)
            throw new Exception("Travel consultant not found.");

        application.TravelConsultantId = consultantId;
        _unitOfWork.VisaApplications.Update(application);
        await _unitOfWork.SaveChangesAsync();
    }
}
