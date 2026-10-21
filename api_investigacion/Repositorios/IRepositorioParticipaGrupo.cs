using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;

public interface IRepositorioParticipaGrupo
{
    Task<List<ParticipaGrupo>> ObtenerTodosAsync(int limite);
    Task<List<ParticipaGrupo>> ObtenerPorDocenteAsync(int docenteCedula);
    Task<List<ParticipaGrupo>> ObtenerPorGrupoAsync(int grupoId);
    Task CrearAsync(ParticipaGrupo entidad);
    Task<int> EliminarAsync(int docenteCedula, int grupoId);
}