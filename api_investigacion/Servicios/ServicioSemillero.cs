using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioSemillero : IServicioSemillero
{
    private readonly IRepositorioSemillero _repo;
    public ServicioSemillero(IRepositorioSemillero repo) => _repo = repo;

    public async Task<List<Semillero>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<Semillero> ObtenerAsync(int id)
    {
        var entidad = await _repo.ObtenerPorIdAsync(id);
        if (entidad is null) throw new NoEncontradoExcepcion($"No existe un semillero con el id {id}.");
        return entidad;
    }

    public async Task CrearAsync(Semillero entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> ReemplazarAsync(int id, Semillero entidad)
    {
        await ObtenerAsync(id);
        var datos = new Dictionary<string, object>
        {
            ["Nombre"] = entidad.Nombre,
            ["FechaFundacion"] = entidad.FechaFundacion,
            ["GrupoInvestigacion"] = entidad.GrupoInvestigacion
        };
        return await _repo.ActualizarAsync(id, datos);
    }

    public async Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos)
    {
        if (datos.Count == 0) throw new ArgumentException("No se envió ningún campo para actualizar.");
        await ObtenerAsync(id);
        return await _repo.ActualizarAsync(id, datos);
    }

    public async Task<int> EliminarAsync(int id)
    {
        await ObtenerAsync(id);
        return await _repo.EliminarAsync(id);
    }
}