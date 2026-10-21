using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioParticipaSemilleroSqlServer : IRepositorioParticipaSemillero
{
    private readonly string _cadenaConexion;
    public RepositorioParticipaSemilleroSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<ParticipaSemillero>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<ParticipaSemillero>("sp_listar_participa_semillero", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<List<ParticipaSemillero>> ObtenerPorDocenteAsync(int docente)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.Docente == docente).ToList();
    }

    public async Task<List<ParticipaSemillero>> ObtenerPorSemilleroAsync(int semillero)
    {
        var todos = await ObtenerTodosAsync(1000);
        return todos.Where(x => x.Semillero == semillero).ToList();
    }

    public async Task CrearAsync(ParticipaSemillero entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        try
        {
            await conexion.ExecuteAsync("sp_crear_participa_semillero", 
                new { Docente = entidad.Docente, Semillero = entidad.Semillero, Rol = entidad.Rol, FechaInicio = entidad.FechaInicio, FechaFin = entidad.FechaFin }, 
                commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601)
        {
            throw new ConflictoExcepcion("La pareja ya existe o alguno de los ids no es válido.");
        }
    }

    public async Task<int> EliminarAsync(int docente, int semillero)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_participa_semillero", 
            new { Docente = docente, Semillero = semillero }, 
            commandType: CommandType.StoredProcedure);
    }
}