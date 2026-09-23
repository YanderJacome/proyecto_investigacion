using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioTerminoClave
{
    Task<List<TerminoClave>> ListarAsync(int limite);
    Task<TerminoClave> ObtenerAsync(string termino);
    Task CrearAsync(TerminoClave entidad);
    Task<int> ReemplazarAsync(string termino, TerminoClave entidad);
    Task<int> ActualizarParcialAsync(string termino, Dictionary<string, object> datos);
    Task<int> EliminarAsync(string termino);
}