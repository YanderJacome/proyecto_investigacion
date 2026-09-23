using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioLineaInvestigacion
{
    Task<List<LineaInvestigacion>> ListarAsync(int limite);
    Task<LineaInvestigacion> ObtenerAsync(int id);
    Task<int> CrearAsync(LineaInvestigacion entidad);  // devuelve el id generado
    Task<int> ReemplazarAsync(int id, LineaInvestigacion entidad);
    Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}