using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioUniversidad
{
    Task<List<Universidad>> ListarAsync(int limite);
    Task<Universidad> ObtenerAsync(int id);
    Task CrearAsync(Universidad entidad);
    Task<int> ReemplazarAsync(int id, Universidad entidad);
    Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}