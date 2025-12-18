using System;
using System.Collections.Generic;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class TicketSequence
{
    public int SequenceYear { get; set; }

    public int NextValue { get; set; }
}
