using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.Commands;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/tramites/{tramiteId}/actions")]
[Authorize(Policy = "AreaUser")]
[Produces("application/json")]
public class TramiteActionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;

    public TramiteActionsController(IMediator mediator, ICurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Ejecutar una acción sobre un trámite (APROBAR, RECHAZAR, SUBSANAR, DERIVAR, FINALIZAR)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PerformAction(
        Guid tramiteId,
        [FromBody] PerformActionRequest request)
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized();

        var command = new PerformTramiteActionCommand(
            tramiteId,
            request.ActionCode,
            _currentUser.UserId.Value,
            request.Notes,
            request.PublicNotes,
            request.ToAreaId,
            request.AssignedToUserId
        );

        await _mediator.Send(command);
        return NoContent();
    }
}

