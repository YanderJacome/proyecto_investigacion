namespace ApiInvestigacion.Repositorios;

public interface IRepositorioAcceso
{
    Task<bool> VerificarAccesoAsync(string email, string nombreRuta);
    Task<List<string>> ObtenerPermisosAsync(string email);
}