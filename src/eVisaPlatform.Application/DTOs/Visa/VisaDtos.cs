using eVisaPlatform.Domain.Enums;

namespace eVisaPlatform.Application.DTOs.Visa;

public class CreateVisaApplicationDto
{
    public VisaType VisaType { get; set; }
    public string? Notes { get; set; }
}

public class UpdateVisaApplicationDto
{
    public VisaType? VisaType { get; set; }
    public string? Notes { get; set; }
}

public class ReviewVisaApplicationDto
{
    public string? Notes { get; set; }
}

public class VisaApplicationResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public string VisaType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime SubmissionDate { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewDate { get; set; }
    public string? Notes { get; set; }
}
