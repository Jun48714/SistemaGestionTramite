using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class WorkflowTransition
{
    public Guid TransitionId { get; set; }

    public Guid WorkflowDefinitionId { get; set; }

    public Guid FromStepDefinitionId { get; set; }

    public Guid ActionTypeId { get; set; }

    public Guid ToStepDefinitionId { get; set; }

    public string? ConditionJson { get; set; }

    public virtual ActionType ActionType { get; set; } = null!;

    public virtual WorkflowStepDefinition FromStepDefinition { get; set; } = null!;

    public virtual WorkflowStepDefinition ToStepDefinition { get; set; } = null!;

    public virtual WorkflowDefinition WorkflowDefinition { get; set; } = null!;
}
