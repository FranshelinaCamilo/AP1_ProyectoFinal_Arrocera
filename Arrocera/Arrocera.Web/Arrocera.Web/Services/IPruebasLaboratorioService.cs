using Aplicada1.Core;
using Arrocera.Web.Models;
using ArroceraDuarte.Models;
using System.Linq.Expressions;

namespace Arrocera.Web.Services;

public interface IPruebasLaboratorioService
{
    Task<Result> Guardar(PruebasLaboratorio prueba);
    Task<Result<PruebasLaboratorio?>> Buscar(int pruebaId);
    Task<Result> Eliminar(int pruebaId);
    Task<Result<List<PruebasLaboratorio>>> GetList(Expression<Func<PruebasLaboratorio, bool>> criterio);
    Task<List<PruebasLaboratorio>> Listar(Expression<Func<PruebasLaboratorio, bool>> criterio);
    Task<bool> Existe(int pruebaId);
}
