namespace ApiInvestigacion.Modelos;

public class Usuario
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? NombreCompleto { get; set; }
    public bool Activo { get; set; } = true;
    
    // NUEVO: Para mostrar los roles en la tabla del frontend
    public string RolesTexto { get; set; } = string.Empty; 
}