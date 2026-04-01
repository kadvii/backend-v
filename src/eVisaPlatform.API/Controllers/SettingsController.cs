using eVisaPlatform.Application.DTOs.Setting;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eVisaPlatform.API.Controllers;

[ApiController]
[Route("api/settings")]
[Produces("application/json")]
public class SettingsController : ControllerBase
{
    private readonly ISettingService _settingService;

    public SettingsController(ISettingService settingService)
    {
        _settingService = settingService;
    }

    private bool IsAdmin => User.IsInRole("Admin");

    private string CurrentUserEmail =>
        User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email") ?? "system";

    /// <summary>
    /// GET /api/settings
    /// Retrieve system configuration settings.
    /// Admins see all settings; authenticated users see only public settings.
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll()
    {
        var result = await _settingService.GetAllAsync(IsAdmin);
        return Ok(result);
    }

    /// <summary>
    /// PUT /api/settings/{key}
    /// Update a configuration value by its unique key.
    /// Admin only. Creates the key if it does not exist.
    /// Returns 400 for invalid input, 200 on success.
    /// </summary>
    [HttpPut("{key}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(string key, [FromBody] UpdateSettingDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _settingService.UpdateAsync(key, dto, CurrentUserEmail);
        return Ok(result);
    }
}
