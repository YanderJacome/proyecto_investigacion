using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioLineaInvestigacion : IServicioLineaInvestigacion
{
    private readonly IRepositorioLineaInvestigacion _repo;

    public ServicioLineaInvestigacion(IRepositorioLineaInvestigacion repo)
    {
        _repo = repo;
    }

    public async Task<List<LineaInvestigacion>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<LineaInvestigacion> ObtenerAsync(int id)
    {
        var entidad = await _repo.ObtenerPorIdAsync(id);
        if (entidad is null)
            throw new NoEncontradoExcepcion($"No existe una línea de investigación con el ID {id}.");
        return entidad;
    }

    public async Task<int> CrearAsync(LineaInvestigacion entidad)
    {
        return await _repo.CrearAsync(entidad);
    }

    public async Task<int> ReemplazarAsync(int id, LineaInvestigacion entidad)
    {
        await ObtenerAsync(id);
        var datos = new Dictionary<string, object>
        {
            ["Nombre"] = entidad.Nombre,
            ["Descripcion"] = entidad.Descripcion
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