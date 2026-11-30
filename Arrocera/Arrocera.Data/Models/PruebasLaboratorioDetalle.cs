using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class PruebasLaboratorioDetalle
{
    public int Id { get; set; }

    public int PruebaLaboratorioId { get; set; }

    public int ObservacionId { get; set; }

    public double Cantidad { get; set; }

    public double Total { get; set; }

    public virtual Observacione Observacion { get; set; } = null!;

    public virtual PruebasLaboratorio PruebaLaboratorio { get; set; } = null!;
}
