using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioParticipaGrupoSqlServer : IRepositorioParticipaGrupo
{
    private readonly string _cadenaConexion;
    public RepositorioParticipaGrupoSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<ParticipaGrupo>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<ParticipaGrupo>(
            "sp_listar_participa_grupo", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<List<ParticipaGrupo>> ObtenerPorDocenteAsync(int docenteCedula)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.DocenteCedula == docenteCedula).ToList();
    }

    public async Task<List<ParticipaGrupo>> ObtenerPorGrupoAsync(int grupoId)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.GrupoInvestigacionId == grupoId).ToList();
    }

    public async Task CrearAsync(ParticipaGrupo entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        try
        {
            await conexion.ExecuteAsync("sp_crear_participa_grupo", 
                new { DocenteCedula = entidad.DocenteCedula, GrupoInvestigacionId = entidad.GrupoInvestigacionId, Rol = entidad.Rol, FechaInicio = entidad.FechaInicio, FechaFin = entidad.FechaFin }, 
                commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601)
        {
            throw new ConflictoExcepcion("La pareja ya existe o alguno de los ids no es válido.");
        }
    }

    public async Task<int> EliminarAsync(int docenteCedula, int grupoId)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_participa_grupo", 
            new { DocenteCedula = docenteCedula, GrupoInvestigacionId = grupoId }, 
            commandType: CommandType.StoredProcedure);
    }
}