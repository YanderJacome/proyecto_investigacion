using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Repositorios;

public interface IRepositorioDocente
{
    Task<List<Docente>> ObtenerTodosAsync(int limite);
    Task<Docente?> ObtenerPorIdAsync(int cedula);
    Task CrearAsync(Docente entidad);
    Task<int> ActualizarAsync(int cedula, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int cedula);
}