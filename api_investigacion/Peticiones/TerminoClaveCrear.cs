using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

/// <summary>
/// Cuerpo del POST /api/termino_clave.
/// La PK (termino) es obligatoria; terminoIngles es opcional.
/// </summary>
public class TerminoClaveCrear
{
    [Required(ErrorMessage = "El campo termino es obligatorio.")]
    [MaxLength(30)]
    public string? Termino { get; set; }

    [MaxLength(30)]
    public string? TerminoIngles { get; set; }
}