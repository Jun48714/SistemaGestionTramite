using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteTypeRequiredDocument
{
    public Guid RequiredDocId { get; set; }

    public Guid TramiteTypeId { get; set; }

    public Guid DocumentTypeId { get; set; }

    public bool IsRequired { get; set; }

    public int MinCount { get; set; }

    public int? MaxCount { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual TramiteType TramiteType { get; set; } = null!;
}
