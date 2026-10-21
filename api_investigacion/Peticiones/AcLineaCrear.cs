using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;
public class AcLineaCrear
{
    [Required(ErrorMessage = "El campo linea_investigacion es obligatorio.")]
    public int? LineaInvestigacion { get; set; }
    [Required(ErrorMessage = "El campo area_conocimiento es obligatorio.")]
    [MaxLength(6)]
    public string? AreaConocimiento { get; set; }
}