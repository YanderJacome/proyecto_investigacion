using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioTerminoClave : IServicioTerminoClave
{
    private readonly IRepositorioTerminoClave _repo;

    public ServicioTerminoClave(IRepositorioTerminoClave repo)
    {
        _repo = repo;
    }

    public async Task<List<TerminoClave>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<TerminoClave> ObtenerAsync(string termino)
    {
        if (string.IsNullOrWhiteSpace(termino))
            throw new ArgumentException("El término no puede estar vacío.");
        var entidad = await _repo.ObtenerPorIdAsync(termino);
        if (entidad is null)
            throw new NoEncontradoExcepcion($"No existe un término con el valor {termino}.");
        return entidad;
    }

    public async Task CrearAsync(TerminoClave entidad)
    {
        await _repo.CrearAsync(entidad);
    }

    public async Task<int> ReemplazarAsync(string termino, TerminoClave entidad)
    {
        await ObtenerAsync(termino);
        var datos = new Dictionary<string, object>
        {
            ["TerminoIngles"] = entidad.TerminoIngles ?? (object)DBNull.Value
        };
        return await _repo.ActualizarAsync(termino, datos);
    }

    public async Task<int> ActualizarParcialAsync(string termino, Dictionary<string, object> datos)
    {
        if (datos.Count == 0)
            throw new ArgumentException("No se envió ningún campo para actualizar.");
        await ObtenerAsync(termino);
        return await _repo.ActualizarAsync(termino, datos);
    }

    public async Task<int> EliminarAsync(string termino)
    {
        await ObtenerAsync(termino);
        return await _repo.EliminarAsync(termino);
    }
}