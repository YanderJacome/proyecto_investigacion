using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;

public interface IServicioParticipaGrupo
{
    Task<List<ParticipaGrupo>> ListarAsync(int limite);
    Task<List<ParticipaGrupo>> ListarPorDocenteAsync(int docenteCedula);
    Task<List<ParticipaGrupo>> ListarPorGrupoAsync(int grupoId);
    Task CrearAsync(ParticipaGrupo entidad);
    Task<int> EliminarAsync(int docenteCedula, int grupoId);
}