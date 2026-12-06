using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Arrocera.Services.Services;

public class TicketsPesajeService(IDbContextFactory<ApplicationDbContext> contextFactory)
{
    public async Task<Result> Guardar(TicketsPesaje ticket)
    {
        ticket.NumeroTicket = ticket.NumeroTicket.Trim();
        ticket.Placa = ticket.Placa.ToUpper().Trim();

        if (!await Existe(ticket.TicketPesajeId))
        {
            if (await ExisteNumeroTicket(ticket.NumeroTicket))
                return Result.Failure(new Error("Ticket Duplicado", "Ya existe un ticket registrado con ese número"));

            ticket.CreatedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;
            var inserto = await Insertar(ticket);
            return Result.Success(inserto);
        }
        else
        {
            if (await ExisteNumeroTicket(ticket.NumeroTicket, ticket.TicketPesajeId))
                return Result.Failure(new Error("Ticket Duplicado", "Ya existe otro ticket registrado con ese número"));

            ticket.UpdatedAt = DateTime.UtcNow;
            var modifico = await Modificar(ticket);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int ticketId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Set<TicketsPesaje>().AnyAsync(t => t.TicketPesajeId == ticketId);
    }

    private async Task<bool> ExisteNumeroTicket(string numeroTicket, int? idExcluir = null)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Set<TicketsPesaje>()
            .AnyAsync(t => t.NumeroTicket.ToLower() == numeroTicket.ToLower() && (!idExcluir.HasValue || t.TicketPesajeId != idExcluir.Value));
    }

    private async Task<bool> Insertar(TicketsPesaje ticket)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Set<TicketsPesaje>().Add(ticket);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(TicketsPesaje ticket)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Set<TicketsPesaje>().Update(ticket);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<TicketsPesaje?>> Buscar(int ticketId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var ticket = await contexto.Set<TicketsPesaje>()
            .Include(t => t.Cliente)
            .Include(t => t.Variedad)
            .Include(t => t.Usuario)
            .FirstOrDefaultAsync(t => t.TicketPesajeId == ticketId);
        return Result.Success(ticket);
    }

    public async Task<Result<List<TicketsPesaje>>> GetList(Expression<Func<TicketsPesaje, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var lista = await contexto.Set<TicketsPesaje>()
            .Include(t => t.Cliente)
            .Include(t => t.Variedad)
            .Include(t => t.Usuario)
            .Where(criterio)
            .AsNoTracking()
            .OrderByDescending(t => t.FechaHora)
            .ToListAsync();
        return Result.Success(lista);
    }

    public async Task<Result> Eliminar(int ticketId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Set<TicketsPesaje>()
            .Where(t => t.TicketPesajeId == ticketId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}