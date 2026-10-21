using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioGrupoLineaSqlServer : IRepositorioGrupoLinea
{
    private readonly string _cadenaConexion;
    public RepositorioGrupoLineaSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<GrupoLinea>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<GrupoLinea>("sp_listar_grupo_linea", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<List<GrupoLinea>> ObtenerPorGrupoAsync(int grupoId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.GrupoInvestigacion == grupoId).ToList();
    }

    public async Task<List<GrupoLinea>> ObtenerPorLineaAsync(int lineaId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.LineaInvestigacion == lineaId).ToList();
    }

    public async Task CrearAsync(GrupoLinea entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        try
        {
            await conexion.ExecuteAsync("sp_crear_grupo_linea", 
                new { GrupoInvestigacion = entidad.GrupoInvestigacion, LineaInvestigacion = entidad.LineaInvestigacion }, 
                commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601)
        {
            throw new ConflictoExcepcion("La pareja ya existe o alguno de los ids no es válido.");
        }
    }

    public async Task<int> EliminarAsync(int grupoId, int lineaId)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_grupo_linea", 
            new { GrupoInvestigacion = grupoId, LineaInvestigacion = lineaId }, 
            commandType: CommandType.StoredProcedure);
    }
}