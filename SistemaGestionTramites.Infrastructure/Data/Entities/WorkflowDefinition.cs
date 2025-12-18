using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class WorkflowDefinition
{
    public Guid WorkflowDefinitionId { get; set; }

    public Guid TramiteTypeId { get; set; }

    public int Version { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public virtual AppUser? CreatedByUser { get; set; }

    public virtual TramiteType TramiteType { get; set; } = null!;

    public virtual ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();

    public virtual ICollection<WorkflowStepDefinition> WorkflowStepDefinitions { get; set; } = new List<WorkflowStepDefinition>();

    public virtual ICollection<WorkflowTransition> WorkflowTransitions { get; set; } = new List<WorkflowTransition>();
}
