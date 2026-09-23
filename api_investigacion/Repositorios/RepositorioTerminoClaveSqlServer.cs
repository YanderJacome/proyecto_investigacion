using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ApiInvestigacion.Repositorios;

public class RepositorioTerminoClaveSqlServer : IRepositorioTerminoClave
{
    private readonly string _cadenaConexion;

    public RepositorioTerminoClaveSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public async Task<List<TerminoClave>> ObtenerTodosAsync(int limite)
    {
        const string sql = @"
            SELECT TOP (@limite) termino, termino_ingles AS TerminoIngles, activo
            FROM termino_clave
            WHERE activo = 1
            ORDER BY termino";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return (await conexion.QueryAsync<TerminoClave>(sql, new { limite })).ToList();
    }

    public async Task<TerminoClave?> ObtenerPorIdAsync(string termino)
    {
        const string sql = @"
            SELECT termino, termino_ingles AS TerminoIngles, activo
            FROM termino_clave
            WHERE termino = @termino AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<TerminoClave>(sql, new { termino });
    }

    public async Task CrearAsync(TerminoClave entidad)
    {
        const string sql = @"
            INSERT INTO termino_clave (termino, termino_ingles, activo)
            VALUES (@Termino, @TerminoIngles, 1)";
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync(sql, entidad);
    }

    public async Task<int> ActualizarAsync(string termino, Dictionary<string, object> datos)
    {
        var asignaciones = new List<string>();
        var parametros = new DynamicParameters();
        parametros.Add("Termino", termino);

        if (datos.ContainsKey("TerminoIngles"))
        {
            asignaciones.Add("termino_ingles = @TerminoIngles");
            parametros.Add("TerminoIngles", datos["TerminoIngles"]);
        }

        if (asignaciones.Count == 0) return 0;

        var sql = $"UPDATE termino_clave SET {string.Join(", ", asignaciones)} WHERE termino = @Termino AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, parametros);
    }

    public async Task<int> EliminarAsync(string termino)
    {
        const string sql = "UPDATE termino_clave SET activo = 0 WHERE termino = @termino AND activo = 1";
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync(sql, new { termino });
    }
}