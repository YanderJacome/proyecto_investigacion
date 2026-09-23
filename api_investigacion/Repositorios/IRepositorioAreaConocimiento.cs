using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Repositorios;

public interface IRepositorioAreaConocimiento
{
    Task<List<AreaConocimiento>> ObtenerTodosAsync(int limite);
    Task<AreaConocimiento?> ObtenerPorIdAsync(string id);
    Task CrearAsync(AreaConocimiento entidad);
    Task<int> ActualizarAsync(string id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(string id);
}