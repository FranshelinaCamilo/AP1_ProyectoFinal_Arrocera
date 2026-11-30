using Aplicada1.Core;
using Arrocera.Data.Context;
using Arrocera.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace Arrocera.Services.Services;

public class PruebasLaboratorioService(IDbContextFactory<Contexto> contextFactory)
    : IServiceResult<PruebasLaboratorio, int>
{
    public async Task<Result> Guardar(PruebasLaboratorio prueba)
    {
        if (prueba is null)
            return Result.Failure(new Error("DatosInvalidos", "La prueba de laboratorio no puede ser nula."));

        if (prueba.TicketPesajeId <= 0)
            return Result.Failure(new Error("TicketRequerido", "Debe asociarse un ticket de pesaje válido."));

        if (string.IsNullOrWhiteSpace(prueba.AnalistaId))
            return Result.Failure(new Error("AnalistaRequerido", "Debe asignarse un analista válido a la prueba de laboratorio."));

        try
        {
            if (!await Existe(prueba.PruebaLaboratorioId))
            {
                var inserto = await Insertar(prueba);
                return inserto
                    ? Result.Success(true)
                    : Result.Failure(new Error("ErrorGuardar", "No se pudo registrar la prueba de laboratorio."));
            }
            else
            {
                var modifico = await Modificar(prueba);
                return modifico
                    ? Result.Success(true)
                    : Result.Failure(new Error("ErrorModificar", "No se pudo actualizar la prueba de laboratorio."));
            }
        }
        catch (DbUpdateException ex)
        {
            var detalle = ex.InnerException?.InnerException?.Message
                       ?? ex.InnerException?.Message
                       ?? ex.Message;

            return Result.Failure(new Error("ErrorBD", $"Error al guardar en base de datos: {detalle}"));
        }
        catch (Exception ex)
        {
            var detalle = ex.InnerException?.Message ?? ex.Message;
            return Result.Failure(new Error("ErrorInesperado", $"Error inesperado: {detalle}"));
        }
    }

    public async Task<bool> Existe(int pruebaLaboratorioId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.PruebasLaboratorios
            .AnyAsync(p => p.PruebaLaboratorioId == pruebaLaboratorioId);
    }

    private async Task<bool> Insertar(PruebasLaboratorio prueba)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        prueba.TicketPesaje = null;
        prueba.Analista = null;
        prueba.CategoriaArroz = null;
        prueba.Color ??= string.Empty;
        prueba.CreatedAt = DateTime.UtcNow;
        prueba.UpdatedAt = DateTime.UtcNow;
        prueba.PruebasLaboratorioDetalles ??= [];

        foreach (var detalle in prueba.PruebasLaboratorioDetalles)
        {
            detalle.Id = 0;
            detalle.PruebaLaboratorio = null;
            detalle.Observacion = null;
        }

        contexto.PruebasLaboratorios.Add(prueba);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(PruebasLaboratorio prueba)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var pruebaExistente = await contexto.PruebasLaboratorios
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PruebaLaboratorioId == prueba.PruebaLaboratorioId);

        if (pruebaExistente is null)
            return false;

        await contexto.PruebasLaboratorioDetalles
            .Where(d => d.PruebaLaboratorioId == prueba.PruebaLaboratorioId)
            .ExecuteDeleteAsync();

        prueba.TicketPesaje = null;
        prueba.Analista = null;
        prueba.CategoriaArroz = null;
        prueba.Color ??= string.Empty;
        prueba.CreatedAt = pruebaExistente.CreatedAt;
        prueba.UpdatedAt = DateTime.UtcNow;
        prueba.PruebasLaboratorioDetalles ??= [];

        foreach (var detalle in prueba.PruebasLaboratorioDetalles)
        {
            detalle.Id = 0;
            detalle.PruebaLaboratorioId = prueba.PruebaLaboratorioId;
            detalle.PruebaLaboratorio = null;
            detalle.Observacion = null;
        }

        contexto.Update(prueba);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<PruebasLaboratorio?>> Buscar(int pruebaLaboratorioId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var prueba = await contexto.PruebasLaboratorios
            .Include(p => p.TicketPesaje)
            .Include(p => p.Analista)
            .Include(p => p.CategoriaArroz)
            .Include(p => p.PruebasLaboratorioDetalles)
                .ThenInclude(d => d.Observacion)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PruebaLaboratorioId == pruebaLaboratorioId);

        return prueba;
    }

    public async Task<Result<List<PruebasLaboratorio>>> GetList(Expression<Func<PruebasLaboratorio, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.PruebasLaboratorios
            .Include(p => p.TicketPesaje)
            .Include(p => p.Analista)
            .Include(p => p.CategoriaArroz)
            .Include(p => p.PruebasLaboratorioDetalles)
                .ThenInclude(d => d.Observacion)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int pruebaLaboratorioId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var prueba = await contexto.PruebasLaboratorios
            .Include(p => p.PruebasLaboratorioDetalles)
            .FirstOrDefaultAsync(p => p.PruebaLaboratorioId == pruebaLaboratorioId);

        if (prueba is null)
            return Result.Failure(new Error("PruebaNoEncontrada", "La prueba de laboratorio no fue encontrada."));

        contexto.PruebasLaboratorioDetalles.RemoveRange(prueba.PruebasLaboratorioDetalles);
        contexto.PruebasLaboratorios.Remove(prueba);

        var cantidad = await contexto.SaveChangesAsync();
        return cantidad > 0
            ? Result.Success(true)
            : Result.Failure(new Error("ErrorEliminar", "No se pudo eliminar la prueba de laboratorio."));
    }

    public async Task<List<PruebasLaboratorio>> Listar(Expression<Func<PruebasLaboratorio, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.PruebasLaboratorios
            .Include(p => p.TicketPesaje)
            .Include(p => p.Analista)
            .Include(p => p.CategoriaArroz)
            .Include(p => p.PruebasLaboratorioDetalles)
                .ThenInclude(d => d.Observacion)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
