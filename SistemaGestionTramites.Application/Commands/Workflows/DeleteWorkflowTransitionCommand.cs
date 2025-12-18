using MediatR;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record DeleteWorkflowTransitionCommand(
    Guid WorkflowDefinitionId,
    Guid TransitionId
) : IRequest<Unit>;

