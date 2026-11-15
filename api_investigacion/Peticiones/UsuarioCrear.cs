using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;

public class UsuarioCrear
{
    [Required(ErrorMessage = "El username es obligatorio.")]
    public string? Username { get; set; }

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    public string? NombreCompleto { get; set; }

    public List<int> RolesIds { get; set; } = new();
}