using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
namespace ApiInvestigacion.Servicios;

public class ServicioOdsLinea : IServicioOdsLinea
{
    private readonly IRepositorioOdsLinea _repo;
    public ServicioOdsLinea(IRepositorioOdsLinea repo) => _repo = repo;

    public async Task<List<OdsLinea>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }
    public async Task<List<OdsLinea>> ListarPorLineaAsync(int lineaId) => await _repo.ObtenerPorLineaAsync(lineaId);
    public async Task<List<OdsLinea>> ListarPorOdsAsync(int odsId) => await _repo.ObtenerPorOdsAsync(odsId);
    public async Task CrearAsync(OdsLinea entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> EliminarAsync(int lineaId, int odsId)
    {
        var filas = await _repo.EliminarAsync(lineaId, odsId);
        if (filas == 0) throw new NoEncontradoExcepcion("La pareja no existe o ya fue retirada.");
        return filas;
    }
}