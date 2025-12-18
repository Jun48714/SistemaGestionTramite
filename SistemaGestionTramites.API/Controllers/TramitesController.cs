using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.Commands;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Application.Queries.TramiteTypes;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/tramites")]
[Produces("application/json")]
public class TramitesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;

    public TramitesController(IMediator mediator, ICurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Crear un nuevo trámite
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Applicant")]
    [ProducesResponseType(typeof(TramiteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TramiteResponse>> CreateTramite([FromBody] CreateTramiteRequest request)
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized();

        var command = new CreateTramiteCommand(
            request.TramiteTypeId,
            request.Title,
            request.Description,
            request.Priority,
            request.Fields,
            _currentUser.UserId.Value
        );

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetTramiteById), new { id = result.TramiteId }, result);
    }

    /// <summary>
    /// Obtener trámite por ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(TramiteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TramiteResponse>> GetTramiteById(Guid id)
    {
        var query = new GetTramiteByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Consultar seguimiento público por ticket (sin autenticación)
    /// </summary>
    [HttpGet("by-ticket/{ticket}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TrackingPublicResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackingPublicResponse>> GetTramiteByTicketPublic(string ticket)
    {
        var query = new GetTramiteByTicketPublicQuery(ticket);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Consultar seguimiento privado por ticket (con autenticación)
    /// </summary>
    [HttpGet("by-ticket/{ticket}/private")]
    [Authorize]
    [ProducesResponseType(typeof(TrackingPrivateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackingPrivateResponse>> GetTramiteByTicketPrivate(string ticket)
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized();

        var query = new GetTramiteByTicketPrivateQuery(ticket, _currentUser.UserId.Value);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Obtener mis trámites (paginado)
    /// </summary>
    [HttpGet("mine")]
    [Authorize(Policy = "Applicant")]
    [ProducesResponseType(typeof(PagedResponse<TramiteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<TramiteResponse>>> GetMyTramites(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized();

        var query = new GetMyTramitesQuery(_currentUser.UserId.Value, page, pageSize);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Cancelar un trámite
    /// </summary>
    [HttpPost("{id}/cancel")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CancelTramite(Guid id, [FromBody] string? reason = null)
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized();

        var command = new CancelTramiteCommand(id, _currentUser.UserId.Value, reason);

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
    /// Obtener tipos de trámite disponibles para usuarios
    /// </summary>
    [HttpGet("types")]
    [Authorize]
    [ProducesResponseType(typeof(List<TramiteTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TramiteTypeDto>>> GetTramiteTypes()
    {
        var query = new GetTramiteTypesQuery(true); // Solo activos
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener tipo de trámite por ID
    /// </summary>
    [HttpGet("types/{id}")]
    [Authorize]
    [ProducesResponseType(typeof(TramiteTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TramiteTypeDto>> GetTramiteTypeById(Guid id)
    {
        var query = new GetTramiteTypeByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}

