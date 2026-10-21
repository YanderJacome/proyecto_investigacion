using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
namespace ApiInvestigacion.Servicios;

public class ServicioParticipaSemillero : IServicioParticipaSemillero
{
    private readonly IRepositorioParticipaSemillero _repo;
    public ServicioParticipaSemillero(IRepositorioParticipaSemillero repo) => _repo = repo;

    public async Task<List<ParticipaSemillero>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }
    public async Task<List<ParticipaSemillero>> ListarPorDocenteAsync(int docente) => await _repo.ObtenerPorDocenteAsync(docente);
    public async Task<List<ParticipaSemillero>> ListarPorSemilleroAsync(int semillero) => await _repo.ObtenerPorSemilleroAsync(semillero);
    public async Task CrearAsync(ParticipaSemillero entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> EliminarAsync(int docente, int semillero)
    {
        var filas = await _repo.EliminarAsync(docente, semillero);
        if (filas == 0) throw new NoEncontradoExcepcion("La pareja no existe o ya fue retirada.");
        return filas;
    }
}