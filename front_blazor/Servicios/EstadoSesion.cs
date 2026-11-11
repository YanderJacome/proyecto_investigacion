using System.Security.Claims;
using FrontInvestigacion.Modelos;

namespace FrontInvestigacion.Servicios;

/// <summary>
/// Guarda el estado de la sesión en el CIRCUITO de Blazor (scoped).
/// No se usa singleton porque habría un solo token para todos los navegadores.
/// </summary>
public class EstadoSesion
{
    public string? Token { get; private set; }
    public string? Email { get; private set; }
    public List<string> Roles { get; private set; } = new();
    public List<string> Permisos { get; private set; } = new();

    public bool EstaAutenticado => !string.IsNullOrEmpty(Token);

    public void IniciarSesion(string token, string email, List<string> roles)
    {
        Token = token;
        Email = email;
        Roles = roles;
        Permisos.Clear(); // se llenarán después de consultar /api/permisos/mios
    }

    public void EstablecerPermisos(List<string> permisos)
    {
        Permisos = permisos;
    }

    public void CerrarSesion()
    {
        Token = null;
        Email = null;
        Roles.Clear();
        Permisos.Clear();
    }
}