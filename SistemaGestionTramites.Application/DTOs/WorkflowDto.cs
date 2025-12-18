namespace SistemaGestionTramites.Application.DTOs;

public class WorkflowDefinitionDto
{
    public Guid WorkflowDefinitionId { get; set; }
    public Guid TramiteTypeId { get; set; }
    public string TramiteTypeName { get; set; } = string.Empty;
    public int Version { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
}

public class CreateWorkflowDefinitionRequest
{
    public Guid TramiteTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class WorkflowStepDefinitionDto
{
    public Guid StepDefinitionId { get; set; }
    public Guid WorkflowDefinitionId { get; set; }
    public string StepCode { get; set; } = string.Empty;
    public string StepName { get; set; } = string.Empty;
    public Guid AreaId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsInitial { get; set; }
    public bool IsFinal { get; set; }
    public int? SlaHours { get; set; }
}

public class CreateWorkflowStepRequest
{
    public string StepCode { get; set; } = string.Empty;
    public string StepName { get; set; } = string.Empty;
    public Guid AreaId { get; set; }
    public int SortOrder { get; set; }
    public bool IsInitial { get; set; }
    public bool IsFinal { get; set; }
    public int? SlaHours { get; set; }
}

public class WorkflowTransitionDto
{
    public Guid TransitionId { get; set; }
    public Guid WorkflowDefinitionId { get; set; }
    public Guid FromStepDefinitionId { get; set; }
    public string FromStepName { get; set; } = string.Empty;
    public Guid ActionTypeId { get; set; }
    public string ActionTypeName { get; set; } = string.Empty;
    public Guid ToStepDefinitionId { get; set; }
    public string ToStepName { get; set; } = string.Empty;
    public string? ConditionJson { get; set; }
}

public class CreateWorkflowTransitionRequest
{
    public Guid FromStepDefinitionId { get; set; }
    public Guid ActionTypeId { get; set; }
    public Guid ToStepDefinitionId { get; set; }
    public string? ConditionJson { get; set; }
}

