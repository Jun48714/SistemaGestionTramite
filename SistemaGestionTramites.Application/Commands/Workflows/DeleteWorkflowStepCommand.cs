using MediatR;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record DeleteWorkflowStepCommand(
    Guid WorkflowDefinitionId,
    Guid StepDefinitionId
) : IRequest<Unit>;

