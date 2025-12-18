using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.Commands.Areas;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Areas;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/admin/areas")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public class AreasController : ControllerBase
{
    private readonly IMediator _mediator;

    public AreasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener todas las áreas
    /// </summary>
    [HttpGet]
    [AllowAnonymous] // Allow area users to list areas for dropdowns
    [ProducesResponseType(typeof(List<AreaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AreaDto>>> GetAll([FromQuery] bool? isActive = null)
    {
        var query = new GetAreasQuery(isActive);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener área por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AreaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AreaDto>> GetById(Guid id)
    {
        var query = new GetAreaByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
            
        return Ok(result);
    }

    /// <summary>
    /// Crear nueva área
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AreaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AreaDto>> Create([FromBody] CreateAreaRequest request)
    {
        var command = new CreateAreaCommand(
            request.Code,
            request.Name,
            request.Description,
            request.ParentAreaId);
            
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.AreaId }, result);
    }

    /// <summary>
    /// Actualizar área
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AreaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AreaDto>> Update(Guid id, [FromBody] UpdateAreaRequest request)
    {
        var command = new UpdateAreaCommand(
            id,
            request.Code,
            request.Name,
            request.Description,
            request.ParentAreaId,
            request.IsActive);
            
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Eliminar área
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteAreaCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}

