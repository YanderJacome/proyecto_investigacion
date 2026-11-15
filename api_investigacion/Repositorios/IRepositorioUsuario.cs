using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Repositorios;

public interface IRepositorioUsuario
{
    Task<List<Usuario>> ListarConRolesAsync();
    Task CrearConRolesAsync(string username, string email, string passwordPlana, string nombreCompleto, List<int> rolesIds);
    Task ActualizarConRolesAsync(int id, string nombreCompleto, string? passwordPlana, List<int> rolesIds);
    Task EliminarAsync(int id);
    Task<List<Rol>> ListarRolesAsync();
}