using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class WorkflowStepDefinition
{
    public Guid StepDefinitionId { get; set; }

    public Guid WorkflowDefinitionId { get; set; }

    public string StepCode { get; set; } = null!;

    public string StepName { get; set; } = null!;

    public Guid AreaId { get; set; }

    public int SortOrder { get; set; }

    public bool IsInitial { get; set; }

    public bool IsFinal { get; set; }

    public int? SlaHours { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual ICollection<TramiteStepInstance> TramiteStepInstances { get; set; } = new List<TramiteStepInstance>();

    public virtual ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();

    public virtual WorkflowDefinition WorkflowDefinition { get; set; } = null!;

    public virtual ICollection<WorkflowTransition> WorkflowTransitionFromStepDefinitions { get; set; } = new List<WorkflowTransition>();

    public virtual ICollection<WorkflowTransition> WorkflowTransitionToStepDefinitions { get; set; } = new List<WorkflowTransition>();
}
