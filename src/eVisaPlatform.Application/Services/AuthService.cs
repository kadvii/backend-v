using AutoMapper;
using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Auth;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace eVisaPlatform.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(IUnitOfWork unitOfWork, IJwtTokenService jwtTokenService, IPasswordHasher<User> passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
        if (user == null)
            return ApiResponse<LoginResponseDto>.Fail("Invalid credentials.");

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed)
            return ApiResponse<LoginResponseDto>.Fail("Invalid credentials.");

        // Revoke old tokens
        await _unitOfWork.RefreshTokens.RevokeAllUserTokensAsync(user.Id);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<LoginResponseDto>.Ok(new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        });
    }

    public async Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var token = await _unitOfWork.RefreshTokens.GetByTokenAsync(dto.RefreshToken);
        if (token == null || token.IsRevoked || token.ExpiresAt < DateTime.UtcNow)
            return ApiResponse<LoginResponseDto>.Fail("Invalid or expired refresh token.");

        var user = await _unitOfWork.Users.GetByIdAsync(token.UserId);
        if (user == null)
            return ApiResponse<LoginResponseDto>.Fail("User not found.");

        // Rotate token
        token.IsRevoked = true;
        _unitOfWork.RefreshTokens.Update(token);

        var newRefreshTokenValue = _jwtTokenService.GenerateRefreshToken();
        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<LoginResponseDto>.Ok(new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        });
    }

    public async Task<ApiResponse> LogoutAsync(LogoutDto dto)
    {
        var token = await _unitOfWork.RefreshTokens.GetByTokenAsync(dto.RefreshToken);
        if (token == null)
            return ApiResponse.Fail("Token not found.");

        token.IsRevoked = true;
        _unitOfWork.RefreshTokens.Update(token);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse.Ok("Logged out successfully.");
    }

    public async Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterDto dto)
    {
        // 1. التحقق من تطابق كلمتي المرور
        if (dto.Password != dto.ConfirmPassword)
            return ApiResponse<RegisterResponseDto>.Fail("Password and ConfirmPassword do not match.");

        // 2. التحقق من عدم وجود مستخدم بنفس البريد الإلكتروني
        var existingUser = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
        if (existingUser != null)
            return ApiResponse<RegisterResponseDto>.Fail("Email is already registered.");

        // 3. تشفير كلمة المرور باستخدام IPasswordHasher الموجود في الخدمة
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
            CreatedAt = DateTime.UtcNow
        };
        newUser.PasswordHash = _passwordHasher.HashPassword(newUser, dto.Password);

        // 4. حفظ المستخدم في قاعدة البيانات
        await _unitOfWork.Users.AddAsync(newUser);

        // 5. إنشاء Refresh Token
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();
        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = newUser.Id,
            Token = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
        await _unitOfWork.SaveChangesAsync();

        // 6. توليد JWT Access Token وإرجاع الرد
        var accessToken = _jwtTokenService.GenerateAccessToken(newUser);
        return ApiResponse<RegisterResponseDto>.Ok(new RegisterResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            FullName = newUser.FullName,
            Email = newUser.Email
        });
    }
}
