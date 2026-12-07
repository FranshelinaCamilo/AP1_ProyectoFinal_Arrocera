using Arrocera.Data.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Arrocera.Data.Models;

public class PruebasLaboratorio
{
    [Key]
    public int PruebaLaboratorioId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un ticket de pesaje válido.")]
    public int TicketPesajeId { get; set; }

    [ForeignKey("TicketPesajeId")]
    public virtual TicketsPesaje? TicketPesaje { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string AnalistaId { get; set; } = string.Empty;

    [ForeignKey("AnalistaId")]
    public virtual ApplicationUser? Analista { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría de arroz válida.")]
    public int CategoriaArrozId { get; set; }

    [ForeignKey("CategoriaArrozId")]
    public virtual CategoriasArroz? CategoriaArroz { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public DateTime? FechaHoraPrueba { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(1, double.MaxValue, ErrorMessage = "El valor debe ser mayor que cero.")]
    public double? PesoMuestraInicial { get; set; } = 200;

    [Range(1, double.MaxValue, ErrorMessage = "El valor debe ser mayor que cero.")]
    public double PesoMuestraFinal { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100.")]
    public double? HumedadInicial { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100.")]
    public double? HumedadFinal { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, double.MaxValue, ErrorMessage = "El valor no puede ser negativo.")]
    public double? PesoSeco { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100.")]
    public double? PorcentajeSeco { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100.")]
    public double? Integral { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100.")]
    public double? Natural { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100.")]
    public double? Entero { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Range(0, 100, ErrorMessage = "El valor debe estar entre 0 y 100.")]
    public double? Rotura { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El valor no puede exceder los 50 caracteres.")]
    public string Color { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Estado { get; set; } = "Pendiente";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [InverseProperty("PruebaLaboratorio")]
    public virtual ICollection<PruebasLaboratorioDetalle> PruebasLaboratorioDetalle { get; set; } = new List<PruebasLaboratorioDetalle>();
}
