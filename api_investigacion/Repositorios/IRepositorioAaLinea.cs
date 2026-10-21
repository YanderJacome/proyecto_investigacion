using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;
public interface IRepositorioAaLinea
{
    Task<List<AaLinea>> ObtenerTodosAsync(int limite);
    Task<List<AaLinea>> ObtenerPorAreaAsync(int areaId);
    Task<List<AaLinea>> ObtenerPorLineaAsync(int lineaId);
    Task CrearAsync(AaLinea entidad);
    Task<int> EliminarAsync(int areaId, int lineaId);
}