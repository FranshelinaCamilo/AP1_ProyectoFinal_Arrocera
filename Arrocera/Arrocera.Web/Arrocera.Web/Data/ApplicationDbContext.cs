using Arrocera.Web.Models;
using ArroceraDuarte.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Clientes> Clientes { get; set; } = null!;
    public DbSet<Observaciones> Observaciones { get; set; } = null!;
    public DbSet<Variedades> Variedades { get; set; } = null!;
    public DbSet<CategoriasArroz> CategoriasArroz { get; set; } = null!;
    public DbSet<TicketsPesaje> TicketsPesaje { get; set; } = null!;
    public DbSet<PruebasLaboratorio> PruebasLaboratorio { get; set; } = null!;
    public DbSet<PruebaLaboratorioDetalle> PruebaLaboratorioDetalle { get; set; } = null!;
}
