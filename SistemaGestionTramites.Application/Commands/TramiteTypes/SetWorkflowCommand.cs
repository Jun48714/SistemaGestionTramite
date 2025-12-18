using MediatR;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record SetWorkflowCommand(
    Guid TramiteTypeId,
    Guid WorkflowDefinitionId
) : IRequest<Unit>;

