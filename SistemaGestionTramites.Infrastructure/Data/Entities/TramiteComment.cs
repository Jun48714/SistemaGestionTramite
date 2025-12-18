using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteComment
{
    public Guid CommentId { get; set; }

    public Guid TramiteId { get; set; }

    public Guid? StepInstanceId { get; set; }

    public Guid AuthorUserId { get; set; }

    public string CommentText { get; set; } = null!;

    public bool IsInternal { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual AppUser AuthorUser { get; set; } = null!;

    public virtual TramiteStepInstance? StepInstance { get; set; }

    public virtual Tramite Tramite { get; set; } = null!;
}
