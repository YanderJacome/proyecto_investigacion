using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;

namespace ApiInvestigacion.Servicios;

public class ServicioDocente : IServicioDocente
{
    private readonly IRepositorioDocente _repo;

    public ServicioDocente(IRepositorioDocente repo)
    {
        _repo = repo;
    }

    public async Task<List<Docente>> ListarAsync(int limite)
    {
        if (limite <= 0) throw new ArgumentException("El límite debe ser mayor a 0.");
        return await _repo.ObtenerTodosAsync(limite);
    }

    public async Task<Docente> ObtenerAsync(int cedula)
    {
        var entidad = await _repo.ObtenerPorIdAsync(cedula);
        if (entidad is null) throw new NoEncontradoExcepcion($"No existe un docente con la cédula {cedula}.");
        return entidad;
    }

    public async Task CrearAsync(Docente entidad)
    {
        await _repo.CrearAsync(entidad);
    }

    public async Task<int> ReemplazarAsync(int cedula, Docente entidad)
    {
        await ObtenerAsync(cedula);
        var datos = new Dictionary<string, object>
        {
            ["Nombres"] = entidad.Nombres,
            ["Apellidos"] = entidad.Apellidos,
            ["Genero"] = entidad.Genero,
            ["Cargo"] = entidad.Cargo,
            ["FechaNacimiento"] = entidad.FechaNacimiento,
            ["Correo"] = entidad.Correo,
            ["Telefono"] = entidad.Telefono,
            ["UrlCvlac"] = entidad.UrlCvlac,
            ["FechaActualizacion"] = entidad.FechaActualizacion,
            ["Escalafon"] = entidad.Escalafon,
            ["Perfil"] = entidad.Perfil,
            ["CatMinciencia"] = entidad.CatMinciencia ?? (object)DBNull.Value,
            ["ConvMinciencia"] = entidad.ConvMinciencia,
            ["Nacionalidaad"] = entidad.Nacionalidaad,
            ["LineaInvestigacionPrincipal"] = entidad.LineaInvestigacionPrincipal ?? (object)DBNull.Value
        };
        return await _repo.ActualizarAsync(cedula, datos);
    }

    public async Task<int> ActualizarParcialAsync(int cedula, Dictionary<string, object> datos)
    {
        if (datos.Count == 0) throw new ArgumentException("No se envió ningún campo para actualizar.");
        await ObtenerAsync(cedula);
        return await _repo.ActualizarAsync(cedula, datos);
    }

    public async Task<int> EliminarAsync(int cedula)
    {
        await ObtenerAsync(cedula);
        return await _repo.EliminarAsync(cedula);
    }
}