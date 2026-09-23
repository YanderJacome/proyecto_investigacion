using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Repositorios;

public interface IRepositorioLineaInvestigacion
{
    Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite);
    Task<LineaInvestigacion?> ObtenerPorIdAsync(int id);
    Task<int> CrearAsync(LineaInvestigacion entidad);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}