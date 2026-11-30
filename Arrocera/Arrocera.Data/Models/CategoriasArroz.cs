using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class CategoriasArroz
{
    public int CategoriaArrozId { get; set; }

    public string Nombre { get; set; } = null!;

    public double PartiduraMinima { get; set; }

    public double PartiduraMaxima { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<PruebasLaboratorio> PruebasLaboratorios { get; set; } = new List<PruebasLaboratorio>();
}
