using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;

public interface IRepositorioParticipaSemillero
{
    Task<List<ParticipaSemillero>> ObtenerTodosAsync(int limite);
    Task<List<ParticipaSemillero>> ObtenerPorDocenteAsync(int docente);
    Task<List<ParticipaSemillero>> ObtenerPorSemilleroAsync(int semillero);
    Task CrearAsync(ParticipaSemillero entidad);
    Task<int> EliminarAsync(int docente, int semillero);
}