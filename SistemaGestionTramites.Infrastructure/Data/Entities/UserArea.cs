using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class UserArea
{
    public Guid UserAreaId { get; set; }

    public Guid UserId { get; set; }

    public Guid AreaId { get; set; }

    public bool IsPrimary { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual AppUser User { get; set; } = null!;
}
