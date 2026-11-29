using Aplicada1.Core;
using Arrocera.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Arrocera.Web.Services;

public class UsuariosService(
    IDbContextFactory<ApplicationDbContext> contextFactory,
    UserManager<ApplicationUser> userManager) : IServiceResult<ApplicationUser, string>
{
    public async Task<Result> Guardar(ApplicationUser usuario, string? password = null)
    {
        if (string.IsNullOrWhiteSpace(usuario.Email))
            return Result.Failure(new Error("Correo Requerido", "El correo electrónico es obligatorio"));

        if (!await Existe(usuario.Id))
        {
            if (await ExisteEmail(usuario.Email))
                return Result.Failure(new Error("Correo Duplicado", "Ya existe un usuario registrado con ese correo"));

            if (string.IsNullOrWhiteSpace(password))
                return Result.Failure(new Error("Contraseña Requerida", "Debe indicar una contraseña para crear el usuario"));

            var inserto = await Insertar(usuario, password);
            return inserto
                ? Result.Success(true)
                : Result.Failure(new Error("Error al Crear", "No se pudo registrar el usuario"));
        }
        else
        {
            if (await ExisteEmail(usuario.Email, usuario.Id))
                return Result.Failure(new Error("Correo Duplicado", "Ya existe otro usuario registrado con ese correo"));

            var modifico = await Modificar(usuario);
            return Result.Success(modifico);
        }
    }

    public async Task<Result> Guardar(ApplicationUser usuario)
        => await Guardar(usuario, null);

    private async Task<bool> Existe(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Users.AnyAsync(u => u.Id == id);
    }

    private async Task<bool> ExisteEmail(string email, string? idExcluir = null)
    {
        var emailNormalizado = email.Trim().ToUpperInvariant();
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Users
            .AnyAsync(u => u.NormalizedEmail == emailNormalizado &&
                         (string.IsNullOrWhiteSpace(idExcluir) || u.Id != idExcluir));
    }

    private async Task<bool> Insertar(ApplicationUser usuario, string password)
    {
        if (usuario.FechaCreacion == default)
            usuario.FechaCreacion = DateTime.UtcNow;

        usuario.Activo = true;
        var identityResult = await userManager.CreateAsync(usuario, password);
        return identityResult.Succeeded;
    }

    private async Task<bool> Modificar(ApplicationUser usuario)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var existente = await contexto.Users.FirstOrDefaultAsync(u => u.Id == usuario.Id);
        if (existente is null)
            return false;

        existente.NombreCompleto = usuario.NombreCompleto;
        existente.Cargo = usuario.Cargo;
        existente.AvatarUrl = usuario.AvatarUrl;
        existente.Email = usuario.Email;
        existente.UserName = usuario.UserName;
        existente.NormalizedEmail = usuario.NormalizedEmail;
        existente.NormalizedUserName = usuario.NormalizedUserName;
        existente.Activo = usuario.Activo;

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<ApplicationUser?>> Buscar(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return Result.Success<ApplicationUser?>(null);

        await using var contexto = await contextFactory.CreateDbContextAsync();
        var usuario = await contexto.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        return Result.Success<ApplicationUser?>(usuario);
    }

    public async Task<Result<List<ApplicationUser>>> GetList(Expression<Func<ApplicationUser, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var lista = await contexto.Users
            .Where(criterio)
            .AsNoTracking()
            .OrderByDescending(u => u.FechaCreacion)
            .ToListAsync();

        return Result.Success(lista);
    }

    public async Task<Result> Eliminar(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return Result.Success(false);

        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Users
            .Where(u => u.Id == id)
            .ExecuteDeleteAsync() > 0;

        return Result.Success(eliminado);
    }
}
