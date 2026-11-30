using Aplicada1.Core;
using Arrocera.Data.Context;
using Arrocera.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Arrocera.Services.Services;

public class ClientesService(IDbContextFactory<Contexto> contextFactory) : IServiceResult<Cliente, int>
{
    public async Task<Result> Guardar(Cliente cliente)
    {
        if (!await Existe(cliente.ClienteId))
        {
            if (await ExisteRnc(cliente.Rnc))
                return Result.Failure(new Error("RNC Duplicado", "Ya existe un cliente registrado con ese RNC"));

            var inserto = await Insertar(cliente);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(cliente);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int? clienteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Clientes
            .AnyAsync(c => c.ClienteId == clienteId);
    }

    private async Task<bool> ExisteRnc(string rnc, int? clienteIdExcluir = null)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Clientes
            .AnyAsync(c => c.Rnc == rnc && (!clienteIdExcluir.HasValue || c.ClienteId != clienteIdExcluir.Value));
    }

    private async Task<bool> Insertar(Cliente cliente)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        cliente.CreatedAt = DateTime.UtcNow;
        cliente.UpdatedAt = DateTime.UtcNow;

        contexto.Clientes.Add(cliente);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Cliente cliente)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        cliente.UpdatedAt = DateTime.UtcNow;

        contexto.Update(cliente);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Cliente?>> Buscar(int clienteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Clientes
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId);
    }

    public async Task<Result<List<Cliente>>> GetList(Expression<Func<Cliente, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Clientes
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int clienteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Clientes
            .Where(c => c.ClienteId == clienteId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}
