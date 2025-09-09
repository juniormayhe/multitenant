using Microsoft.AspNetCore.Mvc;
using MultiTenantApi.Models;
using MultiTenantApi.Repositories;
using MultiTenantApi.Services;

namespace MultiTenantApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IRepository<Document> _documentRepository;
    private readonly ITenantService _tenantService;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(
        IRepository<Document> documentRepository,
        ITenantService tenantService,
        ILogger<DocumentsController> logger)
    {
        _documentRepository = documentRepository;
        _tenantService = tenantService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Document>>> GetDocuments(
        [FromQuery] int skip = 0, 
        [FromQuery] int limit = 100)
    {
        var currentTenant = _tenantService.GetCurrentTenant();
        _logger.LogInformation("Fetching documents for tenant: {TenantId}", currentTenant);

        var documents = await _documentRepository.ListAsync(skip, limit);
        return Ok(documents);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Document>> GetDocument(string id)
    {
        var currentTenant = _tenantService.GetCurrentTenant();
        _logger.LogInformation("Fetching document {DocumentId} for tenant: {TenantId}", id, currentTenant);

        var document = await _documentRepository.FindByIdAsync(id);
        
        if (document == null)
        {
            return Problem(
                type: ProblemTypes.ResourceNotFound,
                title: ProblemTypes.GetTitle(ProblemTypes.ResourceNotFound),
                detail: $"Document with ID {id} not found",
                statusCode: 404,
                instance: HttpContext.Request.Path
            );
        }

        return Ok(document);
    }

    [HttpPost]
    public async Task<ActionResult<Document>> CreateDocument([FromBody] Document document)
    {
        if (!ModelState.IsValid)
        {
            return Problem(
                type: ProblemTypes.ValidationError,
                title: ProblemTypes.GetTitle(ProblemTypes.ValidationError),
                detail: "One or more validation errors occurred.",
                statusCode: 400,
                instance: HttpContext.Request.Path
            );
        }

        var currentTenant = _tenantService.GetCurrentTenant();
        _logger.LogInformation("Creating document for tenant: {TenantId}", currentTenant);

        document.Id = null; // Ensure new ID is generated

        var createdDocument = await _documentRepository.InsertAsync(document);
        
        return CreatedAtAction(nameof(GetDocument), new { id = createdDocument.Id }, createdDocument);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Document>> UpdateDocument(string id, [FromBody] Document document)
    {
        if (!ModelState.IsValid)
        {
            return Problem(
                type: ProblemTypes.ValidationError,
                title: ProblemTypes.GetTitle(ProblemTypes.ValidationError),
                detail: "One or more validation errors occurred.",
                statusCode: 400,
                instance: HttpContext.Request.Path
            );
        }

        var currentTenant = _tenantService.GetCurrentTenant();
        _logger.LogInformation("Updating document {DocumentId} for tenant: {TenantId}", id, currentTenant);

        var existingDocument = await _documentRepository.FindByIdAsync(id);
        if (existingDocument == null)
        {
            return Problem(
                type: ProblemTypes.ResourceNotFound,
                title: ProblemTypes.GetTitle(ProblemTypes.ResourceNotFound),
                detail: $"Document with ID {id} not found",
                statusCode: 404,
                instance: HttpContext.Request.Path
            );
        }

        document.Id = id;
        var updated = await _documentRepository.UpdateAsync(id, document);
        
        if (!updated)
        {
            return Problem(
                type: ProblemTypes.DatabaseOperationFailed,
                title: ProblemTypes.GetTitle(ProblemTypes.DatabaseOperationFailed),
                detail: "Failed to update document",
                statusCode: 500,
                instance: HttpContext.Request.Path
            );
        }

        return Ok(document);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteDocument(string id)
    {
        var currentTenant = _tenantService.GetCurrentTenant();
        _logger.LogInformation("Deleting document {DocumentId} for tenant: {TenantId}", id, currentTenant);

        var deleted = await _documentRepository.DeleteAsync(id);
        
        if (!deleted)
        {
            return Problem(
                type: ProblemTypes.ResourceNotFound,
                title: ProblemTypes.GetTitle(ProblemTypes.ResourceNotFound),
                detail: $"Document with ID {id} not found",
                statusCode: 404,
                instance: HttpContext.Request.Path
            );
        }

        return NoContent();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Document>>> SearchDocuments([FromQuery] string? name)
    {
        var currentTenant = _tenantService.GetCurrentTenant();
        _logger.LogInformation("Searching documents for tenant: {TenantId}", currentTenant);

        if (string.IsNullOrEmpty(name))
        {
            return Problem(
                type: ProblemTypes.BadRequest,
                title: ProblemTypes.GetTitle(ProblemTypes.BadRequest),
                detail: "Search parameter 'name' is required",
                statusCode: 400,
                instance: HttpContext.Request.Path
            );
        }

        var documents = await _documentRepository.FindAsync(d => 
            d.Name.ToLower().Contains(name.ToLower()));
        
        return Ok(documents);
    }

    [HttpGet("count")]
    public async Task<ActionResult<object>> GetDocumentCount()
    {
        var currentTenant = _tenantService.GetCurrentTenant();
        _logger.LogInformation("Getting document count for tenant: {TenantId}", currentTenant);

        var count = await _documentRepository.CountAsync();

        return Ok(new { count = count, tenant = currentTenant });
    }
}