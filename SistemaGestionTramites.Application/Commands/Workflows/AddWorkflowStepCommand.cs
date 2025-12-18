using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Workflows;

public record AddWorkflowStepCommand(
    Guid WorkflowDefinitionId,
    string StepCode,
    string StepName,
    Guid AreaId,
    int SortOrder,
    bool IsInitial,
    bool IsFinal,
    int? SlaHours
) : IRequest<WorkflowStepDefinitionDto>;

