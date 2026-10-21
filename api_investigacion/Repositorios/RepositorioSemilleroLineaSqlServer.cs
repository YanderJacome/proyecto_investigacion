using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioSemilleroLineaSqlServer : IRepositorioSemilleroLinea
{
    private readonly string _cadenaConexion;
    public RepositorioSemilleroLineaSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<SemilleroLinea>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<SemilleroLinea>("sp_listar_semillero_linea", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }
    public async Task<List<SemilleroLinea>> ObtenerPorSemilleroAsync(int semilleroId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.Semillero == semilleroId).ToList();
    }
    public async Task<List<SemilleroLinea>> ObtenerPorLineaAsync(int lineaId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.LineaInvestigacion == lineaId).ToList();
    }
    public async Task CrearAsync(SemilleroLinea entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        try
        {
            await conexion.ExecuteAsync("sp_crear_semillero_linea", new { Semillero = entidad.Semillero, LineaInvestigacion = entidad.LineaInvestigacion }, commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601)
        {
            throw new ConflictoExcepcion("La pareja ya existe o alguno de los ids no es válido.");
        }
    }
    public async Task<int> EliminarAsync(int semilleroId, int lineaId)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_semillero_linea", new { Semillero = semilleroId, LineaInvestigacion = lineaId }, commandType: CommandType.StoredProcedure);
    }
}