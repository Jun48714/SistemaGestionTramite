using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record UpdateWorkflowStepCommand(
    Guid WorkflowDefinitionId,
    Guid StepDefinitionId,
    string StepCode,
    string StepName,
    Guid AreaId,
    int SortOrder,
    bool IsInitial,
    bool IsFinal,
    int? SlaHours
) : IRequest<WorkflowStepDefinitionDto>;

