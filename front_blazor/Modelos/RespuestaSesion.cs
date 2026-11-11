namespace FrontInvestigacion.Modelos;

public class RespuestaSesion
{
    public int Estado { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public DateTime Expira { get; set; }
}