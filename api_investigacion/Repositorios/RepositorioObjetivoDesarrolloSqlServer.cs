using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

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
        const string sql = @"
            SELECT TOP (@limite) id, nombre, categoria, activo
            FROM objetivo_desarrollo_sostenible
            WHERE activo = 1
            ORDER BY id";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return (await conexion.QueryAsync<ObjetivoDesarrolloSostenible>(sql, new { limite })).ToList();
    }

    public async Task<ObjetivoDesarrolloSostenible?> ObtenerPorIdAsync(int id)
    {
        const string sql = @"
            SELECT id, nombre, categoria, activo
            FROM objetivo_desarrollo_sostenible
            WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<ObjetivoDesarrolloSostenible>(sql, new { id });
    }

    public async Task CrearAsync(ObjetivoDesarrolloSostenible entidad)
    {
        const string sql = @"
            INSERT INTO objetivo_desarrollo_sostenible (id, nombre, categoria, activo)
            VALUES (@Id, @Nombre, @Categoria, 1)";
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
        if (datos.ContainsKey("Categoria"))
        {
            asignaciones.Add("categoria = @Categoria");
            parametros.Add("Categoria", datos["Categoria"]);
        }

        if (asignaciones.Count == 0) return 0;

        var sql = $"UPDATE objetivo_desarrollo_sostenible SET {string.Join(", ", asignaciones)} WHERE id = @Id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, parametros);
    }

    public async Task<int> EliminarAsync(int id)
    {
        const string sql = "UPDATE objetivo_desarrollo_sostenible SET activo = 0 WHERE id = @id AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, new { id });
    }
}