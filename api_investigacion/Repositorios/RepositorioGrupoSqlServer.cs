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

    if (datos.TryGetValue("Nombre", out var nombre) && nombre != null) 
        actual.Nombre = nombre.ToString()!;

    if (datos.TryGetValue("UrlGruplac", out var urlGruplac))
        actual.UrlGruplac = (urlGruplac == null || urlGruplac == DBNull.Value || string.IsNullOrEmpty(urlGruplac.ToString())) 
            ? null 
            : urlGruplac.ToString();

    if (datos.TryGetValue("Categoria", out var categoria))
        actual.Categoria = (categoria == null || categoria == DBNull.Value || string.IsNullOrEmpty(categoria.ToString())) 
            ? null 
            : categoria.ToString();

    if (datos.TryGetValue("Convocatoria", out var convocatoria))
        actual.Convocatoria = (convocatoria == null || convocatoria == DBNull.Value || string.IsNullOrEmpty(convocatoria.ToString())) 
            ? null 
            : convocatoria.ToString();

    if (datos.TryGetValue("FechaFundacion", out var fechaFundacion) && fechaFundacion != null && fechaFundacion != DBNull.Value) 
        actual.FechaFundacion = Convert.ToDateTime(fechaFundacion);

    if (datos.TryGetValue("Universidsad", out var universidad))
    {
        actual.Universidsad = (universidad == null || universidad == DBNull.Value || string.IsNullOrEmpty(universidad.ToString())) 
            ? null 
            : Convert.ToInt32(universidad);
    }

    if (datos.TryGetValue("Interno", out var interno) && interno != null && interno != DBNull.Value) 
        actual.Interno = Convert.ToByte(interno);

    if (datos.TryGetValue("Ambito", out var ambito) && ambito != null) 
        actual.Ambito = ambito.ToString()!;

    try
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        
        var filasAfectadas = await conexion.ExecuteAsync(
            "sp_actualizar_grupo", 
            new { 
                Id = id, 
                Nombre = actual.Nombre, 
                UrlGruplac = actual.UrlGruplac, 
                Categoria = actual.Categoria, 
                Convocatoria = actual.Convocatoria, 
                FechaFundacion = actual.FechaFundacion, 
                Universidsad = actual.Universidsad, 
                Interno = actual.Interno, 
                Ambito = actual.Ambito 
            }, 
            commandType: CommandType.StoredProcedure);
            
        return filasAfectadas;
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