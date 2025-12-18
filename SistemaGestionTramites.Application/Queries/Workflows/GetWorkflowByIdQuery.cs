using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Workflows;

public record GetWorkflowByIdQuery(Guid WorkflowDefinitionId) : IRequest<WorkflowDefinitionDto?>;

