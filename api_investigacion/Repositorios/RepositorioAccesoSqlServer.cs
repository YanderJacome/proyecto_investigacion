using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioAccesoSqlServer : IRepositorioAcceso
{
    private readonly string _cadenaConexion;
    public RepositorioAccesoSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<bool> VerificarAccesoAsync(string email, string nombreRuta)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<bool>(
            "sp_verificar_acceso_ruta",
            new { Email = email, NombreRuta = nombreRuta },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<List<string>> ObtenerPermisosAsync(string email)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<string>(
            "sp_listar_permisos_usuario",
            new { Email = email },
            commandType: CommandType.StoredProcedure);
        return filas.ToList();
    }
}