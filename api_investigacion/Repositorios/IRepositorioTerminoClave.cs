using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Repositorios;

public interface IRepositorioTerminoClave
{
    Task<List<TerminoClave>> ObtenerTodosAsync(int limite);
    Task<TerminoClave?> ObtenerPorIdAsync(string termino);
    Task CrearAsync(TerminoClave entidad);
    Task<int> ActualizarAsync(string termino, Dictionary<string, object> datos);
    Task<int> EliminarAsync(string termino);
}