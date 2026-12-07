using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Data.Models;

[Index(nameof(Nombre), IsUnique = true)]
public class CategoriasArroz
{
    [Key]
    public int CategoriaArrozId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]

    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio")]

    [Range(0, 100, ErrorMessage = "La partidura mínima debe estar entre 0 y 100")]
    public double? PartiduraMinima { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]

    [Range(0, 100, ErrorMessage = "La partidura máxima debe estar entre 0 y 100")]
    public double? PartiduraMaxima { get; set; }

    public bool Activo { get; set; } = true;
}