using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;
public interface IRepositorioSemillero
{
    Task<List<Semillero>> ObtenerTodosAsync(int limite);
    Task<Semillero?> ObtenerPorIdAsync(int id);
    Task CrearAsync(Semillero entidad);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}