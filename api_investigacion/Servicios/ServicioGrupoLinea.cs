using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
namespace ApiInvestigacion.Servicios;

public class ServicioGrupoLinea : IServicioGrupoLinea
{
    private readonly IRepositorioGrupoLinea _repo;
    public ServicioGrupoLinea(IRepositorioGrupoLinea repo) => _repo = repo;

    public async Task<List<GrupoLinea>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }
    public async Task<List<GrupoLinea>> ListarPorGrupoAsync(int grupoId) => await _repo.ObtenerPorGrupoAsync(grupoId);
    public async Task<List<GrupoLinea>> ListarPorLineaAsync(int lineaId) => await _repo.ObtenerPorLineaAsync(lineaId);
    public async Task CrearAsync(GrupoLinea entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> EliminarAsync(int grupoId, int lineaId)
    {
        var filas = await _repo.EliminarAsync(grupoId, lineaId);
        if (filas == 0) throw new NoEncontradoExcepcion("La pareja no existe o ya fue retirada.");
        return filas;
    }
}