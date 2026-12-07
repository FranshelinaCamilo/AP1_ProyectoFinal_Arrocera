using System.ComponentModel.DataAnnotations;
using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Arrocera.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace Arrocera.Test.Services;

public class VariedadesServiceTests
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
    public void Modelo_CodigoVacio_FallaValidacionRequerida()
    {
        // Arrange
        var variedad = new Variedades
        {
            Nombre = "Taina",
            Codigo = "",
            Activo = true
        };
        var context = new ValidationContext(variedad);
        var resultados = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(variedad, context, resultados, validateAllProperties: true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(resultados, r => r.MemberNames.Contains(nameof(Variedades.Codigo)));
    }

    [Fact]
    public async Task Guardar_VariedadValida_LaInsertaYNormalizaCampos()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new VariedadesService(factory);
        var variedad = new Variedades
        {
            Nombre = "  Juma 58  ",
            Codigo = "  J58  ",
            Activo = true
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(variedad);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(variedad.VariedadId)).Value;
        Assert.NotNull(guardada);
        Assert.Equal("Juma 58", guardada!.Nombre);
        Assert.Equal("J58", guardada.Codigo);
        Assert.True(guardada.Activo);
    }

    [Theory]
    [InlineData("Juma 58")]
    [InlineData("juma 58")]
    [InlineData("  JUMA 58  ")]
    public async Task Guardar_NombreDuplicadoAlInsertar_NoLaInserta(string nombreDuplicado)
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new VariedadesService(factory);

        await sut.Guardar(new Variedades
        {
            Nombre = "Juma 58",
            Codigo = "J58",
            Activo = true
        });

        var duplicada = new Variedades
        {
            Nombre = nombreDuplicado,
            Codigo = "J58-2",
            Activo = true
        };

        // Act
        var resultado = await sut.Guardar(duplicada);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_VariedadExistente_LaModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new VariedadesService(factory);
        var variedad = new Variedades
        {
            Nombre = "IDIAP 52",
            Codigo = "ID52",
            Activo = true
        };
        await sut.Guardar(variedad);

        variedad.Nombre = "  IDIAP 52 Mejorado  ";
        variedad.Codigo = "  ID52M  ";
        variedad.Activo = false;

        // Act
        var resultado = (Result<bool>)await sut.Guardar(variedad);

        // Assert
        Assert.True(resultado.Value);
        var modificada = (await sut.Buscar(variedad.VariedadId)).Value;
        Assert.NotNull(modificada);
        Assert.Equal("IDIAP 52 Mejorado", modificada!.Nombre);
        Assert.Equal("ID52M", modificada.Codigo);
        Assert.False(modificada.Activo);
    }

    [Fact]
    public async Task Guardar_NombreDuplicadoAlModificar_NoLaModifica()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new VariedadesService(factory);

        var primera = new Variedades { Nombre = "Juma 58", Codigo = "J58", Activo = true };
        var segunda = new Variedades { Nombre = "Taina", Codigo = "TN1", Activo = true };
        await sut.Guardar(primera);
        await sut.Guardar(segunda);

        segunda.Nombre = "juma 58";

        // Act
        var resultado = await sut.Guardar(segunda);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task GetList_ConCriterio_FiltraVariedades()
    {
        // Arrange
        var factory = CreateFactory();
        var sut = new VariedadesService(factory);

        await sut.Guardar(new Variedades { Nombre = "Juma 58", Codigo = "J58", Activo = true });
        await sut.Guardar(new Variedades { Nombre = "Variedad Inactiva", Codigo = "VIN", Activo = false });

        // Act
        var activas = (await sut.GetList(v => v.Activo)).Value;

        // Assert
        Assert.NotNull(activas);
        Assert.Single(activas!);
        Assert.Equal("Juma 58", activas![0].Nombre);
    }
}
