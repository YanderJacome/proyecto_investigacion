using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioAreaConocimiento
{
    Task<List<AreaConocimiento>> ListarAsync(int limite);
    Task<AreaConocimiento> ObtenerAsync(string id);
    Task CrearAsync(AreaConocimiento entidad);
    Task<int> ReemplazarAsync(string id, AreaConocimiento entidad);
    Task<int> ActualizarParcialAsync(string id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(string id);
}