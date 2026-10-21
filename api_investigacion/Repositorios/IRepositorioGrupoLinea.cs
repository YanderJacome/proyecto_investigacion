using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;

public interface IRepositorioGrupoLinea
{
    Task<List<GrupoLinea>> ObtenerTodosAsync(int limite);
    Task<List<GrupoLinea>> ObtenerPorGrupoAsync(int grupoId);
    Task<List<GrupoLinea>> ObtenerPorLineaAsync(int lineaId);
    Task CrearAsync(GrupoLinea entidad);
    Task<int> EliminarAsync(int grupoId, int lineaId);
}