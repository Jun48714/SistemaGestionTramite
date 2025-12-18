using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Workflows;

public record GetWorkflowsQuery(Guid? TramiteTypeId = null) : IRequest<List<WorkflowDefinitionDto>>;

