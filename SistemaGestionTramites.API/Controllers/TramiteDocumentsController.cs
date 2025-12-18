using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.Commands;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/tramites/{tramiteId}/documents")]
[Authorize]
[Produces("application/json")]
public class TramiteDocumentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;

    public TramiteDocumentsController(IMediator mediator, ICurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Subir documento a un trámite
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TramiteDocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TramiteDocumentDto>> UploadDocument(
        Guid tramiteId,
        IFormFile file,
        [FromForm] Guid documentTypeId,
        [FromForm] string? notes = null)
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized();

        if (file == null || file.Length == 0)
            return BadRequest("El archivo es requerido");

        using var stream = file.OpenReadStream();
        var command = new UploadTramiteDocumentCommand(
            tramiteId,
            documentTypeId,
            stream,
            file.FileName,
            file.ContentType,
            file.Length,
            notes,
            _currentUser.UserId.Value);

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetDocument), new { tramiteId, documentId = result.DocumentId }, result);
    }

    /// <summary>
    /// Obtener documentos de un trámite
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TramiteDocumentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TramiteDocumentDto>>> GetDocuments(Guid tramiteId)
    {
        var query = new GetTramiteDocumentsQuery(tramiteId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Descargar un documento
    /// </summary>
    [HttpGet("{documentId}/download")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocument(Guid tramiteId, Guid documentId)
    {
        var query = new DownloadTramiteDocumentQuery(tramiteId, documentId);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
            
        return File(result.Value.Stream, result.Value.ContentType, result.Value.FileName);
    }
}

