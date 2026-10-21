using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;
public interface IRepositorioAcLinea
{
    Task<List<AcLinea>> ObtenerTodosAsync(int limite);
    Task<List<AcLinea>> ObtenerPorLineaAsync(int lineaId);
    Task<List<AcLinea>> ObtenerPorAreaAsync(string areaId);
    Task CrearAsync(AcLinea entidad);
    Task<int> EliminarAsync(int lineaId, string areaId);
}