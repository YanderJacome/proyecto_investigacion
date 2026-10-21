using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioAcLineaSqlServer : IRepositorioAcLinea
{
    private readonly string _cadenaConexion;
    public RepositorioAcLineaSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<AcLinea>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<AcLinea>("sp_listar_ac_linea", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }
    public async Task<List<AcLinea>> ObtenerPorLineaAsync(int lineaId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.LineaInvestigacion == lineaId).ToList();
    }
    public async Task<List<AcLinea>> ObtenerPorAreaAsync(string areaId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.AreaConocimiento == areaId).ToList();
    }
    public async Task CrearAsync(AcLinea entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        try
        {
            await conexion.ExecuteAsync("sp_crear_ac_linea", new { LineaInvestigacion = entidad.LineaInvestigacion, AreaConocimiento = entidad.AreaConocimiento }, commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601)
        {
            throw new ConflictoExcepcion("La pareja ya existe o alguno de los ids no es válido.");
        }
    }
    public async Task<int> EliminarAsync(int lineaId, string areaId)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_ac_linea", new { LineaInvestigacion = lineaId, AreaConocimiento = areaId }, commandType: CommandType.StoredProcedure);
    }
}