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
        _mapper     = mapper;
    }

    // ── GET ALL (Admin/Employee) ──────────────────────────────────────────────
    public async Task<ApiResponse<IEnumerable<VisaApplicationResponseDto>>> GetAllAsync()
    {
        var apps = await _unitOfWork.VisaApplications.GetAllWithDetailsAsync();
        return ApiResponse<IEnumerable<VisaApplicationResponseDto>>.Ok(
            _mapper.Map<IEnumerable<VisaApplicationResponseDto>>(apps));
    }

    // ── GET MY REQUESTS (Authenticated User) ─────────────────────────────────
    public async Task<ApiResponse<IEnumerable<VisaApplicationResponseDto>>> GetMyRequestsAsync(Guid userId)
    {
        var apps = await _unitOfWork.VisaApplications.GetByUserIdAsync(userId);
        return ApiResponse<IEnumerable<VisaApplicationResponseDto>>.Ok(
            _mapper.Map<IEnumerable<VisaApplicationResponseDto>>(apps));
    }

    // ── GET BY ID (Owner or Admin) ────────────────────────────────────────────
    public async Task<ApiResponse<VisaApplicationResponseDto>> GetByIdAsync(
        Guid id, Guid requestingUserId, bool isAdmin)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");

        // Non-admins can only view their own applications
        if (!isAdmin && app.UserId != requestingUserId)
            return ApiResponse<VisaApplicationResponseDto>.Fail("You are not authorised to view this application.");

        return ApiResponse<VisaApplicationResponseDto>.Ok(
            _mapper.Map<VisaApplicationResponseDto>(app));
    }

    // ── APPLY (Create) ────────────────────────────────────────────────────────
    public async Task<ApiResponse<VisaApplicationResponseDto>> CreateAsync(
        Guid userId, CreateVisaApplicationDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("User not found.");

        var application = new VisaApplication
        {
            Id             = Guid.NewGuid(),
            UserId         = userId,
            VisaType       = dto.VisaType,
            Status         = VisaStatus.Pending,
            Notes          = dto.Notes,
            SubmissionDate = DateTime.UtcNow
        };
        await _unitOfWork.VisaApplications.AddAsync(application);

        // Send in-app notification
        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            Id        = Guid.NewGuid(),
            UserId    = userId,
            Title     = "Visa Application Submitted",
            Message   = $"Your {dto.VisaType} visa application has been submitted and is pending review.",
            CreatedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();

        // Re-fetch to populate navigation properties for response
        var created = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(application.Id);
        return ApiResponse<VisaApplicationResponseDto>.Ok(
            _mapper.Map<VisaApplicationResponseDto>(created),
            "Visa application submitted successfully.");
    }

    // ── UPDATE ────────────────────────────────────────────────────────────────
    public async Task<ApiResponse<VisaApplicationResponseDto>> UpdateAsync(
        Guid id, Guid userId, UpdateVisaApplicationDto dto)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");
        if (app.UserId != userId)
            return ApiResponse<VisaApplicationResponseDto>.Fail("You are not authorised to update this application.");
        if (app.Status != VisaStatus.Pending)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Only Pending applications can be updated.");

        if (dto.VisaType.HasValue) app.VisaType = dto.VisaType.Value;
        if (dto.Notes != null)     app.Notes    = dto.Notes;

        _unitOfWork.VisaApplications.Update(app);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<VisaApplicationResponseDto>.Ok(
            _mapper.Map<VisaApplicationResponseDto>(app));
    }

    // ── APPROVE (Admin/Employee) ──────────────────────────────────────────────
    public async Task<ApiResponse<VisaApplicationResponseDto>> ApproveAsync(
        Guid id, string reviewerEmail, ReviewVisaApplicationDto dto)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");
        if (app.Status == VisaStatus.Approved)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application is already approved.");

        app.Status     = VisaStatus.Approved;
        app.ReviewedBy = reviewerEmail;
        app.ReviewDate = DateTime.UtcNow;
        if (dto.Notes != null) app.Notes = dto.Notes;

        _unitOfWork.VisaApplications.Update(app);

        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            Id      = Guid.NewGuid(),
            UserId  = app.UserId,
            Title   = "Visa Application Approved ✅",
            Message = $"Congratulations! Your {app.VisaType} visa application has been approved.",
            CreatedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<VisaApplicationResponseDto>.Ok(
            _mapper.Map<VisaApplicationResponseDto>(app), "Application approved.");
    }

    // ── REJECT (Admin/Employee) ───────────────────────────────────────────────
    public async Task<ApiResponse<VisaApplicationResponseDto>> RejectAsync(
        Guid id, string reviewerEmail, ReviewVisaApplicationDto dto)
    {
        var app = await _unitOfWork.VisaApplications.GetByIdWithDetailsAsync(id);
        if (app == null)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application not found.");
        if (app.Status == VisaStatus.Rejected)
            return ApiResponse<VisaApplicationResponseDto>.Fail("Application is already rejected.");

        app.Status     = VisaStatus.Rejected;
        app.ReviewedBy = reviewerEmail;
        app.ReviewDate = DateTime.UtcNow;
        if (dto.Notes != null) app.Notes = dto.Notes;

        _unitOfWork.VisaApplications.Update(app);

        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            Id      = Guid.NewGuid(),
            UserId  = app.UserId,
            Title   = "Visa Application Decision",
            Message = $"Your {app.VisaType} visa application has been rejected. Reason: {dto.Notes}",
            CreatedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<VisaApplicationResponseDto>.Ok(
            _mapper.Map<VisaApplicationResponseDto>(app), "Application rejected.");
    }
}
