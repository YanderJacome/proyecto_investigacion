using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioTerminoClaveSqlServer : IRepositorioTerminoClave
{
    private readonly string _cadenaConexion;

    public RepositorioTerminoClaveSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<TerminoClave>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<TerminoClave>(
            "sp_listar_termino_clave",
            commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<TerminoClave?> ObtenerPorIdAsync(string termino)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<TerminoClave>(
            "sp_consultar_termino_clave",
            new { Termino = termino },
            commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(TerminoClave entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(
            "sp_crear_termino_clave",
            new { Termino = entidad.Termino, TerminoIngles = entidad.TerminoIngles },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ActualizarAsync(string termino, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(termino);
        if (actual == null) return 0;

        if (datos.ContainsKey("TerminoIngles")) actual.TerminoIngles = datos["TerminoIngles"]?.ToString();

        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync(
            "sp_actualizar_termino_clave",
            new { Termino = termino, TerminoIngles = actual.TerminoIngles },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> EliminarAsync(string termino)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(
            "sp_eliminar_termino_clave",
            new { Termino = termino },
            commandType: CommandType.StoredProcedure);
    }
}