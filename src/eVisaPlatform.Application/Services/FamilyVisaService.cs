using AutoMapper;
using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Family;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;

namespace eVisaPlatform.Application.Services;

public class FamilyVisaService : IFamilyVisaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FamilyVisaService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<FamilyMemberResponseDto> AddFamilyMemberAsync(Guid userId, CreateFamilyMemberDto dto)
    {
        var application = await _unitOfWork.VisaApplications.GetByIdAsync(dto.ApplicationId);
        if (application == null || application.UserId != userId)
            throw new Exception("Application not found or unauthorized.");

        var member = new FamilyMember
        {
            Id = Guid.NewGuid(),
            ApplicationId = dto.ApplicationId,
            FullName = dto.FullName,
            PassportNumber = dto.PassportNumber,
            Age = dto.Age,
            Relationship = dto.Relationship
        };

        await _unitOfWork.FamilyMembers.AddAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<FamilyMemberResponseDto>(member);
    }

    public async Task<IEnumerable<FamilyMemberResponseDto>> GetFamilyMembersAsync(Guid userId, Guid applicationId)
    {
        var application = await _unitOfWork.VisaApplications.GetByIdAsync(applicationId);
        if (application == null || application.UserId != userId)
            throw new Exception("Application not found or unauthorized.");

        var members = await _unitOfWork.FamilyMembers.GetByApplicationIdAsync(applicationId);
        return _mapper.Map<IEnumerable<FamilyMemberResponseDto>>(members);
    }

    public async Task<FamilyMemberResponseDto> GetByIdAsync(Guid userId, Guid memberId)
    {
        var member = await _unitOfWork.FamilyMembers.GetByIdAsync(memberId);
        if (member == null)
            throw new Exception("Family member not found.");
        var application = await _unitOfWork.VisaApplications.GetByIdAsync(member.ApplicationId);
        if (application == null || application.UserId != userId)
            throw new Exception("Unauthorized.");
        return _mapper.Map<FamilyMemberResponseDto>(member);
    }

    public async Task<IEnumerable<FamilyMemberResponseDto>> GetAllAsync()
    {
        var all = await _unitOfWork.FamilyMembers.GetAllAsync();
        return _mapper.Map<IEnumerable<FamilyMemberResponseDto>>(all);
    }

    public async Task DeleteFamilyMemberAsync(Guid userId, Guid memberId)
    {
        var member = await _unitOfWork.FamilyMembers.GetByIdAsync(memberId);
        if (member == null)
            throw new Exception("Family member not found.");

        var application = await _unitOfWork.VisaApplications.GetByIdAsync(member.ApplicationId);
        if (application == null || application.UserId != userId)
            throw new Exception("Unauthorized.");

        _unitOfWork.FamilyMembers.Delete(member);
        await _unitOfWork.SaveChangesAsync();
    }
}
