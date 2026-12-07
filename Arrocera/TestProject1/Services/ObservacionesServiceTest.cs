using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Arrocera.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Test.Services;

public class ObservacionesServiceTests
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
    public async Task Guardar_ObservacionValida_LaInsertaYNormalizaTexto()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new ObservacionesService(factory);
        var observacion = new Observaciones
        {
            Nombre = "  Humedad Inicial  ",
            UnidadMedida = "  %  ",
            Activo = true
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(observacion);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(observacion.ObservacionId)).Value;
        Assert.NotNull(guardada);
        Assert.Equal("Humedad Inicial", guardada!.Nombre);
        Assert.Equal("%", guardada.UnidadMedida);
    }

    [Theory]
    [InlineData("Humedad")]
    [InlineData("humedad")]
    [InlineData("  HUMEDAD  ")]
    public async Task Guardar_NombreDuplicado_NoLaInserta(string nombreDuplicado)
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new ObservacionesService(factory);

        await sut.Guardar(new Observaciones
        {
            Nombre = "Humedad",
            UnidadMedida = "%",
            Activo = true
        });

        var duplicada = new Observaciones
        {
            Nombre = nombreDuplicado,
            UnidadMedida = "%",
            Activo = true
        };

        // Act
        var resultado = await sut.Guardar(duplicada);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_ObservacionExistente_LaModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new ObservacionesService(factory);
        var observacion = new Observaciones
        {
            Nombre = "Observación Inicial",
            UnidadMedida = "%",
            Activo = true
        };
        await sut.Guardar(observacion);

        observacion.Nombre = "  Observación Actualizada  ";
        observacion.UnidadMedida = "  g/kg  ";
        observacion.Activo = false;

        // Act
        var resultado = (Result<bool>)await sut.Guardar(observacion);

        // Assert
        Assert.True(resultado.Value);
        var modificada = (await sut.Buscar(observacion.ObservacionId)).Value;
        Assert.NotNull(modificada);
        Assert.Equal("Observación Actualizada", modificada!.Nombre);
        Assert.Equal("g/kg", modificada.UnidadMedida);
        Assert.False(modificada.Activo);
    }

    [Fact]
    public async Task GetList_ConCriterio_FiltraObservaciones()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new ObservacionesService(factory);

        await sut.Guardar(new Observaciones { Nombre = "Humedad", UnidadMedida = "%", Activo = true });
        await sut.Guardar(new Observaciones { Nombre = "Impurezas", UnidadMedida = "%", Activo = false });

        // Act
        var activas = (await sut.GetList(o => o.Activo)).Value;

        // Assert
        Assert.NotNull(activas);
        Assert.Single(activas!);
        Assert.Equal("Humedad", activas![0].Nombre);
    }
}
