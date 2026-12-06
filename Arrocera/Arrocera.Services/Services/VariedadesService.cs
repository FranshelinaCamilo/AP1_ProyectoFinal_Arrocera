using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Arrocera.Services.Services;

public class VariedadesService(IDbContextFactory<ApplicationDbContext> contextFactory) : IServiceResult<Variedades, int>
{
    public async Task<Result> Guardar(Variedades variedad)
    {
        variedad.Nombre = variedad.Nombre.Trim();
        variedad.Codigo = string.IsNullOrWhiteSpace(variedad.Codigo) ? null : variedad.Codigo.Trim();

        if (!await Existe(variedad.VariedadId))
        {
            if (await ExisteNombre(variedad.Nombre))
                return Result.Failure(new Error("Nombre Duplicado", "Ya existe una variedad registrada con ese nombre"));

            var inserto = await Insertar(variedad);
            return Result.Success(inserto);
        }
        else
        {
            if (await ExisteNombre(variedad.Nombre, variedad.VariedadId))
                return Result.Failure(new Error("Nombre Duplicado", "Ya existe otra variedad registrada con ese nombre"));

            var modifico = await Modificar(variedad);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int variedadId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Variedades.AnyAsync(v => v.VariedadId == variedadId);
    }

    private async Task<bool> ExisteNombre(string nombre, int? idExcluir = null)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Variedades
            .AnyAsync(v => v.Nombre.ToLower() == nombre.ToLower() && (!idExcluir.HasValue || v.VariedadId != idExcluir.Value));
    }

    private async Task<bool> Insertar(Variedades variedad)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Variedades.Add(variedad);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Variedades variedad)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Variedades.Update(variedad);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Variedades?>> Buscar(int variedadId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var variedad = await contexto.Variedades.FirstOrDefaultAsync(v => v.VariedadId == variedadId);
        return Result.Success(variedad);
    }

    public async Task<Result<List<Variedades>>> GetList(Expression<Func<Variedades, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var lista = await contexto.Variedades.Where(criterio).AsNoTracking().ToListAsync();
        return Result.Success(lista);
    }

    public async Task<Result> Eliminar(int variedadId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Variedades
            .Where(v => v.VariedadId == variedadId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}