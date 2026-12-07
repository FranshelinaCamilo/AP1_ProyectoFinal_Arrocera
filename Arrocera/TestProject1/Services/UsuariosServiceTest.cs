using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Services.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Arrocera.Test.Services;

public class UsuariosServiceTests
{
    private sealed class SimpleDbContextFactory(DbContextOptions<ApplicationDbContext> options)
        : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => new(options);

        public ValueTask<ApplicationDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(new ApplicationDbContext(options));
    }

    private static (IDbContextFactory<ApplicationDbContext> Factory, UserManager<ApplicationUser> UserManager) CreateSutDependencies()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var factory = new SimpleDbContextFactory(options);
        var storeContext = new ApplicationDbContext(options);
        var store = new UserStore<ApplicationUser, IdentityRole, ApplicationDbContext>(storeContext);

        var identityOptions = Options.Create(new IdentityOptions
        {
            Password = new PasswordOptions
            {
                RequireDigit = false,
                RequiredLength = 6,
                RequireNonAlphanumeric = false,
                RequireUppercase = false,
                RequireLowercase = false
            }
        });

        var passwordHasher = new PasswordHasher<ApplicationUser>();
        var userValidators = new[] { new UserValidator<ApplicationUser>() };
        var passwordValidators = new[] { new PasswordValidator<ApplicationUser>() };
        var keyNormalizer = new UpperInvariantLookupNormalizer();
        var errors = new IdentityErrorDescriber();
        var logger = NullLogger<UserManager<ApplicationUser>>.Instance;

        var userManager = new UserManager<ApplicationUser>(
            store,
            identityOptions,
            passwordHasher,
            userValidators,
            passwordValidators,
            keyNormalizer,
            errors,
            services: null!,
            logger);

        return (factory, userManager);
    }

    private static ApplicationUser CrearUsuarioValido(string email = "ana.perez@arroceraduarte.com", string cargo = "Analista")
        => new()
        {
            UserName = email,
            Email = email,
            NombreCompleto = "Ana Pérez",
            Cargo = cargo
        };

    [Fact]
    public async Task Guardar_UsuarioNuevoValido_LoInserta()
    {
        // Arrange
        var (factory, userManager) = CreateSutDependencies();
        var sut = new UsuariosService(factory, userManager);
        var usuario = CrearUsuarioValido();

        // Act
        var resultado = (Result<bool>)await sut.Guardar(usuario, "Clave123!");

        // Assert
        Assert.True(resultado.Value);
        var guardado = (await sut.Buscar(usuario.Id)).Value;
        Assert.NotNull(guardado);
        Assert.Equal("ana.perez@arroceraduarte.com", guardado!.Email);
        Assert.True(guardado.Activo);
        Assert.NotEqual(default, guardado.FechaCreacion);
    }

    [Fact]
    public async Task Guardar_SinCorreo_NoLoInserta()
    {
        // Arrange
        var (factory, userManager) = CreateSutDependencies();
        var sut = new UsuariosService(factory, userManager);
        var usuario = new ApplicationUser
        {
            UserName = "sin-correo",
            Email = "",
            NombreCompleto = "Sin Correo",
            Cargo = "Analista"
        };

        // Act
        var resultado = await sut.Guardar(usuario, "Clave123!");

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_UsuarioNuevoSinPassword_NoLoInserta()
    {
        // Arrange
        var (factory, userManager) = CreateSutDependencies();
        var sut = new UsuariosService(factory, userManager);
        var usuario = CrearUsuarioValido("sin.clave@arroceraduarte.com");

        // Act
        var resultado = await sut.Guardar(usuario, null);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task Guardar_UsuarioExistente_LoModifica()
    {
        // Arrange
        var (factory, userManager) = CreateSutDependencies();
        var sut = new UsuariosService(factory, userManager);
        var usuario = CrearUsuarioValido("carlos.diaz@arroceraduarte.com", "Analista");
        await sut.Guardar(usuario, "Clave123!");

        usuario.NombreCompleto = "Carlos Díaz Modificado";
        usuario.Cargo = "Administrador";
        usuario.Activo = false;

        // Act
        var resultado = (Result<bool>)await sut.Guardar(usuario);

        // Assert
        Assert.True(resultado.Value);
        var modificado = (await sut.Buscar(usuario.Id)).Value;
        Assert.NotNull(modificado);
        Assert.Equal("Carlos Díaz Modificado", modificado!.NombreCompleto);
        Assert.Equal("Administrador", modificado.Cargo);
        Assert.False(modificado.Activo);
    }

    [Fact]
    public async Task Guardar_CorreoDuplicadoAlModificar_NoLoModifica()
    {
        // Arrange
        var (factory, userManager) = CreateSutDependencies();
        var sut = new UsuariosService(factory, userManager);

        var primero = CrearUsuarioValido("uno@arroceraduarte.com", "Analista");
        var segundo = CrearUsuarioValido("dos@arroceraduarte.com", "Analista");
        await sut.Guardar(primero, "Clave123!");
        await sut.Guardar(segundo, "Clave123!");

        segundo.Email = "uno@arroceraduarte.com";
        segundo.NormalizedEmail = "UNO@ARROCERADUARTE.COM";

        // Act
        var resultado = await sut.Guardar(segundo);

        // Assert
        Assert.False(resultado.IsSuccess);
    }

    [Fact]
    public async Task GetList_ConCriterio_FiltraUsuarios()
    {
        // Arrange
        var (factory, userManager) = CreateSutDependencies();
        var sut = new UsuariosService(factory, userManager);

        await sut.Guardar(CrearUsuarioValido("admin@arroceraduarte.com", "Administrador"), "Clave123!");
        await sut.Guardar(CrearUsuarioValido("analista@arroceraduarte.com", "Analista"), "Clave123!");

        // Act
        var admins = (await sut.GetList(u => u.Cargo == "Administrador")).Value;

        // Assert
        Assert.NotNull(admins);
        Assert.Single(admins!);
        Assert.Equal("admin@arroceraduarte.com", admins![0].Email);
    }
}
