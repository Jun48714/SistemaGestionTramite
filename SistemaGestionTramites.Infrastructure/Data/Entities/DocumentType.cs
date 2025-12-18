using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class DocumentType
{
    public Guid DocumentTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<TramiteDocument> TramiteDocuments { get; set; } = new List<TramiteDocument>();

    public virtual ICollection<TramiteTypeRequiredDocument> TramiteTypeRequiredDocuments { get; set; } = new List<TramiteTypeRequiredDocument>();
}
