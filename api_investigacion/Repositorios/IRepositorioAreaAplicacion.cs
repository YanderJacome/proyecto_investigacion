using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Repositorios;

public interface IRepositorioAreaAplicacion
{
    Task<List<AreaAplicacion>> ObtenerTodosAsync(int limite);
    Task<AreaAplicacion?> ObtenerPorIdAsync(int id);
    Task CrearAsync(AreaAplicacion entidad);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}