using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class AppUser
{
    public Guid UserId { get; set; }

    public string Username { get; set; } = null!;

    public string? Email { get; set; }

    public string FullName { get; set; } = null!;

    public string? DocumentNumber { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public string? PasswordHash { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<TramiteAction> TramiteActions { get; set; } = new List<TramiteAction>();

    public virtual ICollection<TramiteAssignment> TramiteAssignments { get; set; } = new List<TramiteAssignment>();

    public virtual ICollection<TramiteComment> TramiteComments { get; set; } = new List<TramiteComment>();

    public virtual ICollection<TramiteDocument> TramiteDocuments { get; set; } = new List<TramiteDocument>();

    public virtual ICollection<TramiteStepInstance> TramiteStepInstances { get; set; } = new List<TramiteStepInstance>();

    public virtual ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();

    public virtual ICollection<UserArea> UserAreas { get; set; } = new List<UserArea>();

    public virtual ICollection<WorkflowDefinition> WorkflowDefinitions { get; set; } = new List<WorkflowDefinition>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
