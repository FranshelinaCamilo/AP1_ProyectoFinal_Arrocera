using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class Observacione
{
    public int ObservacionId { get; set; }

    public string Nombre { get; set; } = null!;

    public string UnidadMedida { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<PruebasLaboratorioDetalle> PruebasLaboratorioDetalles { get; set; } = new List<PruebasLaboratorioDetalle>();
}
