using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Servicios;

public interface IServicioConsultas
{
    Task<List<DocentesPorGrupo>> ObtenerDocentesPorGrupoAsync();
    Task<List<SemillerosPorGrupo>> ObtenerSemillerosPorGrupoAsync();
    Task<List<LineasDeDocentes>> ObtenerLineasDeDocentesAsync();
    Task<List<SemillerosPorLinea>> ObtenerSemillerosPorLineaAsync();
    Task<List<AreasPorLinea>> ObtenerAreasPorLineaAsync();
    Task<List<OdsPorLinea>> ObtenerOdsPorLineaAsync();
    Task<List<LineasSinDocentes>> ObtenerLineasSinDocentesAsync();
    Task<List<GruposSinSemilleros>> ObtenerGruposSinSemillerosAsync();
    Task<List<AlcanceDeUsuarios>> ObtenerAlcanceDeUsuariosAsync();
    Task<List<UniversidadesConGrupos>> ObtenerUniversidadesConGruposAsync();
}