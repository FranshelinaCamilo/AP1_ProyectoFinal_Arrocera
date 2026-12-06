using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Arrocera.Data.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public string Cargo { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
