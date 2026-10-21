using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;
public interface IRepositorioOdsLinea
{
    Task<List<OdsLinea>> ObtenerTodosAsync(int limite);
    Task<List<OdsLinea>> ObtenerPorLineaAsync(int lineaId);
    Task<List<OdsLinea>> ObtenerPorOdsAsync(int odsId);
    Task CrearAsync(OdsLinea entidad);
    Task<int> EliminarAsync(int lineaId, int odsId);
}