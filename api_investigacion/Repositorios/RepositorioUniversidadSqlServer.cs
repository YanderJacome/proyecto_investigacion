using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioUniversidadSqlServer : IRepositorioUniversidad
{
    private readonly string _cadenaConexion;

    public RepositorioUniversidadSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<Universidad>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<Universidad>(
            "sp_listar_universidad",
            commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<Universidad?> ObtenerPorIdAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<Universidad>(
            "sp_consultar_universidad",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(Universidad entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(
            "sp_crear_universidad",
            new { Id = entidad.Id, Nombre = entidad.Nombre, Tipo = entidad.Tipo, Ciudad = entidad.Ciudad },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(id);
        if (actual == null) return 0;

        if (datos.ContainsKey("Nombre")) actual.Nombre = datos["Nombre"].ToString()!;
        if (datos.ContainsKey("Tipo")) actual.Tipo = datos["Tipo"].ToString()!;
        if (datos.ContainsKey("Ciudad")) actual.Ciudad = datos["Ciudad"].ToString()!;

        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync(
            "sp_actualizar_universidad",
            new { Id = id, Nombre = actual.Nombre, Tipo = actual.Tipo, Ciudad = actual.Ciudad },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> EliminarAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(
            "sp_eliminar_universidad",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}