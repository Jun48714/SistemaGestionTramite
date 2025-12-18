using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteAssignment
{
    public Guid AssignmentId { get; set; }

    public Guid TramiteId { get; set; }

    public Guid StepInstanceId { get; set; }

    public Guid AreaId { get; set; }

    public Guid? AssignedToUserId { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual AppUser? AssignedToUser { get; set; }

    public virtual TramiteStepInstance StepInstance { get; set; } = null!;

    public virtual Tramite Tramite { get; set; } = null!;
}
