using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;

public class ParticipaSemilleroCrear
{
    [Required(ErrorMessage = "El campo docente es obligatorio.")]
    public int? Docente { get; set; }

    [Required(ErrorMessage = "El campo semillero es obligatorio.")]
    public int? Semillero { get; set; }

    [Required(ErrorMessage = "El campo rol es obligatorio.")]
    [MaxLength(15)]
    public string? Rol { get; set; }

    [Required(ErrorMessage = "El campo fecha_inicio es obligatorio.")]
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
}