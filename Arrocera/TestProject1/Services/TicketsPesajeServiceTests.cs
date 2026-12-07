using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Arrocera.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Test.Services;

public class TicketsPesajeServiceTests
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

    private static async Task<(int ClienteId, int VariedadId, string UsuarioId)> SembrarDatosBaseAsync(
        IDbContextFactory<ApplicationDbContext> factory)
    {
        await using var contexto = await factory.CreateDbContextAsync();

        var cliente = new Clientes
        {
            Nombre = "Productor Duarte",
            Rnc = "131555888",
            Telefono = "8095558888",
            Activo = true
        };
        var variedad = new Variedades
        {
            Nombre = "Juma 58",
            Codigo = "J58",
            Activo = true
        };
        var usuario = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = "pesaje@arroceraduarte.com",
            Email = "pesaje@arroceraduarte.com",
            NombreCompleto = "Operador Báscula",
            Cargo = "Analista",
            Activo = true
        };

        contexto.Clientes.Add(cliente);
        contexto.Variedades.Add(variedad);
        contexto.Users.Add(usuario);
        await contexto.SaveChangesAsync();

        return (cliente.ClienteId, variedad.VariedadId, usuario.Id);
    }

    [Fact]
    public async Task Guardar_TicketValido_LoInsertaYNormalizaCampos()
    {
        // Arrange
        var factory = CreateFactory();
        var (clienteId, variedadId, usuarioId) = await SembrarDatosBaseAsync(factory);
        var sut = new TicketsPesajeService(factory);

        var ticket = new TicketsPesaje
        {
            NumeroTicket = "  TCK-001  ",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "  l456789  ",
            FechaHora = new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc),
            CantidadSacos = 120,
            Estado = "Pendiente"
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(ticket);

        // Assert
        Assert.True(resultado.Value);
        var guardado = (await sut.Buscar(ticket.TicketPesajeId)).Value;
        Assert.NotNull(guardado);
        Assert.Equal("TCK-001", guardado!.NumeroTicket);
        Assert.Equal("L456789", guardado.Placa);
        Assert.Equal(120, guardado.CantidadSacos);
        Assert.Equal("Pendiente", guardado.Estado);
        Assert.NotNull(guardado.Cliente);
        Assert.NotNull(guardado.Variedad);
        Assert.NotNull(guardado.Usuario);
    }

    [Theory]
    [InlineData("TCK-001")]
    [InlineData("tck-001")]
    [InlineData("  TCK-001  ")]
    public async Task Guardar_NumeroTicketDuplicadoAlInsertar_NoLoInserta(string numeroDuplicado)
    {
        // Arrange
        var factory = CreateFactory();
        var (clienteId, variedadId, usuarioId) = await SembrarDatosBaseAsync(factory);
        var sut = new TicketsPesajeService(factory);

        await sut.Guardar(new TicketsPesaje
        {
            NumeroTicket = "TCK-001",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "L111111",
            CantidadSacos = 80,
            Estado = "Pendiente"
        });

        var duplicado = new TicketsPesaje
        {
            NumeroTicket = numeroDuplicado,
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "L222222",
            CantidadSacos = 95,
            Estado = "Pendiente"
        };

        // Act
        var resultado = await sut.Guardar(duplicado);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_TicketExistente_LoModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var (clienteId, variedadId, usuarioId) = await SembrarDatosBaseAsync(factory);
        var sut = new TicketsPesajeService(factory);

        var ticket = new TicketsPesaje
        {
            NumeroTicket = "TCK-010",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "g123456",
            CantidadSacos = 100,
            Estado = "Pendiente"
        };
        await sut.Guardar(ticket);

        ticket.Placa = "  g654321  ";
        ticket.CantidadSacos = 150;
        ticket.Estado = "En análisis";

        // Act
        var resultado = (Result<bool>)await sut.Guardar(ticket);

        // Assert
        Assert.True(resultado.Value);
        var modificado = (await sut.Buscar(ticket.TicketPesajeId)).Value;
        Assert.NotNull(modificado);
        Assert.Equal("G654321", modificado!.Placa);
        Assert.Equal(150, modificado.CantidadSacos);
        Assert.Equal("En análisis", modificado.Estado);
    }

    [Fact]
    public async Task Guardar_NumeroTicketDuplicadoAlModificar_NoLoModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var (clienteId, variedadId, usuarioId) = await SembrarDatosBaseAsync(factory);
        var sut = new TicketsPesajeService(factory);

        var primero = new TicketsPesaje
        {
            NumeroTicket = "TCK-100",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "L100100",
            CantidadSacos = 50,
            Estado = "Pendiente"
        };
        var segundo = new TicketsPesaje
        {
            NumeroTicket = "TCK-101",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "L101101",
            CantidadSacos = 60,
            Estado = "Pendiente"
        };
        await sut.Guardar(primero);
        await sut.Guardar(segundo);

        segundo.NumeroTicket = "tck-100";

        // Act
        var resultado = await sut.Guardar(segundo);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task GetList_ConCriterio_FiltraTicketsYOrdenaPorFechaDesc()
    {
        // Arrange
        var factory = CreateFactory();
        var (clienteId, variedadId, usuarioId) = await SembrarDatosBaseAsync(factory);
        var sut = new TicketsPesajeService(factory);

        await sut.Guardar(new TicketsPesaje
        {
            NumeroTicket = "TCK-201",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "L201201",
            FechaHora = new DateTime(2026, 12, 5, 8, 0, 0, DateTimeKind.Utc),
            CantidadSacos = 70,
            Estado = "Analizado"
        });
        await sut.Guardar(new TicketsPesaje
        {
            NumeroTicket = "TCK-202",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "L202202",
            FechaHora = new DateTime(2026, 12, 7, 11, 0, 0, DateTimeKind.Utc),
            CantidadSacos = 90,
            Estado = "Pendiente"
        });
        await sut.Guardar(new TicketsPesaje
        {
            NumeroTicket = "TCK-203",
            ClienteId = clienteId,
            VariedadId = variedadId,
            UsuarioId = usuarioId,
            Placa = "L203203",
            FechaHora = new DateTime(2026, 12, 6, 9, 0, 0, DateTimeKind.Utc),
            CantidadSacos = 110,
            Estado = "Pendiente"
        });

        // Act
        var pendientes = (await sut.GetList(t => t.Estado == "Pendiente")).Value;

        // Assert
        Assert.NotNull(pendientes);
        Assert.Equal(2, pendientes!.Count);
        Assert.Equal("TCK-202", pendientes[0].NumeroTicket);
        Assert.Equal("TCK-203", pendientes[1].NumeroTicket);
    }
}
