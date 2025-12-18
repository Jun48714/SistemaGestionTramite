using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteFieldValue
{
    public Guid TramiteFieldValueId { get; set; }

    public Guid TramiteId { get; set; }

    public string FieldKey { get; set; } = null!;

    public string? ValueText { get; set; }

    public decimal? ValueNumber { get; set; }

    public DateTime? ValueDate { get; set; }

    public bool? ValueBool { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Tramite Tramite { get; set; } = null!;
}
