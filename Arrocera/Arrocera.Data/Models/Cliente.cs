using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class Cliente
{
    public int ClienteId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Rnc { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<TicketsPesaje> TicketsPesajes { get; set; } = new List<TicketsPesaje>();
}
