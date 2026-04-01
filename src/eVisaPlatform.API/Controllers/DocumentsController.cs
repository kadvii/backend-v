using eVisaPlatform.Application.DTOs.Document;
using eVisaPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eVisaPlatform.API.Controllers;

[ApiController]
[Route("api/documents")]
[Authorize]
[Produces("application/json")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    public class UploadRequest
    {
        public required IFormFile File { get; set; }
        public Guid ApplicationId { get; set; }
        public eVisaPlatform.Domain.Enums.DocumentType FileType { get; set; }
    }

    /// <summary>Upload a document for a visa application</summary>
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] UploadRequest uploadRequest)
    {
        var dto = new UploadDocumentDto { ApplicationId = uploadRequest.ApplicationId, FileType = uploadRequest.FileType };
        var result = await _documentService.UploadAsync(uploadRequest.File, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Get all documents for a visa application</summary>
    [HttpGet("{applicationId:guid}")]
    public async Task<IActionResult> GetByApplication(Guid applicationId)
    {
        var result = await _documentService.GetByApplicationIdAsync(applicationId);
        return Ok(result);
    }

    /// <summary>Get a single document by its ID</summary>
    [HttpGet("doc/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _documentService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Get all documents (Admin/Employee only)</summary>
    [HttpGet("all")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _documentService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>Delete a document by ID</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _documentService.DeleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
