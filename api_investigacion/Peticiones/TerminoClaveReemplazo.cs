using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

/// <summary>
/// Cuerpo del PUT /api/termino_clave/{termino}.
/// El unico campo del cuerpo es terminoIngles (obligatorio en reemplazo).
/// </summary>
public class TerminoClaveReemplazo
{
    [Required(ErrorMessage = "El campo terminoIngles es obligatorio.")]
    [MaxLength(30)]
    public string? TerminoIngles { get; set; }
}