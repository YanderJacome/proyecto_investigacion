using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;
public interface IServicioSemillero
{
    Task<List<Semillero>> ListarAsync(int limite);
    Task<Semillero> ObtenerAsync(int id);
    Task CrearAsync(Semillero entidad);
    Task<int> ReemplazarAsync(int id, Semillero entidad);
    Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}