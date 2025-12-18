using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record CreateWorkflowDefinitionCommand(
    Guid TramiteTypeId,
    string Name
) : IRequest<WorkflowDefinitionDto>;

