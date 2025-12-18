using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class Area
{
    public Guid AreaId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public Guid? ParentAreaId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<Area> InverseParentArea { get; set; } = new List<Area>();

    public virtual Area? ParentArea { get; set; }

    public virtual ICollection<TramiteAssignment> TramiteAssignments { get; set; } = new List<TramiteAssignment>();

    public virtual ICollection<TramiteStepInstance> TramiteStepInstances { get; set; } = new List<TramiteStepInstance>();

    public virtual ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();

    public virtual ICollection<UserArea> UserAreas { get; set; } = new List<UserArea>();

    public virtual ICollection<WorkflowStepDefinition> WorkflowStepDefinitions { get; set; } = new List<WorkflowStepDefinition>();
}
