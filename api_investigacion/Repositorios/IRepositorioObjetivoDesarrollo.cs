using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Repositorios;

public interface IRepositorioObjetivoDesarrollo
{
    Task<List<ObjetivoDesarrolloSostenible>> ObtenerTodosAsync(int limite);
    Task<ObjetivoDesarrolloSostenible?> ObtenerPorIdAsync(int id);
    Task CrearAsync(ObjetivoDesarrolloSostenible entidad);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}