using eVisaPlatform.Application.DTOs.Setting;

namespace eVisaPlatform.Application.Interfaces;

public interface ISettingService
{
    /// <summary>Get all system settings (admins see all, public users see only IsPublic=true).</summary>
    Task<IEnumerable<SettingResponseDto>> GetAllAsync(bool isAdmin = false);

    /// <summary>Update a system setting value by key.</summary>
    Task<SettingResponseDto> UpdateAsync(string key, UpdateSettingDto dto, string updatedByEmail);
}
