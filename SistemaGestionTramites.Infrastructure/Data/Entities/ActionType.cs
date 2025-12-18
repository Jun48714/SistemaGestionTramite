using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class ActionType
{
    public Guid ActionTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<TramiteAction> TramiteActions { get; set; } = new List<TramiteAction>();

    public virtual ICollection<TramiteStepInstance> TramiteStepInstances { get; set; } = new List<TramiteStepInstance>();

    public virtual ICollection<WorkflowTransition> WorkflowTransitions { get; set; } = new List<WorkflowTransition>();
}
