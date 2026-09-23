using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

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
        const string sql = @"
            SELECT TOP (@limite) id, gran_area AS GranArea, area AS Area,
                   disciplina AS Disciplina, activo AS Activo
            FROM area_conocimiento
            WHERE activo = 1
            ORDER BY id";
        await using var conexion = new SqlConnection(_cadenaConexion);
        var resultado = await conexion.QueryAsync<AreaConocimiento>(sql, new { limite });
        return resultado.ToList();
    }

    public async Task<AreaConocimiento?> ObtenerPorIdAsync(string id)
    {
        const string sql = @"
            SELECT id, gran_area AS GranArea, area AS Area,
                   disciplina AS Disciplina, activo AS Activo
            FROM area_conocimiento
            WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<AreaConocimiento>(sql, new { id });
    }

    public async Task CrearAsync(AreaConocimiento entidad)
    {
        const string sql = @"
            INSERT INTO area_conocimiento (id, gran_area, area, disciplina, activo)
            VALUES (@Id, @GranArea, @Area, @Disciplina, 1)";
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(sql, entidad);
    }

    public async Task<int> ActualizarAsync(string id, Dictionary<string, object> datos)
    {
        // Lista blanca: solo columnas que el cliente PUEDE modificar
        var asignaciones = new List<string>();
        var parametros = new DynamicParameters();
        parametros.Add("Id", id);

        if (datos.ContainsKey("GranArea"))
        {
            asignaciones.Add("gran_area = @GranArea");
            parametros.Add("GranArea", datos["GranArea"]);
        }
        if (datos.ContainsKey("Area"))
        {
            asignaciones.Add("area = @Area");
            parametros.Add("Area", datos["Area"]);
        }
        if (datos.ContainsKey("Disciplina"))
        {
            asignaciones.Add("disciplina = @Disciplina");
            parametros.Add("Disciplina", datos["Disciplina"]);
        }

        if (asignaciones.Count == 0) return 0;

        var sql = $"UPDATE area_conocimiento SET {string.Join(", ", asignaciones)} WHERE id = @Id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, parametros);
    }

    public async Task<int> EliminarAsync(string id)
    {
        const string sql = "UPDATE area_conocimiento SET activo = 0 WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, new { id });
    }
}