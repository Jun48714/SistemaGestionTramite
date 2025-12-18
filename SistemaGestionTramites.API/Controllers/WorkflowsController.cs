using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Workflows;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/admin/workflows")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public class WorkflowsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkflowsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener workflows (opcionalmente filtrado por tipo de trámite)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<WorkflowDefinitionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<WorkflowDefinitionDto>>> GetAll([FromQuery] Guid? tramiteTypeId = null)
    {
        var query = new GetWorkflowsQuery(tramiteTypeId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener workflow por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(WorkflowDefinitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowDefinitionDto>> GetById(Guid id)
    {
        var query = new GetWorkflowByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Crear nuevo workflow
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(WorkflowDefinitionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkflowDefinitionDto>> Create([FromBody] CreateWorkflowDefinitionRequest request)
    {
        var command = new CreateWorkflowDefinitionCommand(request.TramiteTypeId, request.Name);

        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.WorkflowDefinitionId }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Agregar paso al workflow
    /// </summary>
    [HttpPost("{id}/steps")]
    [ProducesResponseType(typeof(WorkflowStepDefinitionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkflowStepDefinitionDto>> AddStep(Guid id, [FromBody] CreateWorkflowStepRequest request)
    {
        var command = new AddWorkflowStepCommand(
            id,
            request.StepCode,
            request.StepName,
            request.AreaId,
            request.SortOrder,
            request.IsInitial,
            request.IsFinal,
            request.SlaHours);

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
    /// Actualizar paso del workflow
    /// </summary>
    [HttpPut("{id}/steps/{stepId}")]
    [ProducesResponseType(typeof(WorkflowStepDefinitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkflowStepDefinitionDto>> UpdateStep(Guid id, Guid stepId, [FromBody] CreateWorkflowStepRequest request)
    {
        var command = new UpdateWorkflowStepCommand(
            id,
            stepId,
            request.StepCode,
            request.StepName,
            request.AreaId,
            request.SortOrder,
            request.IsInitial,
            request.IsFinal,
            request.SlaHours);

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
    /// Eliminar paso del workflow
    /// </summary>
    [HttpDelete("{id}/steps/{stepId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteStep(Guid id, Guid stepId)
    {
        var command = new DeleteWorkflowStepCommand(id, stepId);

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
    /// Agregar transición al workflow
    /// </summary>
    [HttpPost("{id}/transitions")]
    [ProducesResponseType(typeof(WorkflowTransitionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkflowTransitionDto>> AddTransition(Guid id, [FromBody] CreateWorkflowTransitionRequest request)
    {
        var command = new AddWorkflowTransitionCommand(
            id,
            request.FromStepDefinitionId,
            request.ActionTypeId,
            request.ToStepDefinitionId,
            request.ConditionJson);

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
    /// Actualizar transición del workflow
    /// </summary>
    [HttpPut("{id}/transitions/{transitionId}")]
    [ProducesResponseType(typeof(WorkflowTransitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkflowTransitionDto>> UpdateTransition(Guid id, Guid transitionId, [FromBody] CreateWorkflowTransitionRequest request)
    {
        var command = new UpdateWorkflowTransitionCommand(
            id,
            transitionId,
            request.FromStepDefinitionId,
            request.ActionTypeId,
            request.ToStepDefinitionId,
            request.ConditionJson);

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
    /// Eliminar transición del workflow
    /// </summary>
    [HttpDelete("{id}/transitions/{transitionId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTransition(Guid id, Guid transitionId)
    {
        var command = new DeleteWorkflowTransitionCommand(id, transitionId);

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
    /// Activar workflow
    /// </summary>
    [HttpPut("{id}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Activate(Guid id)
    {
        var command = new ActivateWorkflowCommand(id);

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
