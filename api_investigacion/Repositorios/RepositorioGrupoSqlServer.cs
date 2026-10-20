using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioGrupoSqlServer : IRepositorioGrupo
{
    private readonly string _cadenaConexion;
    public RepositorioGrupoSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<GrupoInvestigacion>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<GrupoInvestigacion>("sp_listar_grupo", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<GrupoInvestigacion?> ObtenerPorIdAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<GrupoInvestigacion>("sp_consultar_grupo", new { Id = id }, commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(GrupoInvestigacion entidad)
    {
        try
        {
            await using var conexion = new SqlConnection(_cadenaConexion);
            await conexion.ExecuteAsync("sp_crear_grupo", 
                new { Id = entidad.Id, Nombre = entidad.Nombre, UrlGruplac = entidad.UrlGruplac, Categoria = entidad.Categoria, Convocatoria = entidad.Convocatoria, FechaFundacion = entidad.FechaFundacion, Universidsad = entidad.Universidsad, Interno = entidad.Interno, Ambito = entidad.Ambito }, 
                commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new ConflictoExcepcion("La universidad especificada no existe.");
        }
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(id);
        if (actual == null) return 0;

        if (datos.ContainsKey("Nombre")) actual.Nombre = datos["Nombre"].ToString()!;
        if (datos.ContainsKey("UrlGruplac")) actual.UrlGruplac = datos["UrlGruplac"]?.ToString();
        if (datos.ContainsKey("Categoria")) actual.Categoria = datos["Categoria"]?.ToString();
        if (datos.ContainsKey("Convocatoria")) actual.Convocatoria = datos["Convocatoria"]?.ToString();
        if (datos.ContainsKey("FechaFundacion")) actual.FechaFundacion = Convert.ToDateTime(datos["FechaFundacion"]);
        if (datos.ContainsKey("Universidsad")) actual.Universidsad = datos["Universidsad"] == null ? null : Convert.ToInt32(datos["Universidsad"]);
        if (datos.ContainsKey("Interno")) actual.Interno = Convert.ToByte(datos["Interno"]);
        if (datos.ContainsKey("Ambito")) actual.Ambito = datos["Ambito"].ToString()!;

        try
        {
            await using var conexion = new SqlConnection(_cadenaConexion);
            var actualizado = await conexion.QueryFirstOrDefaultAsync<GrupoInvestigacion>("sp_actualizar_grupo", 
                new { Id = id, Nombre = actual.Nombre, UrlGruplac = actual.UrlGruplac, Categoria = actual.Categoria, Convocatoria = actual.Convocatoria, FechaFundacion = actual.FechaFundacion, Universidsad = actual.Universidsad, Interno = actual.Interno, Ambito = actual.Ambito }, 
                commandType: CommandType.StoredProcedure);
            return actualizado != null ? 1 : 0;
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new ConflictoExcepcion("La universidad especificada no existe.");
        }
    }

    public async Task<int> EliminarAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_grupo", new { Id = id }, commandType: CommandType.StoredProcedure);
    }
}