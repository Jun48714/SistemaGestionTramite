using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TramiteStatus
{
    public byte StatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();
}
