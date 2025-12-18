using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteAction
{
    public Guid ActionId { get; set; }

    public Guid TramiteId { get; set; }

    public Guid? FromStepInstanceId { get; set; }

    public Guid? ToStepInstanceId { get; set; }

    public Guid ActionTypeId { get; set; }

    public Guid PerformedByUserId { get; set; }

    public DateTime PerformedAt { get; set; }

    public string? Notes { get; set; }

    public string? PublicNotes { get; set; }

    public virtual ActionType ActionType { get; set; } = null!;

    public virtual TramiteStepInstance? FromStepInstance { get; set; }

    public virtual AppUser PerformedByUser { get; set; } = null!;

    public virtual TramiteStepInstance? ToStepInstance { get; set; }

    public virtual Tramite Tramite { get; set; } = null!;
}
