using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.TramiteTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/admin/tramite-types")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public class TramiteTypesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly SistemaGestionTramitesDbContext _context;

    public TramiteTypesController(IMediator mediator, SistemaGestionTramitesDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    /// <summary>
    /// Obtener categorías de trámite
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(List<TramiteCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TramiteCategoryDto>>> GetCategories()
    {
        var categories = await _context.TramiteCategories
            .Select(c => new TramiteCategoryDto
            {
                CategoryId = c.CategoryId,
                Code = c.Code,
                Name = c.Name
            })
            .OrderBy(c => c.Name)
            .ToListAsync();
        return Ok(categories);
    }

    /// <summary>
    /// Obtener todos los tipos de trámite
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TramiteTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TramiteTypeDto>>> GetAll([FromQuery] bool? isActive = null)
    {
        var query = new GetTramiteTypesQuery(isActive);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener tipo de trámite por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TramiteTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TramiteTypeDto>> GetById(Guid id)
    {
        var query = new GetTramiteTypeByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Crear nuevo tipo de trámite
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TramiteTypeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TramiteTypeDto>> Create([FromBody] CreateTramiteTypeRequest request)
    {
        var command = new CreateTramiteTypeCommand(
            request.CategoryId,
            request.InitialAreaId,
            request.Code,
            request.Name,
            request.Description,
            request.DefaultPriority,
            request.SlaHours);

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.TramiteTypeId }, result);
    }

    /// <summary>
    /// Actualizar tipo de trámite
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TramiteTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TramiteTypeDto>> Update(Guid id, [FromBody] UpdateTramiteTypeRequest request)
    {
        var command = new UpdateTramiteTypeCommand(
            id,
            request.Code,
            request.Name,
            request.Description,
            request.IsActive,
            request.DefaultPriority,
            request.SlaHours,
            request.InitialAreaId);

        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Eliminar tipo de trámite
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteTramiteTypeCommand(id);

        try
        {
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Asignar workflow a tipo de trámite
    /// </summary>
    [HttpPut("{id}/workflow/{workflowDefinitionId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SetWorkflow(Guid id, Guid workflowDefinitionId)
    {
        var command = new SetWorkflowCommand(id, workflowDefinitionId);

        try
        {
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Agregar campo a tipo de trámite
    /// </summary>
    [HttpPost("{id}/fields")]
    [ProducesResponseType(typeof(TramiteTypeFieldDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TramiteTypeFieldDto>> AddField(Guid id, [FromBody] CreateTramiteTypeFieldRequest request)
    {
        var command = new AddTramiteTypeFieldCommand(
            id,
            request.FieldKey,
            request.Label,
            request.DataType,
            request.IsRequired,
            request.SortOrder,
            request.OptionsJson);

        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Actualizar campo de tipo de trámite
    /// </summary>
    [HttpPut("{id}/fields/{fieldId}")]
    [ProducesResponseType(typeof(TramiteTypeFieldDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TramiteTypeFieldDto>> UpdateField(Guid id, Guid fieldId, [FromBody] UpdateTramiteTypeFieldRequest request)
    {
        var command = new UpdateTramiteTypeFieldCommand(
            id,
            fieldId,
            request.FieldKey,
            request.Label,
            request.DataType,
            request.IsRequired,
            request.SortOrder,
            request.OptionsJson);

        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Eliminar campo de tipo de trámite
    /// </summary>
    [HttpDelete("{id}/fields/{fieldId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteField(Guid id, Guid fieldId)
    {
        var command = new DeleteTramiteTypeFieldCommand(id, fieldId);

        try
        {
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Agregar documento requerido a tipo de trámite
    /// </summary>
    [HttpPost("{id}/required-docs")]
    [ProducesResponseType(typeof(RequiredDocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RequiredDocumentDto>> AddRequiredDocument(Guid id, [FromBody] CreateRequiredDocumentRequest request)
    {
        var command = new AddRequiredDocumentCommand(
            id,
            request.DocumentTypeId,
            request.IsRequired,
            request.MinCount,
            request.MaxCount);

        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Actualizar documento requerido
    /// </summary>
    [HttpPut("{id}/required-docs/{requiredDocId}")]
    [ProducesResponseType(typeof(RequiredDocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RequiredDocumentDto>> UpdateRequiredDocument(Guid id, Guid requiredDocId, [FromBody] UpdateRequiredDocumentRequest request)
    {
        var command = new UpdateRequiredDocumentCommand(
            id,
            requiredDocId,
            request.IsRequired,
            request.MinCount,
            request.MaxCount);

        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Eliminar documento requerido
    /// </summary>
    [HttpDelete("{id}/required-docs/{requiredDocId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteRequiredDocument(Guid id, Guid requiredDocId)
    {
        var command = new DeleteRequiredDocumentCommand(id, requiredDocId);

        try
        {
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
