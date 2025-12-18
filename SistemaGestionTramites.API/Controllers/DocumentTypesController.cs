using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.Commands.DocumentTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.DocumentTypes;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/admin/document-types")]
[Authorize]
[Produces("application/json")]
public class DocumentTypesController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocumentTypesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener todos los tipos de documento
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<DocumentTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DocumentTypeDto>>> GetAll([FromQuery] bool? isActive = null)
    {
        var query = new GetDocumentTypesQuery(isActive);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener tipo de documento por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DocumentTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentTypeDto>> GetById(Guid id)
    {
        var query = new GetDocumentTypeByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
            
        return Ok(result);
    }

    /// <summary>
    /// Crear nuevo tipo de documento
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(DocumentTypeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DocumentTypeDto>> Create([FromBody] CreateDocumentTypeRequest request)
    {
        var command = new CreateDocumentTypeCommand(request.Code, request.Name);
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.DocumentTypeId }, result);
    }

    /// <summary>
    /// Actualizar tipo de documento
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(DocumentTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentTypeDto>> Update(Guid id, [FromBody] UpdateDocumentTypeRequest request)
    {
        var command = new UpdateDocumentTypeCommand(id, request.Code, request.Name, request.IsActive);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Eliminar tipo de documento
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteDocumentTypeCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}

