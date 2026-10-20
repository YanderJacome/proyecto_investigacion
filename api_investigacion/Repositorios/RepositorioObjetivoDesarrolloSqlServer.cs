using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioObjetivoDesarrolloSqlServer : IRepositorioObjetivoDesarrollo
{
    private readonly string _cadenaConexion;

    public RepositorioObjetivoDesarrolloSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<ObjetivoDesarrolloSostenible>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<ObjetivoDesarrolloSostenible>(
            "sp_listar_objetivo_desarrollo_sostenible",
            commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<ObjetivoDesarrolloSostenible?> ObtenerPorIdAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<ObjetivoDesarrolloSostenible>(
            "sp_consultar_objetivo_desarrollo_sostenible",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(ObjetivoDesarrolloSostenible entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(
            "sp_crear_objetivo_desarrollo_sostenible",
            new { Id = entidad.Id, Nombre = entidad.Nombre, Categoria = entidad.Categoria },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(id);
        if (actual == null) return 0;

        if (datos.ContainsKey("Nombre")) actual.Nombre = datos["Nombre"].ToString()!;
        if (datos.ContainsKey("Categoria")) actual.Categoria = datos["Categoria"].ToString()!;

        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync(
            "sp_actualizar_objetivo_desarrollo_sostenible",
            new { Id = id, Nombre = actual.Nombre, Categoria = actual.Categoria },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> EliminarAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(
            "sp_eliminar_objetivo_desarrollo_sostenible",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}