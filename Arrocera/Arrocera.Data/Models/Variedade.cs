using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class Variedade
{
    public int VariedadId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Codigo { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<TicketsPesaje> TicketsPesajes { get; set; } = new List<TicketsPesaje>();
}
