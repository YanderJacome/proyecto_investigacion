using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
namespace ApiInvestigacion.Servicios;

public class ServicioAaLinea : IServicioAaLinea
{
    private readonly IRepositorioAaLinea _repo;
    public ServicioAaLinea(IRepositorioAaLinea repo) => _repo = repo;

    public async Task<List<AaLinea>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }
    public async Task<List<AaLinea>> ListarPorAreaAsync(int areaId) => await _repo.ObtenerPorAreaAsync(areaId);
    public async Task<List<AaLinea>> ListarPorLineaAsync(int lineaId) => await _repo.ObtenerPorLineaAsync(lineaId);
    public async Task CrearAsync(AaLinea entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> EliminarAsync(int areaId, int lineaId)
    {
        var filas = await _repo.EliminarAsync(areaId, lineaId);
        if (filas == 0) throw new NoEncontradoExcepcion("La pareja no existe o ya fue retirada.");
        return filas;
    }
}