using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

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
        const string sql = @"
            SELECT TOP (@limite) id, nombre, tipo, ciudad, activo
            FROM universidad
            WHERE activo = 1
            ORDER BY id";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return (await conexion.QueryAsync<Universidad>(sql, new { limite })).ToList();
    }

    public async Task<Universidad?> ObtenerPorIdAsync(int id)
    {
        const string sql = @"
            SELECT id, nombre, tipo, ciudad, activo
            FROM universidad
            WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<Universidad>(sql, new { id });
    }

    public async Task CrearAsync(Universidad entidad)
    {
        const string sql = @"
            INSERT INTO universidad (id, nombre, tipo, ciudad, activo)
            VALUES (@Id, @Nombre, @Tipo, @Ciudad, 1)";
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
        if (datos.ContainsKey("Tipo"))
        {
            asignaciones.Add("tipo = @Tipo");
            parametros.Add("Tipo", datos["Tipo"]);
        }
        if (datos.ContainsKey("Ciudad"))
        {
            asignaciones.Add("ciudad = @Ciudad");
            parametros.Add("Ciudad", datos["Ciudad"]);
        }

        if (asignaciones.Count == 0) return 0;

        var sql = $"UPDATE universidad SET {string.Join(", ", asignaciones)} WHERE id = @Id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, parametros);
    }

    public async Task<int> EliminarAsync(int id)
    {
        const string sql = "UPDATE universidad SET activo = 0 WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, new { id });
    }
}