using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioSesionSqlServer : IRepositorioSesion
{
    private readonly string _cadenaConexion;
    public RepositorioSesionSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<(Usuario? usuario, List<string> roles)> ObtenerUsuarioPorEmailAsync(string email)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        
        var filas = await conexion.QueryAsync<dynamic>(
            "sp_login_usuario", 
            new { Email = email }, 
            commandType: CommandType.StoredProcedure);

        if (!filas.Any()) return (null, new List<string>());

        var primeraFila = filas.First();
        var usuario = new Usuario
        {
            Id = (int)primeraFila.id,
            Email = (string)primeraFila.email,
            Password = (string)primeraFila.password,
            NombreCompleto = (string)primeraFila.nombre_completo
        };

        var roles = filas.Select(f => (string)f.Rol).Where(r => r != null).ToList();

        return (usuario, roles);
    }
}