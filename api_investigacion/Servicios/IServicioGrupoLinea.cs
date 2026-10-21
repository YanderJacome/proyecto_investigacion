using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;

public interface IServicioGrupoLinea
{
    Task<List<GrupoLinea>> ListarAsync(int limite);
    Task<List<GrupoLinea>> ListarPorGrupoAsync(int grupoId);
    Task<List<GrupoLinea>> ListarPorLineaAsync(int lineaId);
    Task CrearAsync(GrupoLinea entidad);
    Task<int> EliminarAsync(int grupoId, int lineaId);
}