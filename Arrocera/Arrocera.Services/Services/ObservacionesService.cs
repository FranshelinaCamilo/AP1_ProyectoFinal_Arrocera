using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Arrocera.Services.Services;

public class ObservacionesService(IDbContextFactory<ApplicationDbContext> contextFactory) : IServiceResult<Observaciones, int>
{
    public async Task<Result> Guardar(Observaciones observacion)
    {
        if (!await Existe(observacion.ObservacionId))
        {
            if (await ExisteNombre(observacion.Nombre))
                return Result.Failure(new Error("Observación Duplicada", "Ya existe una observación registrada con ese nombre"));

            var inserto = await Insertar(observacion);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(observacion);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int? observacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Observaciones
            .AnyAsync(o => o.ObservacionId == observacionId);
    }

    private async Task<bool> ExisteNombre(string nombre, int? observacionIdExcluir = null)
    {
        var normalizado = nombre.Trim().ToLower();
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Observaciones
            .AnyAsync(o => o.Nombre.ToLower() == normalizado && (!observacionIdExcluir.HasValue || o.ObservacionId != observacionIdExcluir.Value));
    }

    private async Task<bool> Insertar(Observaciones observacion)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        observacion.Nombre = observacion.Nombre.Trim();
        observacion.UnidadMedida = observacion.UnidadMedida.Trim();
        observacion.CreatedAt = DateTime.UtcNow;
        observacion.UpdatedAt = DateTime.UtcNow;

        contexto.Observaciones.Add(observacion);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Observaciones observacion)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        observacion.Nombre = observacion.Nombre.Trim();
        observacion.UnidadMedida = observacion.UnidadMedida.Trim();
        observacion.UpdatedAt = DateTime.UtcNow;

        contexto.Update(observacion);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Observaciones?>> Buscar(int observacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Observaciones
            .FirstOrDefaultAsync(o => o.ObservacionId == observacionId);
    }

    public async Task<Result<List<Observaciones>>> GetList(Expression<Func<Observaciones, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Observaciones
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int observacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Observaciones
            .Where(o => o.ObservacionId == observacionId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}
