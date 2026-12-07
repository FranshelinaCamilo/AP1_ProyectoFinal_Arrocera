using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Data.Models;

[Index(nameof(Nombre), IsUnique = true)]
public class Variedades
{
    [Key]
    public int VariedadId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]

    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio")]
    [StringLength(50, ErrorMessage = "El código no puede exceder 50 caracteres")]
    public string? Codigo { get; set; } = null!;

    public bool Activo { get; set; } = true;
}