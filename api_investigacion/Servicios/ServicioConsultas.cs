using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioConsultas : IServicioConsultas
{
    private readonly IRepositorioConsultas _repositorio;

    public ServicioConsultas(IRepositorioConsultas repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<DocentesPorGrupo>> ObtenerDocentesPorGrupoAsync() => await _repositorio.ObtenerDocentesPorGrupoAsync();
    public async Task<List<SemillerosPorGrupo>> ObtenerSemillerosPorGrupoAsync() => await _repositorio.ObtenerSemillerosPorGrupoAsync();
    public async Task<List<LineasDeDocentes>> ObtenerLineasDeDocentesAsync() => await _repositorio.ObtenerLineasDeDocentesAsync();
    public async Task<List<SemillerosPorLinea>> ObtenerSemillerosPorLineaAsync() => await _repositorio.ObtenerSemillerosPorLineaAsync();
    public async Task<List<AreasPorLinea>> ObtenerAreasPorLineaAsync() => await _repositorio.ObtenerAreasPorLineaAsync();
    public async Task<List<OdsPorLinea>> ObtenerOdsPorLineaAsync() => await _repositorio.ObtenerOdsPorLineaAsync();
    public async Task<List<LineasSinDocentes>> ObtenerLineasSinDocentesAsync() => await _repositorio.ObtenerLineasSinDocentesAsync();
    public async Task<List<GruposSinSemilleros>> ObtenerGruposSinSemillerosAsync() => await _repositorio.ObtenerGruposSinSemillerosAsync();
    public async Task<List<AlcanceDeUsuarios>> ObtenerAlcanceDeUsuariosAsync() => await _repositorio.ObtenerAlcanceDeUsuariosAsync();
    public async Task<List<UniversidadesConGrupos>> ObtenerUniversidadesConGruposAsync() => await _repositorio.ObtenerUniversidadesConGruposAsync();
}