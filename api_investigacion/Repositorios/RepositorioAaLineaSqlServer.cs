using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioAaLineaSqlServer : IRepositorioAaLinea
{
    private readonly string _cadenaConexion;
    public RepositorioAaLineaSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<AaLinea>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<AaLinea>("sp_listar_aa_linea", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }
    public async Task<List<AaLinea>> ObtenerPorAreaAsync(int areaId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.AreaAplicacion == areaId).ToList();
    }
    public async Task<List<AaLinea>> ObtenerPorLineaAsync(int lineaId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.LineaInvestigacion == lineaId).ToList();
    }
    public async Task CrearAsync(AaLinea entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        try
        {
            await conexion.ExecuteAsync("sp_crear_aa_linea", new { AreaAplicacion = entidad.AreaAplicacion, LineaInvestigacion = entidad.LineaInvestigacion }, commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601)
        {
            throw new ConflictoExcepcion("La pareja ya existe o alguno de los ids no es válido.");
        }
    }
    public async Task<int> EliminarAsync(int areaId, int lineaId)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_aa_linea", new { AreaAplicacion = areaId, LineaInvestigacion = lineaId }, commandType: CommandType.StoredProcedure);
    }
}