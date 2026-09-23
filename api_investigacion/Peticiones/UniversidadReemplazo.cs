using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class UniversidadReemplazo
{
    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [MaxLength(60)]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "El campo tipo es obligatorio.")]
    [MaxLength(45)]
    public string? Tipo { get; set; }

    [Required(ErrorMessage = "El campo ciudad es obligatorio.")]
    [MaxLength(45)]
    public string? Ciudad { get; set; }
}