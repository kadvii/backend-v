using AutoMapper;
using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Visa;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;
using eVisaPlatform.Domain.Enums;

namespace eVisaPlatform.Application.Services;

public class VisaApplicationService : IVisaApplicationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VisaApplicationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<IEnumerable<VisaApplicationResponseDto>>> GetAllAsync()
    {
        var apps = await _unitOfWork.VisaApplications.GetAllWithDetailsAsync();
        return ApiResponse<IEnumerable<VisaApplicationResponseDto>>.Ok(_mapper.Map<IEnumerable<VisaApplicationResponseDto>>(apps));
    }

    public async Task<ApiResponse<VisaApplicationResponseDto>> GetByIdAsync(Guid id)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");
        return ApiResponse<VisaApplicationResponseDto>.Ok(_mapper.Map<VisaApplicationResponseDto>(app));
    }

    public async Task<ApiResponse<VisaApplicationResponseDto>> CreateAsync(Guid userId, CreateVisaApplicationDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("User not found.");

        var application = new VisaApplication
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            VisaType = dto.VisaType,
            Status = VisaStatus.Pending,
            Notes = dto.Notes,
            SubmissionDate = DateTime.UtcNow
        };
        await _unitOfWork.VisaApplications.AddAsync(application);

        // Create notification
        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = "Visa Application Submitted",
            Message = $"Your {dto.VisaType} visa application has been submitted and is pending review.",
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();

        // Re-fetch with details
        var created = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(application.Id);
        return ApiResponse<VisaApplicationResponseDto>.Ok(_mapper.Map<VisaApplicationResponseDto>(created), "Application submitted.");
    }

    public async Task<ApiResponse<VisaApplicationResponseDto>> UpdateAsync(Guid id, Guid userId, UpdateVisaApplicationDto dto)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");
        if (app.UserId != userId)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Unauthorized.");
        if (app.Status != VisaStatus.Pending)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Only pending applications can be updated.");

        if (dto.VisaType.HasValue)
            app.VisaType = dto.VisaType.Value;
        if (dto.Notes != null)
            app.Notes = dto.Notes;

        _unitOfWork.VisaApplications.Update(app);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<VisaApplicationResponseDto>.Ok(_mapper.Map<VisaApplicationResponseDto>(app));
    }

    public async Task<ApiResponse<VisaApplicationResponseDto>> ApproveAsync(Guid id, string reviewerEmail, ReviewVisaApplicationDto dto)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");
        if (app.Status == VisaStatus.Approved)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application is already approved.");

        app.Status = VisaStatus.Approved;
        app.ReviewedBy = reviewerEmail;
        app.ReviewDate = DateTime.UtcNow;
        if (dto.Notes != null)
            app.Notes = dto.Notes;

        _unitOfWork.VisaApplications.Update(app);

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = app.UserId,
            Title = "Visa Application Approved",
            Message = $"Congratulations! Your {app.VisaType} visa application has been approved.",
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<VisaApplicationResponseDto>.Ok(_mapper.Map<VisaApplicationResponseDto>(app), "Application approved.");
    }

    public async Task<ApiResponse<VisaApplicationResponseDto>> RejectAsync(Guid id, string reviewerEmail, ReviewVisaApplicationDto dto)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");
        if (app.Status == VisaStatus.Rejected)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application is already rejected.");

        app.Status = VisaStatus.Rejected;
        app.ReviewedBy = reviewerEmail;
        app.ReviewDate = DateTime.UtcNow;
        if (dto.Notes != null)
            app.Notes = dto.Notes;

        _unitOfWork.VisaApplications.Update(app);

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = app.UserId,
            Title = "Visa Application Rejected",
            Message = $"Unfortunately, your {app.VisaType} visa application has been rejected. {dto.Notes}",
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<VisaApplicationResponseDto>.Ok(_mapper.Map<VisaApplicationResponseDto>(app), "Application rejected.");
    }
}
