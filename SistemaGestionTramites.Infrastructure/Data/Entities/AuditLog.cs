using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class AuditLog
{
    public Guid AuditLogId { get; set; }

    public DateTime OccurredAt { get; set; }

    public Guid? UserId { get; set; }

    public string EntityName { get; set; } = null!;

    public string? EntityId { get; set; }

    public string Action { get; set; } = null!;

    public string? DataJson { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public virtual AppUser? User { get; set; }
}
