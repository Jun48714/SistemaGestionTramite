using MediatR;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record ActivateWorkflowCommand(Guid WorkflowDefinitionId) : IRequest<Unit>;

