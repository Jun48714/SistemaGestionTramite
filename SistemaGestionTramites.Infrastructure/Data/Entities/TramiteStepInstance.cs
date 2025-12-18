using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteStepInstance
{
    public Guid StepInstanceId { get; set; }

    public Guid TramiteId { get; set; }

    public Guid StepDefinitionId { get; set; }

    public Guid AreaId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public Guid? OutcomeActionTypeId { get; set; }

    public Guid? ClosedByUserId { get; set; }

    public string? Notes { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual AppUser? ClosedByUser { get; set; }

    public virtual ActionType? OutcomeActionType { get; set; }

    public virtual WorkflowStepDefinition StepDefinition { get; set; } = null!;

    public virtual Tramite Tramite { get; set; } = null!;

    public virtual ICollection<TramiteAction> TramiteActionFromStepInstances { get; set; } = new List<TramiteAction>();

    public virtual ICollection<TramiteAction> TramiteActionToStepInstances { get; set; } = new List<TramiteAction>();

    public virtual ICollection<TramiteAssignment> TramiteAssignments { get; set; } = new List<TramiteAssignment>();

    public virtual ICollection<TramiteComment> TramiteComments { get; set; } = new List<TramiteComment>();

    public virtual ICollection<TramiteDocument> TramiteDocuments { get; set; } = new List<TramiteDocument>();
}
