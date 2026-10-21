using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;

public interface IServicioParticipaSemillero
{
    Task<List<ParticipaSemillero>> ListarAsync(int limite);
    Task<List<ParticipaSemillero>> ListarPorDocenteAsync(int docente);
    Task<List<ParticipaSemillero>> ListarPorSemilleroAsync(int semillero);
    Task CrearAsync(ParticipaSemillero entidad);
    Task<int> EliminarAsync(int docente, int semillero);
}