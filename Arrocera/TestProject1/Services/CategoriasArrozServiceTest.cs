using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Arrocera.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Test.Services;

public class CategoriasArrozServiceTests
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
    public async Task Guardar_CategoriaValida_LaInsertaYNormalizaNombre()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new CategoriasArrozService(factory);
        var categoria = new CategoriasArroz
        {
            Nombre = "  Grado A  ",
            PartiduraMinima = 0,
            PartiduraMaxima = 15,
            Activo = true
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(categoria);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(categoria.CategoriaArrozId)).Value;
        Assert.NotNull(guardada);
        Assert.Equal("Grado A", guardada!.Nombre);
        Assert.Equal(0, guardada.PartiduraMinima);
        Assert.Equal(15, guardada.PartiduraMaxima);
        Assert.True(guardada.Activo);
    }

    [Fact]
    public async Task Guardar_PartiduraMinimaMayorQueMaxima_NoLaInserta()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new CategoriasArrozService(factory);
        var categoria = new CategoriasArroz
        {
            Nombre = "Rango Inválido",
            PartiduraMinima = 30,
            PartiduraMaxima = 20,
            Activo = true
        };

        // Act
        var resultado = await sut.Guardar(categoria);

        // Assert
        Assert.False(resultado.IsSuccess);
        var guardada = (await sut.Buscar(categoria.CategoriaArrozId)).Value;
        Assert.Null(guardada);
    }

    [Theory]
    [InlineData("Grado A")]
    [InlineData("grado a")]
    [InlineData("  GRADO A  ")]
    public async Task Guardar_NombreDuplicadoAlInsertar_NoLaInserta(string nombreDuplicado)
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new CategoriasArrozService(factory);

        await sut.Guardar(new CategoriasArroz
        {
            Nombre = "Grado A",
            PartiduraMinima = 0,
            PartiduraMaxima = 15,
            Activo = true
        });

        var duplicada = new CategoriasArroz
        {
            Nombre = nombreDuplicado,
            PartiduraMinima = 15.1,
            PartiduraMaxima = 25,
            Activo = true
        };

        // Act
        var resultado = await sut.Guardar(duplicada);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_CategoriaExistente_LaModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new CategoriasArrozService(factory);
        var categoria = new CategoriasArroz
        {
            Nombre = "Grado B",
            PartiduraMinima = 15,
            PartiduraMaxima = 30,
            Activo = true
        };
        await sut.Guardar(categoria);

        categoria.Nombre = "  Grado B Actualizado  ";
        categoria.PartiduraMinima = 16;
        categoria.PartiduraMaxima = 28;
        categoria.Activo = false;

        // Act
        var resultado = (Result<bool>)await sut.Guardar(categoria);

        // Assert
        Assert.True(resultado.Value);
        var modificada = (await sut.Buscar(categoria.CategoriaArrozId)).Value;
        Assert.NotNull(modificada);
        Assert.Equal("Grado B Actualizado", modificada!.Nombre);
        Assert.Equal(16, modificada.PartiduraMinima);
        Assert.Equal(28, modificada.PartiduraMaxima);
        Assert.False(modificada.Activo);
    }

    [Fact]
    public async Task Guardar_NombreDuplicadoAlModificar_NoLaModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new CategoriasArrozService(factory);

        var primera = new CategoriasArroz { Nombre = "Grado A", PartiduraMinima = 0, PartiduraMaxima = 15, Activo = true };
        var segunda = new CategoriasArroz { Nombre = "Grado B", PartiduraMinima = 15.1, PartiduraMaxima = 30, Activo = true };
        await sut.Guardar(primera);
        await sut.Guardar(segunda);

        segunda.Nombre = "grado a";

        // Act
        var resultado = await sut.Guardar(segunda);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task GetList_ConCriterio_FiltraCategorias()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new CategoriasArrozService(factory);

        await sut.Guardar(new CategoriasArroz { Nombre = "Grado A", PartiduraMinima = 0, PartiduraMaxima = 15, Activo = true });
        await sut.Guardar(new CategoriasArroz { Nombre = "Grado Inactivo", PartiduraMinima = 30.1, PartiduraMaxima = 50, Activo = false });

        // Act
        var activas = (await sut.GetList(c => c.Activo)).Value;

        // Assert
        Assert.NotNull(activas);
        Assert.Single(activas!);
        Assert.Equal("Grado A", activas![0].Nombre);
    }
}
