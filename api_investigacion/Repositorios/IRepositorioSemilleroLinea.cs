using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;
public interface IRepositorioSemilleroLinea
{
    Task<List<SemilleroLinea>> ObtenerTodosAsync(int limite);
    Task<List<SemilleroLinea>> ObtenerPorSemilleroAsync(int semilleroId);
    Task<List<SemilleroLinea>> ObtenerPorLineaAsync(int lineaId);
    Task CrearAsync(SemilleroLinea entidad);
    Task<int> EliminarAsync(int semilleroId, int lineaId);
}