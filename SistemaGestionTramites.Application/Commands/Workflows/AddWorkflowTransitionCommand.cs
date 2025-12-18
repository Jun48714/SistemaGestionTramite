using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record AddWorkflowTransitionCommand(
    Guid WorkflowDefinitionId,
    Guid FromStepDefinitionId,
    Guid ActionTypeId,
    Guid ToStepDefinitionId,
    string? ConditionJson
) : IRequest<WorkflowTransitionDto>;

