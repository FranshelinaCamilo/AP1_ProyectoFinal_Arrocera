using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Arrocera.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Test.Services;

public class ClientesServiceSinHelpersTests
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

    [Fact]
    public async Task Guardar_ClienteValido_LoInserta()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new ClientesService(factory);
        var cliente = new Clientes
        {
            Nombre = "Molinos del Cibao",
            Rnc = "131000111",
            Telefono = "8095551111",
            Activo = true
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(cliente);

        // Assert
        Assert.True(resultado.Value);
        var guardado = (await sut.Buscar(cliente.ClienteId)).Value;
        Assert.NotNull(guardado);
        Assert.Equal("131000111", guardado!.Rnc);
    }

    [Fact]
    public async Task Guardar_RncDuplicado_NoLoInserta()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new ClientesService(factory);

        await sut.Guardar(new Clientes
        {
            Nombre = "Molinos del Cibao",
            Rnc = "131000222",
            Telefono = "8095552221",
            Activo = true
        });

        var duplicado = new Clientes
        {
            Nombre = "Otro Nombre",
            Rnc = "131000222",
            Telefono = "8095552222",
            Activo = true
        };

        // Act
        var resultado = await sut.Guardar(duplicado);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_ClienteExistente_LoModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new ClientesService(factory);
        var cliente = new Clientes
        {
            Nombre = "Cliente Inicial",
            Rnc = "131000333",
            Telefono = "8095553331",
            Activo = true
        };
        await sut.Guardar(cliente);

        cliente.Nombre = "Cliente Actualizado";
        cliente.Activo = false;

        // Act
        var resultado = (Result<bool>)await sut.Guardar(cliente);

        // Assert
        Assert.True(resultado.Value);
        var modificado = (await sut.Buscar(cliente.ClienteId)).Value;
        Assert.NotNull(modificado);
        Assert.Equal("Cliente Actualizado", modificado!.Nombre);
        Assert.False(modificado.Activo);
    }
}
