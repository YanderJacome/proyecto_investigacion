using FrontInvestigacion.Modelos;

namespace FrontInvestigacion.Servicios;

public class EstadoSesion
{
    public string? Token { get; private set; }
    public string? Email { get; private set; }
    public List<string> Roles { get; private set; } = new();
    public List<string> Permisos { get; private set; } = new();

    public bool EstaAutenticado => !string.IsNullOrEmpty(Token);

    // NUEVO: Este evento avisa a la interfaz que algo cambió
    public event Action? OnChange;

    public void IniciarSesion(string token, string email, List<string> roles)
    {
        Token = token;
        Email = email;
        Roles = roles;
        Permisos.Clear();
        NotificarCambio();
    }

    public void EstablecerPermisos(List<string> permisos)
    {
        Permisos = permisos;
        NotificarCambio();
    }

    public void CerrarSesion()
    {
        Token = null;
        Email = null;
        Roles.Clear();
        Permisos.Clear();
        NotificarCambio();
    }

    private void NotificarCambio() => OnChange?.Invoke();
}