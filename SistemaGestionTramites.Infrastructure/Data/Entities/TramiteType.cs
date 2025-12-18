using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteType
{
    public Guid TramiteTypeId { get; set; }

    public Guid CategoryId { get; set; }

    public Guid? InitialAreaId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public byte DefaultPriority { get; set; }

    public int? SlaHours { get; set; }

    public Guid? CurrentWorkflowDefinitionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual TramiteCategory Category { get; set; } = null!;

    public virtual Area? InitialArea { get; set; }

    public virtual ICollection<TramiteTypeField> TramiteTypeFields { get; set; } = new List<TramiteTypeField>();

    public virtual ICollection<TramiteTypeRequiredDocument> TramiteTypeRequiredDocuments { get; set; } = new List<TramiteTypeRequiredDocument>();

    public virtual ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();

    public virtual ICollection<WorkflowDefinition> WorkflowDefinitions { get; set; } = new List<WorkflowDefinition>();
}
