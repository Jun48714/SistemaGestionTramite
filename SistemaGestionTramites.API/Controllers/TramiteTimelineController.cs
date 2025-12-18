using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/tramites/{tramiteId}/timeline")]
[Authorize]
[Produces("application/json")]
public class TramiteTimelineController : ControllerBase
{
    private readonly IMediator _mediator;

    public TramiteTimelineController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener timeline completo de un trámite
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(TrackingPrivateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackingPrivateResponse>> GetTimeline(Guid tramiteId)
    {
        var query = new GetTramiteTimelineQuery(tramiteId);
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}

