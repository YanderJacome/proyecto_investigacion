using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioOdsLineaSqlServer : IRepositorioOdsLinea
{
    private readonly string _cadenaConexion;
    public RepositorioOdsLineaSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<OdsLinea>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<OdsLinea>("sp_listar_ods_linea", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }
    public async Task<List<OdsLinea>> ObtenerPorLineaAsync(int lineaId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.LineaInvestigacion == lineaId).ToList();
    }
    public async Task<List<OdsLinea>> ObtenerPorOdsAsync(int odsId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.Ods == odsId).ToList();
    }
    public async Task CrearAsync(OdsLinea entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        try
        {
            await conexion.ExecuteAsync("sp_crear_ods_linea", new { LineaInvestigacion = entidad.LineaInvestigacion, Ods = entidad.Ods }, commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601)
        {
            throw new ConflictoExcepcion("La pareja ya existe o alguno de los ids no es válido.");
        }
    }
    public async Task<int> EliminarAsync(int lineaId, int odsId)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_ods_linea", new { LineaInvestigacion = lineaId, Ods = odsId }, commandType: CommandType.StoredProcedure);
    }
}