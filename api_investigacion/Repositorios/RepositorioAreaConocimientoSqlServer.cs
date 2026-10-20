using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioAreaConocimientoSqlServer : IRepositorioAreaConocimiento
{
    private readonly string _cadenaConexion;

    public RepositorioAreaConocimientoSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<AreaConocimiento>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<AreaConocimiento>(
            "sp_listar_area_conocimiento",
            commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<AreaConocimiento?> ObtenerPorIdAsync(string id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<AreaConocimiento>(
            "sp_consultar_area_conocimiento",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(AreaConocimiento entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(
            "sp_crear_area_conocimiento",
            new { Id = entidad.Id, GranArea = entidad.GranArea, Area = entidad.Area, Disciplina = entidad.Disciplina },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ActualizarAsync(string id, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(id);
        if (actual == null) return 0;

        if (datos.ContainsKey("GranArea")) actual.GranArea = datos["GranArea"].ToString()!;
        if (datos.ContainsKey("Area")) actual.Area = datos["Area"].ToString()!;
        if (datos.ContainsKey("Disciplina")) actual.Disciplina = datos["Disciplina"].ToString()!;

        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync(
            "sp_actualizar_area_conocimiento",
            new { Id = id, GranArea = actual.GranArea, Area = actual.Area, Disciplina = actual.Disciplina },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> EliminarAsync(string id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(
            "sp_eliminar_area_conocimiento",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}