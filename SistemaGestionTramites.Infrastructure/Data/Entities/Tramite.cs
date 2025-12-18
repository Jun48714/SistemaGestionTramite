using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class Tramite
{
    public Guid TramiteId { get; set; }

    public string TicketCode { get; set; } = null!;

    public Guid TramiteTypeId { get; set; }

    public Guid WorkflowDefinitionId { get; set; }

    public Guid ApplicantUserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public byte Priority { get; set; }

    public byte StatusId { get; set; }

    public Guid? CurrentStepDefinitionId { get; set; }

    public Guid? CurrentAreaId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual AppUser ApplicantUser { get; set; } = null!;

    public virtual Area? CurrentArea { get; set; }

    public virtual WorkflowStepDefinition? CurrentStepDefinition { get; set; }

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual TramiteStatus Status { get; set; } = null!;

    public virtual ICollection<TramiteAction> TramiteActions { get; set; } = new List<TramiteAction>();

    public virtual ICollection<TramiteAssignment> TramiteAssignments { get; set; } = new List<TramiteAssignment>();

    public virtual ICollection<TramiteComment> TramiteComments { get; set; } = new List<TramiteComment>();

    public virtual ICollection<TramiteDocument> TramiteDocuments { get; set; } = new List<TramiteDocument>();

    public virtual ICollection<TramiteFieldValue> TramiteFieldValues { get; set; } = new List<TramiteFieldValue>();

    public virtual ICollection<TramiteStepInstance> TramiteStepInstances { get; set; } = new List<TramiteStepInstance>();

    public virtual TramiteType TramiteType { get; set; } = null!;

    public virtual WorkflowDefinition WorkflowDefinition { get; set; } = null!;
}
