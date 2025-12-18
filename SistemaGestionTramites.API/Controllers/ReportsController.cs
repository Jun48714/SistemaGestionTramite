using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Reports;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/admin/reports")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener backlog por área
    /// </summary>
    [HttpGet("backlog-by-area")]
    [ProducesResponseType(typeof(List<BacklogByAreaReportDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BacklogByAreaReportDto>>> GetBacklogByArea()
    {
        var query = new GetBacklogByAreaQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener trámites por estado
    /// </summary>
    [HttpGet("tramites-by-status")]
    [ProducesResponseType(typeof(List<TramitesByStatusReportDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TramitesByStatusReportDto>>> GetTramitesByStatus()
    {
        var query = new GetTramitesByStatusQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener tiempo promedio por área
    /// </summary>
    [HttpGet("avg-time-by-area")]
    [ProducesResponseType(typeof(List<AvgTimeByAreaReportDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AvgTimeByAreaReportDto>>> GetAvgTimeByArea()
    {
        var query = new GetAvgTimeByAreaQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

