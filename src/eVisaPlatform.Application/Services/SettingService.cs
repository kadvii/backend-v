using AutoMapper;
using eVisaPlatform.Application.DTOs.Setting;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;

namespace eVisaPlatform.Application.Services;

public class SettingService : ISettingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SettingService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    /// <summary>
    /// Returns all settings. Admins see all entries;
    /// non-admins only see IsPublic=true settings.
    /// </summary>
    public async Task<IEnumerable<SettingResponseDto>> GetAllAsync(bool isAdmin = false)
    {
        var all = await _unitOfWork.Settings.GetAllAsync();
        var filtered = isAdmin ? all : all.Where(s => s.IsPublic);
        return _mapper.Map<IEnumerable<SettingResponseDto>>(filtered);
    }

    /// <summary>
    /// Looks up a setting by its unique key and updates its value, description,
    /// and visibility. Creates the entry if it doesn't exist (upsert behaviour).
    /// </summary>
    public async Task<SettingResponseDto> UpdateAsync(string key, UpdateSettingDto dto, string updatedByEmail)
    {
        // Validate the key is not empty
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Setting key must not be empty.");

        var setting = await _unitOfWork.Settings.GetByKeyAsync(key);

        if (setting == null)
        {
            // Upsert: create the setting if it doesn't exist yet
            setting = new SystemSetting
            {
                Id = Guid.NewGuid(),
                Key = key
            };
            await _unitOfWork.Settings.AddAsync(setting);
        }

        // Apply updates
        setting.Value       = dto.Value;
        setting.UpdatedAt   = DateTime.UtcNow;
        setting.UpdatedBy   = updatedByEmail;

        if (dto.Description != null) setting.Description = dto.Description;
        if (dto.IsPublic.HasValue) setting.IsPublic = dto.IsPublic.Value;

        _unitOfWork.Settings.Update(setting);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<SettingResponseDto>(setting);
    }
}
