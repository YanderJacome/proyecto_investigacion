using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;

public class ParticipaGrupoCrear
{
    [Required(ErrorMessage = "El campo docente_cedula es obligatorio.")]
    public int? DocenteCedula { get; set; }

    [Required(ErrorMessage = "El campo grupo_investigacion_id es obligatorio.")]
    public int? GrupoInvestigacionId { get; set; }

    [Required(ErrorMessage = "El campo rol es obligatorio.")]
    [MaxLength(15, ErrorMessage = "El rol no puede superar los 15 caracteres.")]
    public string? Rol { get; set; }

    [Required(ErrorMessage = "El campo fecha_inicio es obligatorio.")]
    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }
}