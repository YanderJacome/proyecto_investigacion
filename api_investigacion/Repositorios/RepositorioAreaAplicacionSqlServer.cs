using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioAreaAplicacionSqlServer : IRepositorioAreaAplicacion
{
    private readonly string _cadenaConexion;

    public RepositorioAreaAplicacionSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<AreaAplicacion>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<AreaAplicacion>(
            "sp_listar_area_aplicacion",
            commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<AreaAplicacion?> ObtenerPorIdAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<AreaAplicacion>(
            "sp_consultar_area_aplicacion",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(AreaAplicacion entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(
            "sp_crear_area_aplicacion",
            new { Id = entidad.Id, Nombre = entidad.Nombre },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(id);
        if (actual == null) return 0;

        if (datos.ContainsKey("Nombre")) actual.Nombre = datos["Nombre"].ToString()!;

        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync(
            "sp_actualizar_area_aplicacion",
            new { Id = id, Nombre = actual.Nombre },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> EliminarAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(
            "sp_eliminar_area_aplicacion",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}