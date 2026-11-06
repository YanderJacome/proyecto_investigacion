using ApiInvestigacion.Modelos;

namespace ApiInvestigacion.Repositorios;

public interface IRepositorioSesion
{
    Task<(Usuario? usuario, List<string> roles)> ObtenerUsuarioPorEmailAsync(string email);
}