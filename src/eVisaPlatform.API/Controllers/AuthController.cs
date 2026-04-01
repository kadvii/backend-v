using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Auth;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eVisaPlatform.API.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Login with email and password</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    /// <summary>Refresh access token using a valid refresh token</summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.RefreshTokenAsync(dto);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    /// <summary>Logout and invalidate refresh token</summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutDto dto)
    {
        var result = await _authService.LogoutAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Register a new user account</summary>
    /// <remarks>
    /// Creates a new user, hashes the password securely, and returns a JWT token
    /// so the user is logged in immediately after registration.
    /// </remarks>
    /// <param name="dto">User registration data (FullName, Email, Password, ConfirmPassword)</param>
    /// <response code="200">Registration successful — returns JWT access token</response>
    /// <response code="400">Validation failed or email already exists</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authService.RegisterAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
