using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioGrupo : IServicioGrupo
{
    private readonly IRepositorioGrupo _repo;
    public ServicioGrupo(IRepositorioGrupo repo) => _repo = repo;

    public async Task<List<GrupoInvestigacion>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<GrupoInvestigacion> ObtenerAsync(int id)
    {
        var entidad = await _repo.ObtenerPorIdAsync(id);
        if (entidad is null) throw new NoEncontradoExcepcion($"No existe un grupo con el id {id}.");
        return entidad;
    }

    public async Task CrearAsync(GrupoInvestigacion entidad) => await _repo.CrearAsync(entidad);

    public async Task<int> ReemplazarAsync(int id, GrupoInvestigacion entidad)
    {
        await ObtenerAsync(id);
        var datos = new Dictionary<string, object>
        {
            ["Nombre"] = entidad.Nombre,
            ["UrlGruplac"] = entidad.UrlGruplac ?? (object)DBNull.Value,
            ["Categoria"] = entidad.Categoria ?? (object)DBNull.Value,
            ["Convocatoria"] = entidad.Convocatoria ?? (object)DBNull.Value,
            ["FechaFundacion"] = entidad.FechaFundacion,
            ["Universidsad"] = entidad.Universidsad ?? (object)DBNull.Value,
            ["Interno"] = entidad.Interno,
            ["Ambito"] = entidad.Ambito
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