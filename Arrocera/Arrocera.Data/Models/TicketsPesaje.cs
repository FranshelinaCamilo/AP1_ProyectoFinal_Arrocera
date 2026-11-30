using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class TicketsPesaje
{
    public int TicketPesajeId { get; set; }

    public string NumeroTicket { get; set; } = null!;

    public int ClienteId { get; set; }

    public int VariedadId { get; set; }

    public string UsuarioId { get; set; } = null!;

    public string Placa { get; set; } = null!;

    public DateTime FechaHora { get; set; }

    public int CantidadSacos { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<PruebasLaboratorio> PruebasLaboratorios { get; set; } = new List<PruebasLaboratorio>();

    public virtual AspNetUser Usuario { get; set; } = null!;

    public virtual Variedade Variedad { get; set; } = null!;
}
