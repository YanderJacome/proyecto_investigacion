using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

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
        const string sql = @"
            SELECT TOP (@limite) id, nombre, activo
            FROM area_aplicacion
            WHERE activo = 1
            ORDER BY id";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return (await conexion.QueryAsync<AreaAplicacion>(sql, new { limite })).ToList();
    }

    public async Task<AreaAplicacion?> ObtenerPorIdAsync(int id)
    {
        const string sql = @"
            SELECT id, nombre, activo
            FROM area_aplicacion
            WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<AreaAplicacion>(sql, new { id });
    }

    public async Task CrearAsync(AreaAplicacion entidad)
    {
        const string sql = @"
            INSERT INTO area_aplicacion (id, nombre, activo)
            VALUES (@Id, @Nombre, 1)";
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(sql, entidad);
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var asignaciones = new List<string>();
        var parametros = new DynamicParameters();
        parametros.Add("Id", id);

        if (datos.ContainsKey("Nombre"))
        {
            asignaciones.Add("nombre = @Nombre");
            parametros.Add("Nombre", datos["Nombre"]);
        }

        if (asignaciones.Count == 0) return 0;

        var sql = $"UPDATE area_aplicacion SET {string.Join(", ", asignaciones)} WHERE id = @Id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, parametros);
    }

    public async Task<int> EliminarAsync(int id)
    {
        const string sql = "UPDATE area_aplicacion SET activo = 0 WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, new { id });
    }
}