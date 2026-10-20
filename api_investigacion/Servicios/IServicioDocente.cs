using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioDocente
{
    Task<List<Docente>> ListarAsync(int limite);
    Task<Docente> ObtenerAsync(int cedula);
    Task CrearAsync(Docente entidad);
    Task<int> ReemplazarAsync(int cedula, Docente entidad);
    Task<int> ActualizarParcialAsync(int cedula, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int cedula);
}