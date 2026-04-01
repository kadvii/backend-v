using AutoMapper;
using eVisaPlatform.Application.Common;
using eVisaPlatform.Application.DTOs.Document;
using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace eVisaPlatform.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly string _uploadsPath;

    public DocumentService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        // Resolve wwwroot/uploads path relative to content root
        var contentRoot = AppDomain.CurrentDomain.BaseDirectory;
        _uploadsPath = Path.Combine(contentRoot, "wwwroot", "uploads");
        Directory.CreateDirectory(_uploadsPath);
    }

    public async Task<ApiResponse<DocumentResponseDto>> UploadAsync(IFormFile file, UploadDocumentDto dto)
    {
        if (file == null || file.Length == 0)
            return ApiResponse<DocumentResponseDto>.Fail("No file provided.");

        var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext))
            return ApiResponse<DocumentResponseDto>.Fail("Invalid file type. Allowed: PDF, JPG, PNG.");

        if (file.Length > 10 * 1024 * 1024)
            return ApiResponse<DocumentResponseDto>.Fail("File size must not exceed 10MB.");

        var app = await _unitOfWork.VisaApplications.GetByIdAsync(dto.ApplicationId);
        if (app == null)
            return ApiResponse<DocumentResponseDto>.Fail("Application not found.");

        var uniqueFileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(_uploadsPath, uniqueFileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var document = new Document
        {
            Id = Guid.NewGuid(),
            ApplicationId = dto.ApplicationId,
            FileName = file.FileName,
            FilePath = $"/uploads/{uniqueFileName}",
            FileType = dto.FileType,
            UploadedAt = DateTime.UtcNow
        };
        await _unitOfWork.Documents.AddAsync(document);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<DocumentResponseDto>.Ok(_mapper.Map<DocumentResponseDto>(document), "Document uploaded.");
    }

    public async Task<ApiResponse<IEnumerable<DocumentResponseDto>>> GetByApplicationIdAsync(Guid applicationId)
    {
        var docs = await _unitOfWork.Documents.GetByApplicationIdAsync(applicationId);
        return ApiResponse<IEnumerable<DocumentResponseDto>>.Ok(_mapper.Map<IEnumerable<DocumentResponseDto>>(docs));
    }

    public async Task<ApiResponse<IEnumerable<DocumentResponseDto>>> GetAllAsync()
    {
        var docs = await _unitOfWork.Documents.GetAllAsync();
        return ApiResponse<IEnumerable<DocumentResponseDto>>.Ok(_mapper.Map<IEnumerable<DocumentResponseDto>>(docs));
    }

    public async Task<ApiResponse<DocumentResponseDto>> GetByIdAsync(Guid id)
    {
        var doc = await _unitOfWork.Documents.GetByIdAsync(id);
        if (doc == null)
            return ApiResponse<DocumentResponseDto>.Fail("Document not found.");
        return ApiResponse<DocumentResponseDto>.Ok(_mapper.Map<DocumentResponseDto>(doc));
    }

    public async Task<ApiResponse> DeleteAsync(Guid id)
    {
        var doc = await _unitOfWork.Documents.GetByIdAsync(id);
        if (doc == null)
            return ApiResponse.Fail("Document not found.");

        // Delete physical file
        var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", doc.FilePath.TrimStart('/'));
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        _unitOfWork.Documents.Delete(doc);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse.Ok("Document deleted.");
    }
}
