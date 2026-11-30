using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class PruebasLaboratorio
{
    public int PruebaLaboratorioId { get; set; }

    public int TicketPesajeId { get; set; }

    public string AnalistaId { get; set; } = null!;

    public int CategoriaArrozId { get; set; }

    public DateTime FechaHoraPrueba { get; set; }

    public double PesoMuestraInicial { get; set; }

    public double PesoMuestraFinal { get; set; }

    public double HumedadInicial { get; set; }

    public double HumedadFinal { get; set; }

    public double PesoSeco { get; set; }

    public double PorcentajeSeco { get; set; }

    public double Integral { get; set; }

    public double Natural { get; set; }

    public double Entero { get; set; }

    public double Rotura { get; set; }

    public string Color { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual AspNetUser Analista { get; set; } = null!;

    public virtual CategoriasArroz CategoriaArroz { get; set; } = null!;

    public virtual ICollection<PruebasLaboratorioDetalle> PruebasLaboratorioDetalles { get; set; } = new List<PruebasLaboratorioDetalle>();

    public virtual TicketsPesaje TicketPesaje { get; set; } = null!;
}
