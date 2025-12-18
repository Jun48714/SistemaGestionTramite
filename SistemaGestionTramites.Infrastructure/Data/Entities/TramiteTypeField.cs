using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteTypeField
{
    public Guid TramiteTypeFieldId { get; set; }

    public Guid TramiteTypeId { get; set; }

    public string FieldKey { get; set; } = null!;

    public string Label { get; set; } = null!;

    public string DataType { get; set; } = null!;

    public bool IsRequired { get; set; }

    public int SortOrder { get; set; }

    public string? OptionsJson { get; set; }

    public virtual TramiteType TramiteType { get; set; } = null!;
}
