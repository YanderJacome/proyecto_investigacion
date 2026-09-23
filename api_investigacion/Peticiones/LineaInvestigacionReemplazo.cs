using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class LineaInvestigacionReemplazo
{
    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [MaxLength(45)]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "El campo descripcion es obligatorio.")]
    [MaxLength(256)]
    public string? Descripcion { get; set; }
}