using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioObjetivoDesarrollo : IServicioObjetivoDesarrollo
{
    private readonly IRepositorioObjetivoDesarrollo _repo;

    public ServicioObjetivoDesarrollo(IRepositorioObjetivoDesarrollo repo)
    {
        _repo = repo;
    }

    public async Task<List<ObjetivoDesarrolloSostenible>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<ObjetivoDesarrolloSostenible> ObtenerAsync(int id)
    {
        var entidad = await _repo.ObtenerPorIdAsync(id);
        if (entidad is null)
            throw new NoEncontradoExcepcion($"No existe un ODS con el ID {id}.");
        return entidad;
    }

    public async Task CrearAsync(ObjetivoDesarrolloSostenible entidad)
    {
        await _repo.CrearAsync(entidad);
    }

    public async Task<int> ReemplazarAsync(int id, ObjetivoDesarrolloSostenible entidad)
    {
        await ObtenerAsync(id);
        var datos = new Dictionary<string, object>
        {
            ["Nombre"] = entidad.Nombre,
            ["Categoria"] = entidad.Categoria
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