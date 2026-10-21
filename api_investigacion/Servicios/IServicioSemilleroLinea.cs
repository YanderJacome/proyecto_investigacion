using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;
public interface IServicioSemilleroLinea
{
    Task<List<SemilleroLinea>> ListarAsync(int limite);
    Task<List<SemilleroLinea>> ListarPorSemilleroAsync(int semilleroId);
    Task<List<SemilleroLinea>> ListarPorLineaAsync(int lineaId);
    Task CrearAsync(SemilleroLinea entidad);
    Task<int> EliminarAsync(int semilleroId, int lineaId);
}