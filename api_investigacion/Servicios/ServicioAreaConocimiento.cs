using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioAreaConocimiento : IServicioAreaConocimiento
{
    private readonly IRepositorioAreaConocimiento _repo;

    public ServicioAreaConocimiento(IRepositorioAreaConocimiento repo)
    {
        _repo = repo;
    }

    public async Task<List<AreaConocimiento>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<AreaConocimiento> ObtenerAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El id no puede estar vacío.");
        var entidad = await _repo.ObtenerPorIdAsync(id);
        if (entidad is null)
            throw new NoEncontradoExcepcion($"No existe un área con el código {id}.");
        return entidad;
    }

    public async Task CrearAsync(AreaConocimiento entidad)
    {
        await _repo.CrearAsync(entidad);
    }

    public async Task<int> ReemplazarAsync(string id, AreaConocimiento entidad)
    {
        // Verificamos primero que exista (para devolver 404 correctamente)
        await ObtenerAsync(id);
        var datos = new Dictionary<string, object>
        {
            ["GranArea"] = entidad.GranArea,
            ["Area"] = entidad.Area,
            ["Disciplina"] = entidad.Disciplina
        };
        return await _repo.ActualizarAsync(id, datos);
    }

    public async Task<int> ActualizarParcialAsync(string id, Dictionary<string, object> datos)
    {
        if (datos.Count == 0)
            throw new ArgumentException("No se envió ningún campo para actualizar.");
        await ObtenerAsync(id);
        return await _repo.ActualizarAsync(id, datos);
    }

    public async Task<int> EliminarAsync(string id)
    {
        await ObtenerAsync(id);
        return await _repo.EliminarAsync(id);
    }
}