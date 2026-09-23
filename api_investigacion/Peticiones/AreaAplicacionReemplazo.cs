using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class AreaAplicacionReemplazo
{
    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [MaxLength(150)]
    public string? Nombre { get; set; }
}