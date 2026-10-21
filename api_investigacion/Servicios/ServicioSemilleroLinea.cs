using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
namespace ApiInvestigacion.Servicios;

public class ServicioSemilleroLinea : IServicioSemilleroLinea
{
    private readonly IRepositorioSemilleroLinea _repo;
    public ServicioSemilleroLinea(IRepositorioSemilleroLinea repo) => _repo = repo;

    public async Task<List<SemilleroLinea>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }
    public async Task<List<SemilleroLinea>> ListarPorSemilleroAsync(int semilleroId) => await _repo.ObtenerPorSemilleroAsync(semilleroId);
    public async Task<List<SemilleroLinea>> ListarPorLineaAsync(int lineaId) => await _repo.ObtenerPorLineaAsync(lineaId);
    public async Task CrearAsync(SemilleroLinea entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> EliminarAsync(int semilleroId, int lineaId)
    {
        var filas = await _repo.EliminarAsync(semilleroId, lineaId);
        if (filas == 0) throw new NoEncontradoExcepcion("La pareja no existe o ya fue retirada.");
        return filas;
    }
}