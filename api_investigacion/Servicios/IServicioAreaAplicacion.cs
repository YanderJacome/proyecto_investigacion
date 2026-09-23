using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioAreaAplicacion
{
    Task<List<AreaAplicacion>> ListarAsync(int limite);
    Task<AreaAplicacion> ObtenerAsync(int id);
    Task CrearAsync(AreaAplicacion entidad);
    Task<int> ReemplazarAsync(int id, AreaAplicacion entidad);
    Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}