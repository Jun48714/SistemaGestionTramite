using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record UpdateWorkflowTransitionCommand(
    Guid WorkflowDefinitionId,
    Guid TransitionId,
    Guid FromStepDefinitionId,
    Guid ActionTypeId,
    Guid ToStepDefinitionId,
    string? ConditionJson
) : IRequest<WorkflowTransitionDto>;

