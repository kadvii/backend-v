namespace eVisaPlatform.Application.DTOs.Agents;

public class VisaAgentResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public int PerformanceScore { get; set; }
}
