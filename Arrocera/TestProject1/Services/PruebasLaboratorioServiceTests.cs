using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Arrocera.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Test.Services;

public class PruebasLaboratorioServiceTests
{
    private sealed class SimpleDbContextFactory(DbContextOptions<ApplicationDbContext> options)
        : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => new(options);

        public ValueTask<ApplicationDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(new ApplicationDbContext(options));
    }

    private static IDbContextFactory<ApplicationDbContext> CreateFactory()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SimpleDbContextFactory(options);
    }

    private static async Task<(int TicketId, int CategoriaId, int ObservacionId, string AnalistaId)> SembrarDatosBaseAsync(
        IDbContextFactory<ApplicationDbContext> factory)
    {
        await using var contexto = await factory.CreateDbContextAsync();

        var cliente = new Clientes
        {
            Nombre = "Molinos del Norte",
            Rnc = "131777999",
            Telefono = "8095557799",
            Activo = true
        };
        var variedad = new Variedades
        {
            Nombre = "Juma 58",
            Codigo = "J58",
            Activo = true
        };
        var analista = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = "analista@arroceraduarte.com",
            Email = "analista@arroceraduarte.com",
            NombreCompleto = "Analista Laboratorio",
            Cargo = "Analista",
            Activo = true
        };
        var categoria = new CategoriasArroz
        {
            Nombre = "Grado A",
            PartiduraMinima = 0,
            PartiduraMaxima = 15,
            Activo = true
        };
        var observacion = new Observaciones
        {
            Nombre = "Humedad",
            UnidadMedida = "%",
            Activo = true
        };

        contexto.Clientes.Add(cliente);
        contexto.Variedades.Add(variedad);
        contexto.Users.Add(analista);
        contexto.CategoriasArroz.Add(categoria);
        contexto.Observaciones.Add(observacion);
        await contexto.SaveChangesAsync();

        var ticket = new TicketsPesaje
        {
            NumeroTicket = "TCK-900",
            ClienteId = cliente.ClienteId,
            VariedadId = variedad.VariedadId,
            UsuarioId = analista.Id,
            Placa = "L900900",
            CantidadSacos = 150,
            Estado = "En análisis"
        };

        contexto.TicketsPesaje.Add(ticket);
        await contexto.SaveChangesAsync();

        return (ticket.TicketPesajeId, categoria.CategoriaArrozId, observacion.ObservacionId, analista.Id);
    }

    private static PruebasLaboratorio CrearPruebaValida(
        int ticketId,
        int categoriaId,
        int observacionId,
        string analistaId)
    {
        var prueba = new PruebasLaboratorio
        {
            TicketPesajeId = ticketId,
            AnalistaId = analistaId,
            CategoriaArrozId = categoriaId,
            FechaHoraPrueba = new DateTime(2026, 12, 7, 14, 0, 0),
            PesoMuestraInicial = 200,
            PesoMuestraFinal = 185,
            HumedadInicial = 14.5,
            HumedadFinal = 12.2,
            PesoSeco = 176,
            PorcentajeSeco = 88.0,
            Integral = 92.0,
            Natural = 85.0,
            Entero = 78.0,
            Rotura = 10.0,
            Color = "Blanco",
            Estado = "Completado"
        };

        prueba.PruebasLaboratorioDetalle.Add(new PruebasLaboratorioDetalle
        {
            ObservacionId = observacionId,
            Cantidad = 12.2,
            Total = 12.2
        });

        return prueba;
    }

    [Fact]
    public async Task Guardar_PruebaValida_LaInsertaConDetalles()
    {
        // Arrange
        var factory = CreateFactory();
        var (ticketId, categoriaId, observacionId, analistaId) = await SembrarDatosBaseAsync(factory);
        var sut = new PruebasLaboratorioService(factory);
        var prueba = CrearPruebaValida(ticketId, categoriaId, observacionId, analistaId);

        // Act
        var resultado = await sut.Guardar(prueba);

        // Assert
        Assert.True(resultado.IsSuccess, resultado.Error.Description);
        var guardada = (await sut.Buscar(prueba.PruebaLaboratorioId)).Value;
        Assert.NotNull(guardada);
        Assert.Equal(ticketId, guardada!.TicketPesajeId);
        Assert.Equal(176.0, guardada.PesoSeco);
        Assert.Equal(88.0, guardada.PorcentajeSeco);
        Assert.Equal(10.0, guardada.Rotura);
        Assert.Single(guardada.PruebasLaboratorioDetalle);
    }

    [Fact]
    public async Task Guardar_TicketInvalido_NoLaInserta()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new PruebasLaboratorioService(factory);
        var prueba = new PruebasLaboratorio
        {
            TicketPesajeId = 0,
            AnalistaId = "analista-1",
            CategoriaArrozId = 1,
            Color = "Blanco"
        };

        // Act
        var resultado = await sut.Guardar(prueba);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_SinAnalista_NoLaInserta()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new PruebasLaboratorioService(factory);
        var prueba = new PruebasLaboratorio
        {
            TicketPesajeId = 1,
            AnalistaId = "   ",
            CategoriaArrozId = 1,
            Color = "Blanco"
        };

        // Act
        var resultado = await sut.Guardar(prueba);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task GetList_ConCriterio_FiltraPruebas()
    {
        // Arrange
        var factory = CreateFactory();
        var (ticketId, categoriaId, observacionId, analistaId) = await SembrarDatosBaseAsync(factory);
        var sut = new PruebasLaboratorioService(factory);

        var prueba = CrearPruebaValida(ticketId, categoriaId, observacionId, analistaId);
        prueba.Estado = "Completado";
        await sut.Guardar(prueba);

        // Act
        var completadas = (await sut.GetList(p => p.Estado == "Completado")).Value;

        // Assert
        Assert.NotNull(completadas);
        Assert.Single(completadas!);
        Assert.Equal(ticketId, completadas![0].TicketPesajeId);
    }
}
