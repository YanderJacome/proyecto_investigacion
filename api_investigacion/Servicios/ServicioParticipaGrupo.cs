using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
namespace ApiInvestigacion.Servicios;

public class ServicioParticipaGrupo : IServicioParticipaGrupo
{
    private readonly IRepositorioParticipaGrupo _repo;
    public ServicioParticipaGrupo(IRepositorioParticipaGrupo repo) => _repo = repo;

    public async Task<List<ParticipaGrupo>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }
    public async Task<List<ParticipaGrupo>> ListarPorDocenteAsync(int docenteCedula) => await _repo.ObtenerPorDocenteAsync(docenteCedula);
    public async Task<List<ParticipaGrupo>> ListarPorGrupoAsync(int grupoId) => await _repo.ObtenerPorGrupoAsync(grupoId);
    public async Task CrearAsync(ParticipaGrupo entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> EliminarAsync(int docenteCedula, int grupoId)
    {
        var filas = await _repo.EliminarAsync(docenteCedula, grupoId);
        if (filas == 0) throw new NoEncontradoExcepcion("La pareja no existe o ya fue retirada.");
        return filas;
    }
}