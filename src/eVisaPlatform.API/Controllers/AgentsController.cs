using eVisaPlatform.Application.DTOs.Agents;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eVisaPlatform.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Employee")]
public class AgentsController : ControllerBase
{
    private readonly IVisaAgentService _agentService;

    public AgentsController(IVisaAgentService agentService)
    {
        _agentService = agentService;
    }

    [HttpPost]
    public async Task<IActionResult> AddAgent([FromBody] CreateVisaAgentDto dto)
    {
        var agent = await _agentService.AddAgentAsync(dto);
        return Ok(agent);
    }

    [HttpGet]
    public async Task<IActionResult> GetAgents()
    {
        var agents = await _agentService.GetAgentsAsync();
        return Ok(agents);
    }

    [HttpPut("{id}/assign/{applicationId}")]
    public async Task<IActionResult> AssignAgent(Guid id, Guid applicationId)
    {
        await _agentService.AssignAgentAsync(id, applicationId);
        return NoContent();
    }
}
