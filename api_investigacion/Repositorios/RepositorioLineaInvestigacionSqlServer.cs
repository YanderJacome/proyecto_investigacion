using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioLineaInvestigacionSqlServer : IRepositorioLineaInvestigacion
{
    private readonly string _cadenaConexion;

    public RepositorioLineaInvestigacionSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<LineaInvestigacion>(
            "sp_listar_linea_investigacion",
            commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<LineaInvestigacion?> ObtenerPorIdAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<LineaInvestigacion>(
            "sp_consultar_linea_investigacion",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CrearAsync(LineaInvestigacion entidad)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        // El SP devuelve la fila insertada, la mapeamos para sacar el ID autogenerado
        var insertada = await conexion.QueryFirstOrDefaultAsync<LineaInvestigacion>(
            "sp_crear_linea_investigacion",
            new { Nombre = entidad.Nombre, Descripcion = entidad.Descripcion },
            commandType: CommandType.StoredProcedure);
        return insertada?.Id ?? 0;
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(id);
        if (actual == null) return 0;

        if (datos.ContainsKey("Nombre")) actual.Nombre = datos["Nombre"].ToString()!;
        if (datos.ContainsKey("Descripcion")) actual.Descripcion = datos["Descripcion"].ToString()!;

        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync(
            "sp_actualizar_linea_investigacion",
            new { Id = id, Nombre = actual.Nombre, Descripcion = actual.Descripcion },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> EliminarAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(
            "sp_eliminar_linea_investigacion",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}