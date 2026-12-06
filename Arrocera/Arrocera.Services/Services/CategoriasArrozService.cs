using Aplicada1.Core;
using Arrocera.Data.Data;
using Arrocera.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Arrocera.Services.Services;

public class CategoriasArrozService(IDbContextFactory<ApplicationDbContext> contextFactory)
{
    public async Task<Result> Guardar(CategoriasArroz categoria)
    {
        categoria.Nombre = categoria.Nombre.Trim();

        if (categoria.PartiduraMinima > categoria.PartiduraMaxima)
            return Result.Failure(new Error("Rango Inválido", "La partidura mínima no puede ser mayor que la máxima"));

        if (!await Existe(categoria.CategoriaArrozId))
        {
            if (await ExisteNombre(categoria.Nombre))
                return Result.Failure(new Error("Nombre Duplicado", "Ya existe una categoría registrada con ese nombre"));

            var inserto = await Insertar(categoria);
            return Result.Success(inserto);
        }
        else
        {
            if (await ExisteNombre(categoria.Nombre, categoria.CategoriaArrozId))
                return Result.Failure(new Error("Nombre Duplicado", "Ya existe otra categoría registrada con ese nombre"));

            var modifico = await Modificar(categoria);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int categoriaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Set<CategoriasArroz>().AnyAsync(c => c.CategoriaArrozId == categoriaId);
    }

    private async Task<bool> ExisteNombre(string nombre, int? idExcluir = null)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Set<CategoriasArroz>()
            .AnyAsync(c => c.Nombre.ToLower() == nombre.ToLower() && (!idExcluir.HasValue || c.CategoriaArrozId != idExcluir.Value));
    }

    private async Task<bool> Insertar(CategoriasArroz categoria)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Set<CategoriasArroz>().Add(categoria);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(CategoriasArroz categoria)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Set<CategoriasArroz>().Update(categoria);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<CategoriasArroz?>> Buscar(int categoriaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var categoria = await contexto.Set<CategoriasArroz>().FirstOrDefaultAsync(c => c.CategoriaArrozId == categoriaId);
        return Result.Success(categoria);
    }

    public async Task<Result<List<CategoriasArroz>>> GetList(Expression<Func<CategoriasArroz, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var lista = await contexto.Set<CategoriasArroz>().Where(criterio).AsNoTracking().ToListAsync();
        return Result.Success(lista);
    }

    public async Task<Result> Eliminar(int categoriaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Set<CategoriasArroz>()
            .Where(c => c.CategoriaArrozId == categoriaId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}