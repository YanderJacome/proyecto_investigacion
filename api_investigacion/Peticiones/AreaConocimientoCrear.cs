using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

/// <summary>
/// Cuerpo del POST /api/area_conocimiento.
/// Todos los campos son obligatorios, incluido el Id (código de texto).
/// </summary>
public class AreaConocimientoCrear
{
    [Required(ErrorMessage = "El campo id es obligatorio.")]
    [MaxLength(6, ErrorMessage = "El campo id no puede tener más de 6 caracteres.")]
    public string? Id { get; set; }

    [Required(ErrorMessage = "El campo granArea es obligatorio.")]
    [MaxLength(60, ErrorMessage = "El campo granArea no puede tener más de 60 caracteres.")]
    public string? GranArea { get; set; }

    [Required(ErrorMessage = "El campo area es obligatorio.")]
    [MaxLength(60, ErrorMessage = "El campo area no puede tener más de 60 caracteres.")]
    public string? Area { get; set; }

    [Required(ErrorMessage = "El campo disciplina es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El campo disciplina no puede tener más de 150 caracteres.")]
    public string? Disciplina { get; set; }
}