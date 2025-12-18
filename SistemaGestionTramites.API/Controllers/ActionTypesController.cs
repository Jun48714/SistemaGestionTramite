using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.Commands.ActionTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.ActionTypes;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/admin/action-types")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public class ActionTypesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ActionTypesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener todos los tipos de acción
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ActionTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ActionTypeDto>>> GetAll([FromQuery] bool? isActive = null)
    {
        var query = new GetActionTypesQuery(isActive);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener tipo de acción por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ActionTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActionTypeDto>> GetById(Guid id)
    {
        var query = new GetActionTypeByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
            
        return Ok(result);
    }

    /// <summary>
    /// Crear nuevo tipo de acción
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ActionTypeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ActionTypeDto>> Create([FromBody] CreateActionTypeRequest request)
    {
        var command = new CreateActionTypeCommand(request.Code, request.Name);
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.ActionTypeId }, result);
    }

    /// <summary>
    /// Actualizar tipo de acción
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ActionTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActionTypeDto>> Update(Guid id, [FromBody] UpdateActionTypeRequest request)
    {
        var command = new UpdateActionTypeCommand(id, request.Code, request.Name, request.IsActive);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Eliminar tipo de acción
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteActionTypeCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}

