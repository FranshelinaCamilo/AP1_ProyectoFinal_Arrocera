using Arrocera.Web.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArroceraDuarte.Models;

public class PruebaLaboratorioDetalle
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public int PruebaLaboratorioId { get; set; }

    [ForeignKey("PruebaLaboratorioId")]
    [InverseProperty("PruebaLaboratorioDetalle")]
    public virtual PruebasLaboratorio? PruebaLaboratorio { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una observación válida.")]
    public int ObservacionId { get; set; }

    [ForeignKey("ObservacionId")]
    public virtual Observaciones? Observacion { get; set; }

    [Range(0.1, double.MaxValue, ErrorMessage = "El valor debe ser mayor que cero.")]
    public double Cantidad { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El valor no puede ser negativo.")]
    public double Total { get; set; }
}
