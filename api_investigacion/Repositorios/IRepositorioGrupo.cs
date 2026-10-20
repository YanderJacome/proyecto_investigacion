using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;
public interface IRepositorioGrupo
{
    Task<List<GrupoInvestigacion>> ObtenerTodosAsync(int limite);
    Task<GrupoInvestigacion?> ObtenerPorIdAsync(int id);
    Task CrearAsync(GrupoInvestigacion entidad);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}