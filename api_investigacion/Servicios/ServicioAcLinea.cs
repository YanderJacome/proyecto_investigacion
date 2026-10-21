using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
namespace ApiInvestigacion.Servicios;

public class ServicioAcLinea : IServicioAcLinea
{
    private readonly IRepositorioAcLinea _repo;
    public ServicioAcLinea(IRepositorioAcLinea repo) => _repo = repo;

    public async Task<List<AcLinea>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }
    public async Task<List<AcLinea>> ListarPorLineaAsync(int lineaId) => await _repo.ObtenerPorLineaAsync(lineaId);
    public async Task<List<AcLinea>> ListarPorAreaAsync(string areaId) => await _repo.ObtenerPorAreaAsync(areaId);
    public async Task CrearAsync(AcLinea entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> EliminarAsync(int lineaId, string areaId)
    {
        var filas = await _repo.EliminarAsync(lineaId, areaId);
        if (filas == 0) throw new NoEncontradoExcepcion("La pareja no existe o ya fue retirada.");
        return filas;
    }
}