using System.ComponentModel.DataAnnotations;

namespace Arrocera.Data.Models;

public class Observaciones
{
    [Key]
    public int ObservacionId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
    public string UnidadMedida { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
