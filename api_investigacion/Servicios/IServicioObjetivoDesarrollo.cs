using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioObjetivoDesarrollo
{
    Task<List<ObjetivoDesarrolloSostenible>> ListarAsync(int limite);
    Task<ObjetivoDesarrolloSostenible> ObtenerAsync(int id);
    Task CrearAsync(ObjetivoDesarrolloSostenible entidad);
    Task<int> ReemplazarAsync(int id, ObjetivoDesarrolloSostenible entidad);
    Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}