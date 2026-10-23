using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioDocenteSqlServer : IRepositorioDocente
{
    private readonly string _cadenaConexion;

    public RepositorioDocenteSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<Docente>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<Docente>(
            "sp_listar_docente",
            commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<Docente?> ObtenerPorIdAsync(int cedula)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<Docente>(
            "sp_consultar_docente",
            new { Cedula = cedula },
            commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(Docente entidad)
    {
        try
        {
            await using var conexion = new SqlConnection(_cadenaConexion);
            await conexion.ExecuteAsync(
                "sp_crear_docente",
                new 
                { 
                    Cedula = entidad.Cedula, 
                    Nombres = entidad.Nombres, 
                    Apellidos = entidad.Apellidos, 
                    Genero = entidad.Genero, 
                    Cargo = entidad.Cargo, 
                    FechaNacimiento = entidad.FechaNacimiento, 
                    Correo = entidad.Correo, 
                    Telefono = entidad.Telefono, 
                    UrlCvlac = entidad.UrlCvlac, 
                    FechaActualizacion = entidad.FechaActualizacion, 
                    Escalafon = entidad.Escalafon, 
                    Perfil = entidad.Perfil, 
                    CatMinciencia = entidad.CatMinciencia, 
                    ConvMinciencia = entidad.ConvMinciencia, 
                    Nacionalidaad = entidad.Nacionalidaad,
                    LineaInvestigacionPrincipal = entidad.LineaInvestigacionPrincipal
                },
                commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new ConflictoExcepcion("La línea de investigación especificada no existe.");
        }
    }
    
   public async Task<int> ActualizarAsync(int cedula, Dictionary<string, object> datos)
{
    var actual = await ObtenerPorIdAsync(cedula);
    if (actual == null) return 0;

    if (datos.TryGetValue("Nombres", out var nombres) && nombres != null) 
        actual.Nombres = nombres.ToString()!;

    if (datos.TryGetValue("Apellidos", out var apellidos) && apellidos != null) 
        actual.Apellidos = apellidos.ToString()!;

    if (datos.TryGetValue("Genero", out var genero) && genero != null) 
        actual.Genero = genero.ToString()!;

    if (datos.TryGetValue("Cargo", out var cargo) && cargo != null) 
        actual.Cargo = cargo.ToString()!;

    if (datos.TryGetValue("FechaNacimiento", out var fechaNac) && fechaNac != null && fechaNac != DBNull.Value) 
        actual.FechaNacimiento = Convert.ToDateTime(fechaNac);

    if (datos.TryGetValue("Correo", out var correo) && correo != null) 
        actual.Correo = correo.ToString()!;

    if (datos.TryGetValue("Telefono", out var telefono) && telefono != null) 
        actual.Telefono = telefono.ToString()!;

    if (datos.TryGetValue("UrlCvlac", out var urlCvlac) && urlCvlac != null) 
        actual.UrlCvlac = urlCvlac.ToString()!;

    if (datos.TryGetValue("FechaActualizacion", out var fechaAct) && fechaAct != null && fechaAct != DBNull.Value) 
        actual.FechaActualizacion = Convert.ToDateTime(fechaAct);

    if (datos.TryGetValue("Escalafon", out var escalafon) && escalafon != null) 
        actual.Escalafon = escalafon.ToString()!;

    if (datos.TryGetValue("Perfil", out var perfil) && perfil != null) 
        actual.Perfil = perfil.ToString()!;

    if (datos.TryGetValue("CatMinciencia", out var catMin)) 
        actual.CatMinciencia = catMin?.ToString();

    if (datos.TryGetValue("ConvMinciencia", out var convMin) && convMin != null) 
        actual.ConvMinciencia = convMin.ToString()!;

    if (datos.TryGetValue("Nacionalidaad", out var nac) && nac != null) 
        actual.Nacionalidaad = nac.ToString()!;

    if (datos.TryGetValue("LineaInvestigacionPrincipal", out var linea))
    {
        actual.LineaInvestigacionPrincipal = (linea == null || linea == DBNull.Value || string.IsNullOrEmpty(linea.ToString())) 
            ? null 
            : Convert.ToInt32(linea);
    }

    try
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        
        var filasAfectadas = await conexion.ExecuteAsync(
            "sp_actualizar_docente",
            new 
            { 
                Cedula = cedula, 
                Nombres = actual.Nombres, 
                Apellidos = actual.Apellidos, 
                Genero = actual.Genero, 
                Cargo = actual.Cargo, 
                FechaNacimiento = actual.FechaNacimiento, 
                Correo = actual.Correo, 
                Telefono = actual.Telefono, 
                UrlCvlac = actual.UrlCvlac, 
                FechaActualizacion = actual.FechaActualizacion, 
                Escalafon = actual.Escalafon, 
                Perfil = actual.Perfil, 
                CatMinciencia = actual.CatMinciencia, 
                ConvMinciencia = actual.ConvMinciencia, 
                Nacionalidaad = actual.Nacionalidaad,
                LineaInvestigacionPrincipal = actual.LineaInvestigacionPrincipal
            },
            commandType: CommandType.StoredProcedure);

        return filasAfectadas;
    }
    catch (SqlException ex) when (ex.Number == 547)
    {
        throw new ConflictoExcepcion("La línea de investigación especificada no existe.");
    }
}

    public async Task<int> EliminarAsync(int cedula)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(
            "sp_eliminar_docente",
            new { Cedula = cedula },
            commandType: CommandType.StoredProcedure);
    }
}