using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioUniversidad : IServicioUniversidad
{
    private readonly IRepositorioUniversidad _repo;

    public ServicioUniversidad(IRepositorioUniversidad repo)
    {
        _repo = repo;
    }

    public async Task<List<Universidad>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<Universidad> ObtenerAsync(int id)
    {
        var entidad = await _repo.ObtenerPorIdAsync(id);
        if (entidad is null)
            throw new NoEncontradoExcepcion($"No existe una universidad con el ID {id}.");
        return entidad;
    }

    public async Task CrearAsync(Universidad entidad)
    {
        await _repo.CrearAsync(entidad);
    }

    public async Task<int> ReemplazarAsync(int id, Universidad entidad)
    {
        await ObtenerAsync(id);
        var datos = new Dictionary<string, object>
        {
            ["Nombre"] = entidad.Nombre,
            ["Tipo"] = entidad.Tipo,
            ["Ciudad"] = entidad.Ciudad
        };
        return await _repo.ActualizarAsync(id, datos);
    }

    public async Task<int> ActualizarParcialAsync(int id, Dictionary<string, object> datos)
    {
        if (datos.Count == 0)
            throw new ArgumentException("No se envió ningún campo para actualizar.");
        await ObtenerAsync(id);
        return await _repo.ActualizarAsync(id, datos);
    }

    public async Task<int> EliminarAsync(int id)
    {
        await ObtenerAsync(id);
        return await _repo.EliminarAsync(id);
    }
}