using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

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
        const string sql = @"
            SELECT TOP (@limite) id, nombre, descripcion, activo
            FROM linea_investigacion
            WHERE activo = 1
            ORDER BY id";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return (await conexion.QueryAsync<LineaInvestigacion>(sql, new { limite })).ToList();
    }

    public async Task<LineaInvestigacion?> ObtenerPorIdAsync(int id)
    {
        const string sql = @"
            SELECT id, nombre, descripcion, activo
            FROM linea_investigacion
            WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<LineaInvestigacion>(sql, new { id });
    }

    public async Task<int> CrearAsync(LineaInvestigacion entidad)
    {
        // OJO: NO incluimos la columna id — es IDENTITY, la base lo genera.
        // SCOPE_IDENTITY() nos devuelve el id recién creado.
        const string sql = @"
            INSERT INTO linea_investigacion (nombre, descripcion, activo)
            VALUES (@Nombre, @Descripcion, 1);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        await using var conexion = new SqlConnection(_cadenaConexion);
        var idGenerado = await conexion.ExecuteScalarAsync<int>(sql, entidad);
        entidad.Id = idGenerado;
        return idGenerado;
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
        if (datos.ContainsKey("Descripcion"))
        {
            asignaciones.Add("descripcion = @Descripcion");
            parametros.Add("Descripcion", datos["Descripcion"]);
        }

        if (asignaciones.Count == 0) return 0;

        var sql = $"UPDATE linea_investigacion SET {string.Join(", ", asignaciones)} WHERE id = @Id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, parametros);
    }

    public async Task<int> EliminarAsync(int id)
    {
        const string sql = "UPDATE linea_investigacion SET activo = 0 WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, new { id });
    }
}