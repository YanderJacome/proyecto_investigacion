using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioUsuarioSqlServer : IRepositorioUsuario
{
    private readonly string _cadenaConexion;
    public RepositorioUsuarioSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<Usuario>> ListarConRolesAsync()
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<Usuario>("sp_listar_usuarios_con_roles", commandType: CommandType.StoredProcedure);
        return filas.ToList();
    }

    public async Task CrearConRolesAsync(string username, string email, string passwordPlana, string nombreCompleto, List<int> rolesIds)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(passwordPlana);
        
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.OpenAsync();
        using var transaccion = await conexion.BeginTransactionAsync();

        try
        {
            var id = await conexion.QuerySingleAsync<int>(
                "sp_crear_usuario", 
                new { Username = username, Password = hash, Email = email, NombreCompleto = nombreCompleto }, 
                commandType: CommandType.StoredProcedure, transaction: transaccion);

            foreach (var rolId in rolesIds)
            {
                await conexion.ExecuteAsync("sp_asignar_rol_usuario", 
                    new { UsuarioId = id, RolId = rolId }, 
                    commandType: CommandType.StoredProcedure, transaction: transaccion);
            }
            await transaccion.CommitAsync();
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public async Task ActualizarConRolesAsync(int id, string nombreCompleto, string? passwordPlana, List<int> rolesIds)
    {
        // Si envían contraseña nueva, la encriptamos; si no, mandamos vacío para que el SP no la cambie
        string hash = string.IsNullOrWhiteSpace(passwordPlana) ? "" : BCrypt.Net.BCrypt.HashPassword(passwordPlana);
        
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.OpenAsync();
        using var transaccion = await conexion.BeginTransactionAsync();

        try
        {
            // 1. Actualizar datos base (Pasamos Activo = true para no afectar el estado)
            await conexion.ExecuteAsync("sp_actualizar_usuario", 
                new { Id = id, Password = hash, NombreCompleto = nombreCompleto, Activo = true }, 
                commandType: CommandType.StoredProcedure, transaction: transaccion);

            // 2. Borrar roles anteriores y poner los nuevos
            await conexion.ExecuteAsync("DELETE FROM rol_usuario WHERE usuario_id = @Id", 
                new { Id = id }, transaction: transaccion);

            foreach (var rolId in rolesIds)
            {
                await conexion.ExecuteAsync("sp_asignar_rol_usuario", 
                    new { UsuarioId = id, RolId = rolId }, 
                    commandType: CommandType.StoredProcedure, transaction: transaccion);
            }
            await transaccion.CommitAsync();
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public async Task EliminarAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        await conexion.ExecuteAsync("sp_eliminar_usuario", new { Id = id }, commandType: CommandType.StoredProcedure);
    }

    public async Task<List<Rol>> ListarRolesAsync()
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<Rol>("sp_listar_roles", commandType: CommandType.StoredProcedure);
        return filas.ToList();
    }
}