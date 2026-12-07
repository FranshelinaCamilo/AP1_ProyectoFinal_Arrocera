using Arrocera.Data.Data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Arrocera.Data.Models;

[Index(nameof(NumeroTicket), IsUnique = true)]
public class TicketsPesaje
{
    [Key]
    public int TicketPesajeId { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]

    [StringLength(50)]
    public string NumeroTicket { get; set; } = null!;

    [Required(ErrorMessage = "Debe seleccionar un cliente")]
    public int? ClienteId { get; set; }

    [ForeignKey("ClienteId")]
    public Clientes? Cliente { get; set; }

    [Required(ErrorMessage = "Debe seleccionar una variedad de arroz")]
    public int? VariedadId { get; set; }

    [ForeignKey("VariedadId")]
    public Variedades? Variedad { get; set; }

    [Required(ErrorMessage = "El usuario es obligatorio")]
    public string UsuarioId { get; set; } = null!;

    [ForeignKey("UsuarioId")]
    public ApplicationUser? Usuario { get; set; }

    [Required(ErrorMessage = "La placa es obligatoria")]

    [StringLength(20)]
    public string Placa { get; set; } = null!;

    [Required]
    public DateTime FechaHora { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "La cantidad de sacos es obligatoria")]

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int CantidadSacos { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un estado")]
    [StringLength(50)]
    public string Estado { get; set; } = "Pendiente"; // Pendiente, En análisis, Anulado, Analizado

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}