using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/inbox")]
[Authorize(Policy = "AreaUser")]
[Produces("application/json")]
public class InboxController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;

    public InboxController(IMediator mediator, ICurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Obtener bandeja de entrada por área
    /// </summary>
    [HttpGet("area/{areaId}")]
    [ProducesResponseType(typeof(PagedResponse<InboxItemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<InboxItemResponse>>> GetInboxByArea(
        Guid areaId,
        [FromQuery] byte? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetInboxByAreaQuery(areaId, status, page, pageSize);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener mi bandeja de entrada (asignaciones personales)
    /// </summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(PagedResponse<InboxItemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<InboxItemResponse>>> GetMyInbox(
        [FromQuery] byte? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized();

        var query = new GetMyInboxQuery(_currentUser.UserId.Value, status, page, pageSize);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

