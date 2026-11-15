using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;

public class UsuarioReemplazo
{
    [Required(ErrorMessage = "El username es obligatorio.")]
    public string? Username { get; set; }

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    public string? Email { get; set; }

    // SIN [Required]: la contraseña es opcional en la edición
    public string? Password { get; set; }

    public string? NombreCompleto { get; set; }

    public List<int> RolesIds { get; set; } = new();
}