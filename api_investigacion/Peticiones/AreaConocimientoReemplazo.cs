using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

/// <summary>
/// Cuerpo del PUT /api/area_conocimiento/{id}.
/// El id va en la URL, no aquí. Los 3 campos son obligatorios.
/// </summary>
public class AreaConocimientoReemplazo
{
    [Required(ErrorMessage = "El campo granArea es obligatorio.")]
    [MaxLength(60)]
    public string? GranArea { get; set; }

    [Required(ErrorMessage = "El campo area es obligatorio.")]
    [MaxLength(60)]
    public string? Area { get; set; }

    [Required(ErrorMessage = "El campo disciplina es obligatorio.")]
    [MaxLength(150)]
    public string? Disciplina { get; set; }
}