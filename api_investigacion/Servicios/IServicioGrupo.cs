using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;
public interface IServicioGrupo
{
    Task<List<GrupoInvestigacion>> ListarAsync(int limite);
    Task<GrupoInvestigacion> ObtenerAsync(int id);
    Task CrearAsync(GrupoInvestigacion entidad);
    Task<int> ReemplazarAsync(int id, GrupoInvestigacion entidad);
    Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}