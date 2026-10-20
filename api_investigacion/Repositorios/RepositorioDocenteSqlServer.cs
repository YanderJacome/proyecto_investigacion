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

        if (datos.ContainsKey("Nombres")) actual.Nombres = datos["Nombres"].ToString()!;
        if (datos.ContainsKey("Apellidos")) actual.Apellidos = datos["Apellidos"].ToString()!;
        if (datos.ContainsKey("Genero")) actual.Genero = datos["Genero"].ToString()!;
        if (datos.ContainsKey("Cargo")) actual.Cargo = datos["Cargo"].ToString()!;
        if (datos.ContainsKey("FechaNacimiento")) actual.FechaNacimiento = Convert.ToDateTime(datos["FechaNacimiento"]);
        if (datos.ContainsKey("Correo")) actual.Correo = datos["Correo"].ToString()!;
        if (datos.ContainsKey("Telefono")) actual.Telefono = datos["Telefono"].ToString()!;
        if (datos.ContainsKey("UrlCvlac")) actual.UrlCvlac = datos["UrlCvlac"].ToString()!;
        if (datos.ContainsKey("FechaActualizacion")) actual.FechaActualizacion = Convert.ToDateTime(datos["FechaActualizacion"]);
        if (datos.ContainsKey("Escalafon")) actual.Escalafon = datos["Escalafon"].ToString()!;
        if (datos.ContainsKey("Perfil")) actual.Perfil = datos["Perfil"].ToString()!;
        if (datos.ContainsKey("CatMinciencia")) actual.CatMinciencia = datos["CatMinciencia"]?.ToString();
        if (datos.ContainsKey("ConvMinciencia")) actual.ConvMinciencia = datos["ConvMinciencia"].ToString()!;
        if (datos.ContainsKey("Nacionalidaad")) actual.Nacionalidaad = datos["Nacionalidaad"].ToString()!;
        if (datos.ContainsKey("LineaInvestigacionPrincipal")) actual.LineaInvestigacionPrincipal = datos["LineaInvestigacionPrincipal"] == null ? null : Convert.ToInt32(datos["LineaInvestigacionPrincipal"]);

        try
        {
            await using var conexion = new SqlConnection(_cadenaConexion);
            
            // Usamos QueryFirstOrDefaultAsync para consumir el SELECT del SP
            var actualizado = await conexion.QueryFirstOrDefaultAsync<Docente>(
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

            // Si devolvió la fila, fue exitoso (1), si no, 0.
            return actualizado != null ? 1 : 0;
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